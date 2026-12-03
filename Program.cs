using BankLoanPortal;

Console.WriteLine("=== Lab 04: Classes & Objects - Online Bank Loan Portal ===\n");

// 1. Creating objects with the 'new' keyword (constructor call)
Customer c1 = new Customer(1, "Muhammad Abdullah", "abdullah@mail.com", 180000);
Customer c2 = new Customer(2, "Ali Raza", "ali.raza@mail.com", 250000);
Console.WriteLine(c1);
Console.WriteLine(c2);

LoanProduct carLoan = new LoanProduct("CAR-01", "Car", 14.5, 60);
LoanProduct houseLoan = new LoanProduct("HSE-01", "House", 11.0, 240);

// 2. Objects composed of other objects
LoanApplication app1 = new LoanApplication(c1, carLoan, 2_500_000);
LoanApplication app2 = new LoanApplication(c2, houseLoan, 12_000_000);

// 3. Each object keeps its own independent state
app2.ApplyDecisions(officer1Approves: true, officer2Approves: true);

Console.WriteLine("\n--- Application summaries ---");
app1.DisplaySummary();
app2.DisplaySummary();

// 4. Calling a method that changes state, then re-reading it
carLoan.UpdateRate(12.0);
Console.WriteLine($"\nCar loan rate updated to {carLoan.AnnualInterestRate}%");
app1.DisplaySummary();

// 5. Static member shared across the class
Console.WriteLine($"\nTotal applications created: {LoanApplication.TotalApplications}");

// 6. Encapsulation: invalid data is rejected by the property setter
try
{
    c1.Email = "wrong-email";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation blocked: {ex.Message}");
}
