using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceAPI.Domain.Entities
{
    /// <summary>
    /// Represents a line item within an invoice.
    /// </summary>
    public class InvoiceItem
    {
        /// <summary>
        /// Gets or sets the invoice item identifier.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InvoiceItemId { get; set; }

        /// <summary>
        /// Gets or sets the parent invoice identifier.
        /// </summary>
        [Required]
        public int InvoiceId { get; set; }

        /// <summary>
        /// Gets or sets the item description.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,4)")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit price.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the line total before tax and discount (Quantity * UnitPrice).
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        /// <summary>
        /// Gets or sets the tax rate percentage (e.g., 10 for 10%).
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; }

        /// <summary>
        /// Gets or sets the calculated tax amount.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Gets or sets the discount percentage (e.g., 5 for 5%).
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal DiscountPercentage { get; set; }

        /// <summary>
        /// Gets or sets the calculated discount amount.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Gets or sets the sort order for display.
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Navigation property to the parent invoice.
        /// </summary>
        [ForeignKey(nameof(InvoiceId))]
        public virtual Invoice Invoice { get; set; }

        /// <summary>
        /// Calculates line total, tax, and discount amounts.
        /// </summary>
        public void CalculateAmounts()
        {
            LineTotal = Quantity * UnitPrice;
            DiscountAmount = LineTotal * (DiscountPercentage / 100);
            decimal amountAfterDiscount = LineTotal - DiscountAmount;
            TaxAmount = amountAfterDiscount * (TaxRate / 100);
        }
    }
}
