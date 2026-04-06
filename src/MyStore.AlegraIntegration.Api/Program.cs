using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Application.Interfaces.Services.Products;
using MyStore.AlegraIntegration.Application.Services;
using MyStore.AlegraIntegration.Application.Services.Invoices;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Clients;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Mappers;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Options;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Resolvers;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Services;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<AlegraOptions>(
    builder.Configuration.GetSection(AlegraOptions.SectionName));

builder.Services.AddDbContextFactory<AlegraIntegrationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IAlegraApiClient, AlegraApiClient>();
builder.Services.AddScoped<IAlegraInvoiceApiClient, AlegraInvoiceApiClient>();
builder.Services.AddScoped<IInvoiceDomainMapper, InvoiceDomainMapper>();
builder.Services.AddScoped<IInvoiceReferenceResolver, InvoiceReferenceResolver>();
builder.Services.AddScoped<IInvoicePersistenceService, InvoicePersistenceService>();
builder.Services.AddScoped<ISalesInvoiceSyncService, SalesInvoiceSyncService>();
builder.Services.AddScoped<ISyncCheckpointService, SyncCheckpointService>();
builder.Services.AddScoped<IAlegraProductApiClient, AlegraProductApiClient>();
builder.Services.AddScoped<IProductReferenceResolver, ProductReferenceResolver>();
builder.Services.AddScoped<IProductDomainMapper, ProductDomainMapper>();
builder.Services.AddScoped<IProductPersistenceService, ProductPersistenceService>();
builder.Services.AddScoped<IProductSyncService, ProductSyncService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();