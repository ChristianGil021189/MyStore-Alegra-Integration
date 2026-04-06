using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

public class AlegraIntegrationDbContext : DbContext
{
    public AlegraIntegrationDbContext(DbContextOptions<AlegraIntegrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<SalesInvoiceItem> SalesInvoiceItems => Set<SalesInvoiceItem>();
    public DbSet<SalesInvoicePayment> SalesInvoicePayments => Set<SalesInvoicePayment>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientAddress> ClientAddresses => Set<ClientAddress>();
    public DbSet<ClientIdentification> ClientIdentifications => Set<ClientIdentification>();
    public DbSet<NumberTemplate> NumberTemplates => Set<NumberTemplate>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<PriceList> PriceLists => Set<PriceList>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<ProductPrice> ProductPrices => Set<ProductPrice>();
    public DbSet<ProductWarehouseStock> ProductWarehouseStocks => Set<ProductWarehouseStock>();
    public DbSet<PrintingTemplate> PrintingTemplates => Set<PrintingTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("alegra");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlegraIntegrationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}