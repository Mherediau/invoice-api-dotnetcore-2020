using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InvoiceAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceAPI.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework Core database context for Invoice API.
    /// Implements multi-tenancy through global query filters.
    /// </summary>
    public class InvoiceDbContext : DbContext
    {
        private readonly ITenantContext _tenantContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="InvoiceDbContext"/> class.
        /// </summary>
        public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options, ITenantContext tenantContext)
            : base(options)
        {
            _tenantContext = tenantContext;
        }

        /// <summary>
        /// Gets or sets the Tenants DbSet.
        /// </summary>
        public DbSet<Tenant> Tenants { get; set; }

        /// <summary>
        /// Gets or sets the Customers DbSet.
        /// </summary>
        public DbSet<Customer> Customers { get; set; }

        /// <summary>
        /// Gets or sets the Invoices DbSet.
        /// </summary>
        public DbSet<Invoice> Invoices { get; set; }

        /// <summary>
        /// Gets or sets the InvoiceItems DbSet.
        /// </summary>
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        /// <summary>
        /// Gets or sets the Payments DbSet.
        /// </summary>
        public DbSet<Payment> Payments { get; set; }

        /// <summary>
        /// Configures entity mappings and relationships.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureTenant(modelBuilder);
            ConfigureCustomer(modelBuilder);
            ConfigureInvoice(modelBuilder);
            ConfigureInvoiceItem(modelBuilder);
            ConfigurePayment(modelBuilder);
            ApplyGlobalQueryFilters(modelBuilder);
            CreateIndexes(modelBuilder);
        }

        /// <summary>
        /// Configures the Tenant entity.
        /// </summary>
        private void ConfigureTenant(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("Tenants");
                entity.HasKey(t => t.TenantId);

                entity.Property(t => t.Name).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Domain).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Email).IsRequired().HasMaxLength(200);
                entity.Property(t => t.SubscriptionPlan).HasMaxLength(50);

                entity.HasIndex(t => t.Domain).IsUnique();

                // Tenant owns all related entities
                entity.HasMany(t => t.Customers)
                    .WithOne(c => c.Tenant)
                    .HasForeignKey(c => c.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(t => t.Invoices)
                    .WithOne(i => i.Tenant)
                    .HasForeignKey(i => i.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(t => t.Payments)
                    .WithOne(p => p.Tenant)
                    .HasForeignKey(p => p.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        /// <summary>
        /// Configures the Customer entity.
        /// </summary>
        private void ConfigureCustomer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(c => c.CustomerId);

                entity.Property(c => c.CustomerCode).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Phone).HasMaxLength(20);
                entity.Property(c => c.BillingAddress).HasColumnType("nvarchar(max)");
                entity.Property(c => c.ShippingAddress).HasColumnType("nvarchar(max)");
                entity.Property(c => c.CreditLimit).HasColumnType("decimal(18,2)");
                entity.Property(c => c.OutstandingBalance).HasColumnType("decimal(18,2)");

                entity.HasIndex(c => new { c.TenantId, c.CustomerCode }).IsUnique();

                entity.HasMany(c => c.Invoices)
                    .WithOne(i => i.Customer)
                    .HasForeignKey(i => i.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Payments)
                    .WithOne(p => p.Customer)
                    .HasForeignKey(p => p.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        /// <summary>
        /// Configures the Invoice entity.
        /// </summary>
        private void ConfigureInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(i => i.InvoiceId);

                entity.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(50);
                entity.Property(i => i.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(i => i.TaxAmount).HasColumnType("decimal(18,2)");
                entity.Property(i => i.DiscountAmount).HasColumnType("decimal(18,2)");
                entity.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(i => i.AmountPaid).HasColumnType("decimal(18,2)");
                entity.Property(i => i.BalanceDue).HasColumnType("decimal(18,2)");
                entity.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
                entity.Property(i => i.Notes).HasColumnType("nvarchar(max)");
                entity.Property(i => i.Terms).HasColumnType("nvarchar(max)");
                entity.Property(i => i.PdfUrl).HasMaxLength(500);

                entity.HasIndex(i => new { i.TenantId, i.InvoiceNumber }).IsUnique();
                entity.HasIndex(i => i.InvoiceDate);
                entity.HasIndex(i => i.DueDate);
                entity.HasIndex(i => i.Status);

                entity.HasMany(i => i.InvoiceItems)
                    .WithOne(ii => ii.Invoice)
                    .HasForeignKey(ii => ii.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(i => i.Payments)
                    .WithOne(p => p.Invoice)
                    .HasForeignKey(p => p.InvoiceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        /// <summary>
        /// Configures the InvoiceItem entity.
        /// </summary>
        private void ConfigureInvoiceItem(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.ToTable("InvoiceItems");
                entity.HasKey(ii => ii.InvoiceItemId);

                entity.Property(ii => ii.Description).IsRequired().HasMaxLength(500);
                entity.Property(ii => ii.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(ii => ii.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(ii => ii.LineTotal).HasColumnType("decimal(18,2)");
                entity.Property(ii => ii.TaxRate).HasColumnType("decimal(5,2)");
                entity.Property(ii => ii.TaxAmount).HasColumnType("decimal(18,2)");
                entity.Property(ii => ii.DiscountPercentage).HasColumnType("decimal(5,2)");
                entity.Property(ii => ii.DiscountAmount).HasColumnType("decimal(18,2)");

                entity.HasIndex(ii => ii.InvoiceId);
            });
        }

        /// <summary>
        /// Configures the Payment entity.
        /// </summary>
        private void ConfigurePayment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payments");
                entity.HasKey(p => p.PaymentId);

                entity.Property(p => p.PaymentNumber).IsRequired().HasMaxLength(50);
                entity.Property(p => p.PaymentAmount).HasColumnType("decimal(18,2)");
                entity.Property(p => p.PaymentMethod).HasConversion<string>().HasMaxLength(50);
                entity.Property(p => p.ReferenceNumber).HasMaxLength(100);
                entity.Property(p => p.Notes).HasColumnType("nvarchar(max)");
                entity.Property(p => p.CreatedBy).HasMaxLength(100);

                entity.HasIndex(p => new { p.TenantId, p.PaymentNumber }).IsUnique();
                entity.HasIndex(p => p.PaymentDate);
                entity.HasIndex(p => p.CustomerId);
                entity.HasIndex(p => p.InvoiceId);
            });
        }

        /// <summary>
        /// Applies global query filters for multi-tenancy and soft delete.
        /// </summary>
        private void ApplyGlobalQueryFilters(ModelBuilder modelBuilder)
        {
            // Apply tenant filter to all tenant-scoped entities
            modelBuilder.Entity<Customer>().HasQueryFilter(c =>
                c.TenantId == _tenantContext.TenantId && !c.IsDeleted);

            modelBuilder.Entity<Invoice>().HasQueryFilter(i =>
                i.TenantId == _tenantContext.TenantId && !i.IsDeleted);

            modelBuilder.Entity<Payment>().HasQueryFilter(p =>
                p.TenantId == _tenantContext.TenantId && !p.IsDeleted);

            // Soft delete filter for Tenant
            modelBuilder.Entity<Tenant>().HasQueryFilter(t => !t.IsDeleted);
        }

        /// <summary>
        /// Creates database indexes for optimized queries.
        /// </summary>
        private void CreateIndexes(ModelBuilder modelBuilder)
        {
            // Composite indexes for common query patterns
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => new { i.TenantId, i.CustomerId, i.Status });

            modelBuilder.Entity<Payment>()
                .HasIndex(p => new { p.TenantId, p.CustomerId, p.PaymentDate });

            modelBuilder.Entity<Customer>()
                .HasIndex(c => new { c.TenantId, c.IsActive });
        }

        /// <summary>
        /// Overrides SaveChangesAsync to automatically set audit fields.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is IHasCreatedAt createdEntity)
                    {
                        createdEntity.CreatedAt = DateTime.UtcNow;
                    }
                }

                if (entry.State == EntityState.Modified)
                {
                    if (entry.Entity is IHasUpdatedAt updatedEntity)
                    {
                        updatedEntity.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Interface for entities with CreatedAt timestamp.
    /// </summary>
    public interface IHasCreatedAt
    {
        DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Interface for entities with UpdatedAt timestamp.
    /// </summary>
    public interface IHasUpdatedAt
    {
        DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Interface for tenant context providing current tenant information.
    /// </summary>
    public interface ITenantContext
    {
        Guid TenantId { get; }
        string TenantName { get; }
    }
}
