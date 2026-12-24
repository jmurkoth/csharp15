
#:include ./BankAccount.cs
#:include ./SavingsAccount.cs
#:include ./CheckingAccount.cs
#:include ./FixedDepositAccount.cs

BankAccount[] accounts =
[
	new SavingsAccount("S001", "Maya Patel", 10_000m, 0.05m),
	new CheckingAccount("C002", "Daniel Brooks", 5_000m, 500m),
	new FixedDepositAccount("F003", "Sofia Rivera", 25_000m, 0.07m, new DateOnly(2028, 1, 1))
];

foreach (var account in accounts)
{
	var details = account switch
	{
		SavingsAccount savings => $"Savings, interest: {savings.InterestRate:P1}",
		CheckingAccount checking => $"Checking, overdraft limit: {checking.OverdraftLimit:N2}",
		FixedDepositAccount deposit => $"Fixed deposit, interest: {deposit.InterestRate:P1}, matures: {deposit.MaturityDate:yyyy-MM-dd}"
	};

	Console.WriteLine($"{account.AccountNumber} | {account.AccountHolder} | {account.Balance:N2} | {details}");
}
