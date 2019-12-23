using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceAPI.Domain.Entities
{
    /// <summary>
    /// Represents a tenant (organization/company) in the multi-tenant system.
    /// Each tenant has isolated data and configuration.
    /// </summary>
    public class Tenant
    {
        /// <summary>
        /// Gets or sets the tenant identifier (GUID for security).
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the tenant name/company name.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the unique domain/subdomain for the tenant.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Domain { get; set; }

        /// <summary>
        /// Gets or sets the tenant email address.
        /// </summary>
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the tenant phone number.
        /// </summary>
        [MaxLength(50)]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the company logo URL.
        /// </summary>
        [MaxLength(500)]
        public string LogoUrl { get; set; }

        /// <summary>
        /// Gets or sets the subscription plan (Free, Basic, Premium, Enterprise).
        /// </summary>
        [MaxLength(50)]
        public string SubscriptionPlan { get; set; }

        /// <summary>
        /// Gets or sets the subscription expiry date.
        /// </summary>
        public DateTime? SubscriptionExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the tenant is active.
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
        /// Navigation property to customers belonging to this tenant.
        /// </summary>
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

        /// <summary>
        /// Navigation property to invoices belonging to this tenant.
        /// </summary>
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

        /// <summary>
        /// Navigation property to payments belonging to this tenant.
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
