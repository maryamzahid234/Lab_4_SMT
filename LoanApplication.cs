namespace BankLoanPortal;

// Class: a customer's application for a loan product
public class LoanApplication
{
    // Static member: shared by ALL objects of the class
    private static int _nextId = 101;
    public static int TotalApplications { get; private set; }

    public int ApplicationId { get; }
    public Customer Applicant { get; }       // composition: has-a Customer
    public LoanProduct Product { get; }      // composition: has-a LoanProduct
    public decimal RequestedAmount { get; }
    public string Status { get; private set; }

    public LoanApplication(Customer applicant, LoanProduct product, decimal amount)
    {
        ApplicationId = _nextId++;
        Applicant = applicant;
        Product = product;
        RequestedAmount = amount;
        Status = "Pending";                  // FR-3.3: default status
        TotalApplications++;
    }

    // FR-4.3 / 4.4: dual-verification rule
    public void ApplyDecisions(bool officer1Approves, bool officer2Approves)
    {
        Status = (officer1Approves && officer2Approves) ? "Approved" : "Rejected";
    }

    public void DisplaySummary()
    {
        Console.WriteLine($"[APP-{ApplicationId}] {Applicant.FullName,-18} | " +
                          $"{Product.Category,-6} | Rs. {RequestedAmount,12:N0} | " +
                          $"EMI Rs. {Product.CalculateMonthlyInstalment(RequestedAmount),10:N2} | {Status}");
    }
}
