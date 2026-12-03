namespace BankLoanPortal;

// Class: a loan product configured by the Bank Administrator
public class LoanProduct
{
    public string Code { get; }
    public string Category { get; }          // Car, Bike, House, Business ...
    public double AnnualInterestRate { get; private set; }
    public int TermMonths { get; }
    public bool IsActive { get; private set; } = true;

    public LoanProduct(string code, string category, double rate, int termMonths)
    {
        Code = code;
        Category = category;
        AnnualInterestRate = rate;
        TermMonths = termMonths;
    }

    // Method: behaviour that changes the object's state
    public void UpdateRate(double newRate)
    {
        if (newRate <= 0) throw new ArgumentException("Rate must be positive.");
        AnnualInterestRate = newRate;
    }

    public void Deactivate() => IsActive = false;

    // Method: standard EMI (equated monthly instalment) formula
    public decimal CalculateMonthlyInstalment(decimal principal)
    {
        double r = AnnualInterestRate / 12 / 100;
        double n = TermMonths;
        double emi = (double)principal * r * Math.Pow(1 + r, n) / (Math.Pow(1 + r, n) - 1);
        return Math.Round((decimal)emi, 2);
    }
}
