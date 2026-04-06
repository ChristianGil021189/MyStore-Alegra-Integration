namespace MyStore.AlegraIntegration.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Identification { get; set; }
    public string? PhonePrimary { get; set; }
    public string? PhoneSecondary { get; set; }
    public string? Fax { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Regime { get; set; }
    public string? IdentificationType { get; set; }
    public string? BranchOffice { get; set; }
    public string? KindOfPerson { get; set; }

    public int? AddressId { get; set; }
    public int? IdentificationInfoId { get; set; }

    public ClientAddress? Address { get; set; }
    public ClientIdentification? IdentificationInfo { get; set; }

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}