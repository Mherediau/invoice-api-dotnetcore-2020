using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InvoiceAPI.Domain.Entities;
using InvoiceAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace InvoiceAPI.Application.Services
{
    /// <summary>
    /// Service for managing invoice operations.
    /// Implements business logic for invoice lifecycle management.
    /// </summary>
    public class InvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<InvoiceService> _logger;
        private readonly IPdfGenerationService _pdfService;
        private readonly ITenantContext _tenantContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoiceService"/> class.
        /// </summary>
        public InvoiceService(
            IUnitOfWork unitOfWork,
            ILogger<InvoiceService> logger,
            IPdfGenerationService pdfService,
            ITenantContext tenantContext)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _pdfService = pdfService ?? throw new ArgumentNullException(nameof(pdfService));
            _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        }

        /// <summary>
        /// Creates a new invoice asynchronously.
        /// </summary>
        /// <param name="invoice">The invoice to create.</param>
        /// <returns>The created invoice with generated ID.</returns>
        public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
        {
            _logger.LogInformation("Creating new invoice for customer {CustomerId}", invoice.CustomerId);

            // Set tenant context
            invoice.TenantId = _tenantContext.TenantId;

            // Generate invoice number
            invoice.InvoiceNumber = await GenerateInvoiceNumberAsync();

            // Calculate totals
            invoice.CalculateTotals();

            // Validate customer credit limit
            var customer = await _unitOfWork.Customers.GetByIdAsync(invoice.CustomerId);
            if (customer != null)
            {
                decimal potentialBalance = customer.OutstandingBalance + invoice.TotalAmount;
                if (potentialBalance > customer.CreditLimit)
                {
                    _logger.LogWarning("Customer {CustomerId} would exceed credit limit with this invoice",
                        invoice.CustomerId);
                    throw new InvalidOperationException("Invoice would exceed customer credit limit");
                }
            }

            // Add invoice
            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Invoice {InvoiceNumber} created successfully with ID {InvoiceId}",
                invoice.InvoiceNumber, invoice.InvoiceId);

            return invoice;
        }

        /// <summary>
        /// Retrieves an invoice by ID asynchronously.
        /// </summary>
        /// <param name="invoiceId">The invoice ID.</param>
        /// <returns>The invoice if found; otherwise, null.</returns>
        public async Task<Invoice> GetInvoiceByIdAsync(int invoiceId)
        {
            _logger.LogDebug("Retrieving invoice {InvoiceId}", invoiceId);

            var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);

            if (invoice == null || invoice.TenantId != _tenantContext.TenantId)
            {
                _logger.LogWarning("Invoice {InvoiceId} not found or access denied", invoiceId);
                return null;
            }

            return invoice;
        }

        /// <summary>
        /// Retrieves all invoices for the current tenant with optional filtering.
        /// </summary>
        /// <param name="status">Optional status filter.</param>
        /// <param name="customerId">Optional customer ID filter.</param>
        /// <param name="pageNumber">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <returns>List of invoices.</returns>
        public async Task<(IEnumerable<Invoice> Invoices, int TotalCount)> GetInvoicesAsync(
            InvoiceStatus? status = null,
            int? customerId = null,
            int pageNumber = 1,
            int pageSize = 20)
        {
            _logger.LogDebug("Retrieving invoices with filters - Status: {Status}, CustomerId: {CustomerId}",
                status, customerId);

            var query = _unitOfWork.Invoices.AsQueryable()
                .Where(i => i.TenantId == _tenantContext.TenantId && !i.IsDeleted);

            if (status.HasValue)
            {
                query = query.Where(i => i.Status == status.Value);
            }

            if (customerId.HasValue)
            {
                query = query.Where(i => i.CustomerId == customerId.Value);
            }

            var totalCount = query.Count();
            var invoices = query
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (invoices, totalCount);
        }

        /// <summary>
        /// Updates an existing invoice asynchronously.
        /// </summary>
        /// <param name="invoice">The invoice with updated values.</param>
        /// <returns>The updated invoice.</returns>
        public async Task<Invoice> UpdateInvoiceAsync(Invoice invoice)
        {
            _logger.LogInformation("Updating invoice {InvoiceId}", invoice.InvoiceId);

            var existingInvoice = await GetInvoiceByIdAsync(invoice.InvoiceId);
            if (existingInvoice == null)
            {
                throw new KeyNotFoundException($"Invoice {invoice.InvoiceId} not found");
            }

            // Prevent updates to paid or voided invoices
            if (existingInvoice.Status == InvoiceStatus.Paid || existingInvoice.Status == InvoiceStatus.Void)
            {
                throw new InvalidOperationException("Cannot update paid or voided invoices");
            }

            // Recalculate totals
            invoice.CalculateTotals();
            invoice.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Invoice {InvoiceId} updated successfully", invoice.InvoiceId);

            return invoice;
        }

        /// <summary>
        /// Deletes an invoice (soft delete) asynchronously.
        /// </summary>
        /// <param name="invoiceId">The invoice ID to delete.</param>
        /// <returns>True if deleted successfully.</returns>
        public async Task<bool> DeleteInvoiceAsync(int invoiceId)
        {
            _logger.LogInformation("Deleting invoice {InvoiceId}", invoiceId);

            var invoice = await GetInvoiceByIdAsync(invoiceId);
            if (invoice == null)
            {
                return false;
            }

            // Prevent deletion of paid invoices
            if (invoice.Status == InvoiceStatus.Paid || invoice.AmountPaid > 0)
            {
                throw new InvalidOperationException("Cannot delete invoices with payments");
            }

            invoice.IsDeleted = true;
            invoice.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Invoice {InvoiceId} deleted successfully", invoiceId);

            return true;
        }

        /// <summary>
        /// Marks an invoice as sent asynchronously.
        /// </summary>
        /// <param name="invoiceId">The invoice ID.</param>
        /// <returns>The updated invoice.</returns>
        public async Task<Invoice> MarkInvoiceAsSentAsync(int invoiceId)
        {
            _logger.LogInformation("Marking invoice {InvoiceId} as sent", invoiceId);

            var invoice = await GetInvoiceByIdAsync(invoiceId);
            if (invoice == null)
            {
                throw new KeyNotFoundException($"Invoice {invoiceId} not found");
            }

            invoice.MarkAsSent();
            invoice.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Invoice {InvoiceId} marked as sent", invoiceId);

            return invoice;
        }

        /// <summary>
        /// Voids an invoice asynchronously.
        /// </summary>
        /// <param name="invoiceId">The invoice ID.</param>
        /// <returns>The voided invoice.</returns>
        public async Task<Invoice> VoidInvoiceAsync(int invoiceId)
        {
            _logger.LogInformation("Voiding invoice {InvoiceId}", invoiceId);

            var invoice = await GetInvoiceByIdAsync(invoiceId);
            if (invoice == null)
            {
                throw new KeyNotFoundException($"Invoice {invoiceId} not found");
            }

            // Cannot void paid invoices
            if (invoice.Status == InvoiceStatus.Paid)
            {
                throw new InvalidOperationException("Cannot void a paid invoice. Create a credit note instead.");
            }

            invoice.Void();
            invoice.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Invoice {InvoiceId} voided successfully", invoiceId);

            return invoice;
        }

        /// <summary>
        /// Generates PDF for an invoice asynchronously.
        /// </summary>
        /// <param name="invoiceId">The invoice ID.</param>
        /// <returns>URL to the generated PDF.</returns>
        public async Task<string> GeneratePdfAsync(int invoiceId)
        {
            _logger.LogInformation("Generating PDF for invoice {InvoiceId}", invoiceId);

            var invoice = await GetInvoiceByIdAsync(invoiceId);
            if (invoice == null)
            {
                throw new KeyNotFoundException($"Invoice {invoiceId} not found");
            }

            // Generate PDF and upload to Azure Blob Storage
            string pdfUrl = await _pdfService.GenerateInvoicePdfAsync(invoice);

            // Update invoice with PDF URL
            invoice.PdfUrl = pdfUrl;
            invoice.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("PDF generated for invoice {InvoiceId}: {PdfUrl}", invoiceId, pdfUrl);

            return pdfUrl;
        }

        /// <summary>
        /// Retrieves overdue invoices for the current tenant.
        /// </summary>
        /// <returns>List of overdue invoices.</returns>
        public async Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync()
        {
            _logger.LogDebug("Retrieving overdue invoices");

            var invoices = await Task.Run(() =>
                _unitOfWork.Invoices.AsQueryable()
                    .Where(i => i.TenantId == _tenantContext.TenantId
                        && !i.IsDeleted
                        && i.DueDate < DateTime.UtcNow
                        && i.Status != InvoiceStatus.Paid
                        && i.Status != InvoiceStatus.Void)
                    .ToList()
            );

            // Update status to Overdue
            foreach (var invoice in invoices.Where(i => i.Status != InvoiceStatus.Overdue))
            {
                invoice.Status = InvoiceStatus.Overdue;
                _unitOfWork.Invoices.Update(invoice);
            }

            if (invoices.Any())
            {
                await _unitOfWork.CommitAsync();
            }

            return invoices;
        }

        /// <summary>
        /// Gets invoice statistics for the current tenant.
        /// </summary>
        /// <returns>Invoice statistics object.</returns>
        public async Task<InvoiceStatistics> GetStatisticsAsync()
        {
            _logger.LogDebug("Calculating invoice statistics");

            var invoices = await Task.Run(() =>
                _unitOfWork.Invoices.AsQueryable()
                    .Where(i => i.TenantId == _tenantContext.TenantId && !i.IsDeleted)
                    .ToList()
            );

            var statistics = new InvoiceStatistics
            {
                TotalInvoices = invoices.Count,
                DraftInvoices = invoices.Count(i => i.Status == InvoiceStatus.Draft),
                SentInvoices = invoices.Count(i => i.Status == InvoiceStatus.Sent),
                PaidInvoices = invoices.Count(i => i.Status == InvoiceStatus.Paid),
                OverdueInvoices = invoices.Count(i => i.IsOverdue()),
                TotalRevenue = invoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => i.TotalAmount),
                TotalOutstanding = invoices.Where(i => i.Status != InvoiceStatus.Paid && i.Status != InvoiceStatus.Void)
                    .Sum(i => i.BalanceDue)
            };

            return statistics;
        }

        /// <summary>
        /// Generates a unique invoice number for the tenant.
        /// </summary>
        /// <returns>Generated invoice number.</returns>
        private async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var lastInvoice = await Task.Run(() =>
                _unitOfWork.Invoices.AsQueryable()
                    .Where(i => i.TenantId == _tenantContext.TenantId)
                    .OrderByDescending(i => i.InvoiceId)
                    .FirstOrDefault()
            );

            int sequenceNumber = 1;
            if (lastInvoice != null && lastInvoice.InvoiceNumber.StartsWith($"INV-{year}-"))
            {
                if (int.TryParse(lastInvoice.InvoiceNumber.Substring(9), out int lastSequence))
                {
                    sequenceNumber = lastSequence + 1;
                }
            }

            return $"INV-{year}-{sequenceNumber:D4}";
        }
    }

    /// <summary>
    /// Invoice statistics data transfer object.
    /// </summary>
    public class InvoiceStatistics
    {
        public int TotalInvoices { get; set; }
        public int DraftInvoices { get; set; }
        public int SentInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int OverdueInvoices { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalOutstanding { get; set; }
    }
}
