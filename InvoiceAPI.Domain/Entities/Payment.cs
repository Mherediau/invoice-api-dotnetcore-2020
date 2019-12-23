using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceAPI.Domain.Entities
{
    /// <summary>
    /// Represents a payment transaction in the system.
    /// Payments are tenant-scoped for multi-tenancy support.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Gets or sets the payment identifier.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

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
        /// Gets or sets the invoice identifier this payment is applied to.
        /// </summary>
        [Required]
        public int InvoiceId { get; set; }

        /// <summary>
        /// Gets or sets the unique payment number.
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string PaymentNumber { get; set; }

        /// <summary>
        /// Gets or sets the payment date.
        /// </summary>
        [Required]
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Gets or sets the payment amount.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaymentAmount { get; set; }

        /// <summary>
        /// Gets or sets the payment method used.
        /// </summary>
        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        /// <summary>
        /// Gets or sets the external reference number (e.g., check number, transaction ID).
        /// </summary>
        [MaxLength(100)]
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets additional notes about the payment.
        /// </summary>
        [MaxLength(500)]
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the user ID who created the payment record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets a value indicating whether this payment is deleted (soft delete).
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
        /// Navigation property to the invoice.
        /// </summary>
        [ForeignKey(nameof(InvoiceId))]
        public virtual Invoice Invoice { get; set; }
    }

    /// <summary>
    /// Enumeration of payment methods.
    /// </summary>
    public enum PaymentMethod
    {
        /// <summary>
        /// Cash payment.
        /// </summary>
        Cash = 0,

        /// <summary>
        /// Check payment.
        /// </summary>
        Check = 1,

        /// <summary>
        /// Credit card payment.
        /// </summary>
        CreditCard = 2,

        /// <summary>
        /// Debit card payment.
        /// </summary>
        DebitCard = 3,

        /// <summary>
        /// Bank transfer/wire.
        /// </summary>
        BankTransfer = 4,

        /// <summary>
        /// ACH/direct debit.
        /// </summary>
        ACH = 5,

        /// <summary>
        /// PayPal payment.
        /// </summary>
        PayPal = 6,

        /// <summary>
        /// Other payment method.
        /// </summary>
        Other = 99
    }
}
