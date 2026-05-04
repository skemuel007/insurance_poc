using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Domain.Entities;

public class Policy : BaseEntity
{
    public string PolicyNumber { get; private set; } = string.Empty;
    public PolicyType Type { get; private set; }
    public PolicyStatus Status { get; private set; }
    public decimal PremiumAmount { get; private set; }
    public decimal CoverageAmount { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;

    private readonly List<Claim> _claims = [];
    public IReadOnlyCollection<Claim> Claims => _claims.AsReadOnly();

    private Policy() { }

    public static Policy Create(Guid customerId, PolicyType type, decimal premium, decimal coverage, DateOnly startDate, DateOnly endDate)
    {
        return new Policy
        {
            PolicyNumber = GeneratePolicyNumber(),
            CustomerId = customerId,
            Type = type,
            Status = PolicyStatus.Draft,
            PremiumAmount = premium,
            CoverageAmount = coverage,
            StartDate = startDate,
            EndDate = endDate
        };
    }

    public void Activate() => Status = PolicyStatus.Active;
    public void Cancel() => Status = PolicyStatus.Cancelled;
    public void Expire() => Status = PolicyStatus.Expired;

    private static string GeneratePolicyNumber() =>
        $"POL-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
}
