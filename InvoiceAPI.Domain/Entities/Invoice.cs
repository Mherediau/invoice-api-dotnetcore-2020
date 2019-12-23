using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceAPI.Domain.Entities
{
    /// <summary>
    /// Represents an invoice in the system.
    /// Invoices are tenant-scoped for multi-tenancy support.
    /// </summary>
    public class Invoice
    {
        /// <summary>
        /// Gets or sets the invoice identifier.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InvoiceId { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier for multi-tenancy isolation.
        /// </summary>
        [Required]
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        [Required]
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the unique invoice number (unique per tenant).
        /// Format: INV-YYYY-NNNN (e.g., INV-2020-0001)
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string InvoiceNumber { get; set; }

        /// <summary>
        /// Gets or sets the invoice date.
        /// </summary>
        [Required]
        public DateTime InvoiceDate { get; set; }

        /// <summary>
        /// Gets or sets the payment due date.
        /// </summary>
        [Required]
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets or sets the subtotal amount (sum of all line items before tax and discount).
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        /// <summary>
        /// Gets or sets the total tax amount.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Gets or sets the total discount amount.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Gets or sets the total invoice amount (SubTotal + TaxAmount - DiscountAmount).
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the amount already paid against this invoice.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// Gets or sets the remaining balance due (TotalAmount - AmountPaid).
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceDue { get; set; }

        /// <summary>
        /// Gets or sets the current status of the invoice.
        /// </summary>
        [Required]
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

        /// <summary>
        /// Gets or sets additional notes for the invoice.
        /// </summary>
        [MaxLength(1000)]
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets payment terms (e.g., "Net 30", "Due on receipt").
        /// </summary>
        [MaxLength(200)]
        public string Terms { get; set; }

        /// <summary>
        /// Gets or sets the URL to the generated PDF invoice in Azure Blob Storage.
        /// </summary>
        [MaxLength(500)]
        public string PdfUrl { get; set; }

        /// <summary>
        /// Gets or sets the date when invoice was sent to customer.
        /// </summary>
        public DateTime? SentDate { get; set; }

        /// <summary>
        /// Gets or sets the date when invoice was fully paid.
        /// </summary>
        public DateTime? PaidDate { get; set; }

        /// <summary>
        /// Gets or sets the date when invoice was voided.
        /// </summary>
        public DateTime? VoidedDate { get; set; }

        /// <summary>
        /// Gets or sets the user ID who created the invoice.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the last update timestamp.
        /// </summary>
        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets a value indicating whether this invoice is deleted (soft delete).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Navigation property to the tenant.
        /// </summary>
        [ForeignKey(nameof(TenantId))]
        public virtual Tenant Tenant { get; set; }

        /// <summary>
        /// Navigation property to the customer.
        /// </summary>
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Navigation property to invoice line items.
        /// </summary>
        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

        /// <summary>
        /// Navigation property to payments applied to this invoice.
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        /// <summary>
        /// Calculates totals based on line items.
        /// </summary>
        public void CalculateTotals()
        {
            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;

            foreach (var item in InvoiceItems)
            {
                SubTotal += item.LineTotal;
                TaxAmount += item.TaxAmount;
                DiscountAmount += item.DiscountAmount;
            }

            TotalAmount = SubTotal + TaxAmount - DiscountAmount;
            BalanceDue = TotalAmount - AmountPaid;
        }

        /// <summary>
        /// Marks invoice as sent.
        /// </summary>
        public void MarkAsSent()
        {
            if (Status == InvoiceStatus.Draft)
            {
                Status = InvoiceStatus.Sent;
                SentDate = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Applies a payment to the invoice.
        /// </summary>
        /// <param name="paymentAmount">Amount being paid.</param>
        public void ApplyPayment(decimal paymentAmount)
        {
            AmountPaid += paymentAmount;
            BalanceDue = TotalAmount - AmountPaid;

            if (BalanceDue <= 0)
            {
                Status = InvoiceStatus.Paid;
                PaidDate = DateTime.UtcNow;
            }
            else if (AmountPaid > 0)
            {
                Status = InvoiceStatus.PartiallyPaid;
            }
        }

        /// <summary>
        /// Checks if invoice is overdue.
        /// </summary>
        /// <returns>True if invoice is overdue.</returns>
        public bool IsOverdue()
        {
            return Status != InvoiceStatus.Paid
                && Status != InvoiceStatus.Void
                && DueDate < DateTime.UtcNow;
        }

        /// <summary>
        /// Voids the invoice.
        /// </summary>
        public void Void()
        {
            Status = InvoiceStatus.Void;
            VoidedDate = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Enumeration of invoice status values.
    /// </summary>
    public enum InvoiceStatus
    {
        /// <summary>
        /// Invoice is in draft state, not sent yet.
        /// </summary>
        Draft = 0,

        /// <summary>
        /// Invoice has been sent to customer.
        /// </summary>
        Sent = 1,

        /// <summary>
        /// Invoice has been partially paid.
        /// </summary>
        PartiallyPaid = 2,

        /// <summary>
        /// Invoice has been fully paid.
        /// </summary>
        Paid = 3,

        /// <summary>
        /// Invoice is overdue (past due date).
        /// </summary>
        Overdue = 4,

        /// <summary>
        /// Invoice has been voided/cancelled.
        /// </summary>
        Void = 5
    }
}
