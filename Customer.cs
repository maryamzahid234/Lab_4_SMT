namespace BankLoanPortal;

// Class: blueprint for a registered customer of the portal
public class Customer
{
    // Private field (encapsulated data)
    private string _email;

    // Auto-implemented properties
    public int CustomerId { get; }
    public string FullName { get; set; }
    public decimal MonthlyIncome { get; set; }

    // Property with validation logic in the setter
    public string Email
    {
        get => _email;
        set
        {
            if (!value.Contains('@'))
                throw new ArgumentException("Invalid email address.");
            _email = value;
        }
    }

    // Parameterised constructor
    public Customer(int id, string name, string email, decimal income)
    {
        CustomerId = id;
        FullName = name;
        _email = string.Empty;
        Email = email;          // goes through the validating setter
        MonthlyIncome = income;
    }

    public override string ToString() =>
        $"Customer #{CustomerId}: {FullName} <{Email}>, income Rs. {MonthlyIncome:N0}";
}
