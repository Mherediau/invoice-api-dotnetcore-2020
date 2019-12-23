using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InvoiceAPI.Application.Services;
using InvoiceAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InvoiceAPI.Web.Controllers
{
    /// <summary>
    /// API controller for managing invoices.
    /// Provides endpoints for CRUD operations, status management, and PDF generation.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class InvoicesController : ControllerBase
    {
        private readonly InvoiceService _invoiceService;
        private readonly ILogger<InvoicesController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoicesController"/> class.
        /// </summary>
        public InvoicesController(InvoiceService invoiceService, ILogger<InvoicesController> logger)
        {
            _invoiceService = invoiceService ?? throw new ArgumentNullException(nameof(invoiceService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Creates a new invoice.
        /// </summary>
        /// <param name="invoice">The invoice data.</param>
        /// <returns>The created invoice with HTTP 201.</returns>
        /// <response code="201">Invoice created successfully</response>
        /// <response code="400">Invalid invoice data</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost]
        [ProducesResponseType(typeof(Invoice), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Invoice>> CreateInvoice([FromBody] Invoice invoice)
        {
            _logger.LogInformation("Creating new invoice for customer {CustomerId}", invoice.CustomerId);

            try
            {
                var createdInvoice = await _invoiceService.CreateInvoiceAsync(invoice);
                return CreatedAtAction(nameof(GetInvoice), new { id = createdInvoice.InvoiceId }, createdInvoice);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to create invoice: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves an invoice by ID.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <returns>The invoice if found.</returns>
        /// <response code="200">Invoice retrieved successfully</response>
        /// <response code="404">Invoice not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Invoice), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Invoice>> GetInvoice(int id)
        {
            _logger.LogDebug("Retrieving invoice {InvoiceId}", id);

            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound(new { error = $"Invoice {id} not found" });
            }

            return Ok(invoice);
        }

        /// <summary>
        /// Retrieves all invoices with optional filtering and pagination.
        /// </summary>
        /// <param name="status">Optional status filter.</param>
        /// <param name="customerId">Optional customer ID filter.</param>
        /// <param name="pageNumber">Page number (default: 1).</param>
        /// <param name="pageSize">Page size (default: 20, max: 100).</param>
        /// <returns>List of invoices with pagination metadata.</returns>
        /// <response code="200">Invoices retrieved successfully</response>
        [HttpGet]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetInvoices(
            [FromQuery] InvoiceStatus? status = null,
            [FromQuery] int? customerId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            _logger.LogDebug("Retrieving invoices - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);

            if (pageSize > 100) pageSize = 100;

            var (invoices, totalCount) = await _invoiceService.GetInvoicesAsync(status, customerId, pageNumber, pageSize);

            var response = new
            {
                data = invoices,
                pagination = new
                {
                    currentPage = pageNumber,
                    pageSize,
                    totalCount,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            };

            return Ok(response);
        }

        /// <summary>
        /// Updates an existing invoice.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <param name="invoice">The updated invoice data.</param>
        /// <returns>The updated invoice.</returns>
        /// <response code="200">Invoice updated successfully</response>
        /// <response code="400">Invalid data or business rule violation</response>
        /// <response code="404">Invoice not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Invoice), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Invoice>> UpdateInvoice(int id, [FromBody] Invoice invoice)
        {
            _logger.LogInformation("Updating invoice {InvoiceId}", id);

            if (id != invoice.InvoiceId)
            {
                return BadRequest(new { error = "Invoice ID mismatch" });
            }

            try
            {
                var updatedInvoice = await _invoiceService.UpdateInvoiceAsync(invoice);
                return Ok(updatedInvoice);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Deletes an invoice (soft delete).
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <returns>No content if successful.</returns>
        /// <response code="204">Invoice deleted successfully</response>
        /// <response code="400">Cannot delete invoice with payments</response>
        /// <response code="404">Invoice not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            _logger.LogInformation("Deleting invoice {InvoiceId}", id);

            try
            {
                var result = await _invoiceService.DeleteInvoiceAsync(id);
                if (!result)
                {
                    return NotFound(new { error = $"Invoice {id} not found" });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Marks an invoice as sent.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <returns>The updated invoice.</returns>
        /// <response code="200">Invoice marked as sent</response>
        /// <response code="404">Invoice not found</response>
        [HttpPut("{id}/send")]
        [ProducesResponseType(typeof(Invoice), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Invoice>> MarkAsSent(int id)
        {
            _logger.LogInformation("Marking invoice {InvoiceId} as sent", id);

            try
            {
                var invoice = await _invoiceService.MarkInvoiceAsSentAsync(id);
                return Ok(invoice);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Voids an invoice.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <returns>The voided invoice.</returns>
        /// <response code="200">Invoice voided successfully</response>
        /// <response code="400">Cannot void paid invoice</response>
        /// <response code="404">Invoice not found</response>
        [HttpPut("{id}/void")]
        [ProducesResponseType(typeof(Invoice), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Invoice>> VoidInvoice(int id)
        {
            _logger.LogInformation("Voiding invoice {InvoiceId}", id);

            try
            {
                var invoice = await _invoiceService.VoidInvoiceAsync(id);
                return Ok(invoice);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Generates PDF for an invoice.
        /// </summary>
        /// <param name="id">The invoice ID.</param>
        /// <returns>URL to the generated PDF.</returns>
        /// <response code="200">PDF generated successfully</response>
        /// <response code="404">Invoice not found</response>
        [HttpGet("{id}/pdf")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<object>> GeneratePdf(int id)
        {
            _logger.LogInformation("Generating PDF for invoice {InvoiceId}", id);

            try
            {
                var pdfUrl = await _invoiceService.GeneratePdfAsync(id);
                return Ok(new { pdfUrl });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all overdue invoices.
        /// </summary>
        /// <returns>List of overdue invoices.</returns>
        /// <response code="200">Overdue invoices retrieved successfully</response>
        [HttpGet("overdue")]
        [ProducesResponseType(typeof(IEnumerable<Invoice>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Invoice>>> GetOverdueInvoices()
        {
            _logger.LogDebug("Retrieving overdue invoices");

            var invoices = await _invoiceService.GetOverdueInvoicesAsync();
            return Ok(invoices);
        }

        /// <summary>
        /// Retrieves invoice statistics.
        /// </summary>
        /// <returns>Invoice statistics including totals and revenue.</returns>
        /// <response code="200">Statistics retrieved successfully</response>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(InvoiceStatistics), StatusCodes.Status200OK)]
        public async Task<ActionResult<InvoiceStatistics>> GetStatistics()
        {
            _logger.LogDebug("Retrieving invoice statistics");

            var statistics = await _invoiceService.GetStatisticsAsync();
            return Ok(statistics);
        }

        /// <summary>
        /// Health check endpoint.
        /// </summary>
        /// <returns>Service status.</returns>
        [HttpGet("health")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", service = "InvoiceAPI", timestamp = DateTime.UtcNow });
        }
    }
}
