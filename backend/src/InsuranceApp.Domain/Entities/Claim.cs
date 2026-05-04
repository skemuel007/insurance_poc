using InsuranceApp.Domain.Enums;

namespace InsuranceApp.Domain.Entities;

public class Claim : BaseEntity
{
    public string ClaimNumber { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal ClaimedAmount { get; private set; }
    public decimal? ApprovedAmount { get; private set; }
    public ClaimStatus Status { get; private set; }
    public DateOnly IncidentDate { get; private set; }
    public string? RejectionReason { get; private set; }
    public Guid PolicyId { get; private set; }
    public Policy Policy { get; private set; } = null!;

    private Claim() { }

    public static Claim Create(Guid policyId, string description, decimal claimedAmount, DateOnly incidentDate)
    {
        return new Claim
        {
            ClaimNumber = GenerateClaimNumber(),
            PolicyId = policyId,
            Description = description,
            ClaimedAmount = claimedAmount,
            IncidentDate = incidentDate,
            Status = ClaimStatus.Submitted
        };
    }

    public void Approve(decimal approvedAmount)
    {
        Status = ClaimStatus.Approved;
        ApprovedAmount = approvedAmount;
        SetUpdatedAt();
    }

    public void Reject(string reason)
    {
        Status = ClaimStatus.Rejected;
        RejectionReason = reason;
        SetUpdatedAt();
    }

    public void Settle()
    {
        Status = ClaimStatus.Settled;
        SetUpdatedAt();
    }

    private static string GenerateClaimNumber() =>
        $"CLM-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
}
