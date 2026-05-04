namespace InsuranceApp.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public DateOnly DateOfBirth { get; private set; }
    public string Address { get; private set; } = string.Empty;

    private readonly List<Policy> _policies = [];
    public IReadOnlyCollection<Policy> Policies => _policies.AsReadOnly();

    private Customer() { }

    public static Customer Create(string firstName, string lastName, string email, string phone, DateOnly dateOfBirth, string address)
    {
        return new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            DateOfBirth = dateOfBirth,
            Address = address
        };
    }

    public void Update(string firstName, string lastName, string phone, string address)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Address = address;
        SetUpdatedAt();
    }

    public string FullName => $"{FirstName} {LastName}";
}
