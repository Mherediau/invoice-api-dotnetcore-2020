using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceAPI.Domain.Entities
{
    /// <summary>
    /// Represents a customer in the system.
    /// Customers are tenant-scoped for multi-tenancy support.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier for multi-tenancy isolation.
        /// </summary>
        [Required]
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the unique customer code (unique per tenant).
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CustomerCode { get; set; }

        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the phone number.
        /// </summary>
        [MaxLength(50)]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the billing address (stored as JSON).
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string BillingAddress { get; set; }

        /// <summary>
        /// Gets or sets the shipping address (stored as JSON).
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string ShippingAddress { get; set; }

        /// <summary>
        /// Gets or sets the credit limit for the customer.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal CreditLimit { get; set; }

        /// <summary>
        /// Gets or sets the current outstanding balance.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingBalance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the customer is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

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
        /// Gets or sets a value indicating whether this customer is deleted (soft delete).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Navigation property to the tenant.
        /// </summary>
        [ForeignKey(nameof(TenantId))]
        public virtual Tenant Tenant { get; set; }

        /// <summary>
        /// Navigation property to customer invoices.
        /// </summary>
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

        /// <summary>
        /// Navigation property to customer payments.
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        /// <summary>
        /// Checks if customer has exceeded credit limit.
        /// </summary>
        /// <returns>True if credit limit is exceeded.</returns>
        public bool IsCreditLimitExceeded()
        {
            return OutstandingBalance > CreditLimit;
        }
    }
}
