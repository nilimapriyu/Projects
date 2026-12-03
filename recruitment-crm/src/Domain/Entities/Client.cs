using RecruitmentCrm.Domain.Common;

namespace RecruitmentCrm.Domain.Entities;

public class Client : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "US";
    public string City { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public decimal DefaultFeePercentage { get; set; } = 15.0m;
    public int DefaultPaymentTermsDays { get; set; } = 30;
    public int ReplacementGuaranteeDays { get; set; } = 90;

    public ICollection<ClientContact> Contacts { get; set; } = new List<ClientContact>();
    public ICollection<ClientContract> Contracts { get; set; } = new List<ClientContract>();
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}

public class ClientContact : BaseTenantEntity
{
    public Guid ClientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneE164 { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }

    public Client? Client { get; set; }
}

public class ClientContract : BaseTenantEntity
{
    public Guid ClientId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public decimal FeePercentage { get; set; }
    public int PaymentTermsDays { get; set; }
    public int ReplacementGuaranteeDays { get; set; } = 90;
    public string CurrencyCode { get; set; } = "USD";
    public DateTime ValidFromUtc { get; set; }
    public DateTime ValidToUtc { get; set; }
    public string Status { get; set; } = "Active";

    public Client? Client { get; set; }
}

