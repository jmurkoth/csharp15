public sealed class SavingsAccount(
    string accountNumber, string accountHolder, decimal balance, decimal interestRate)
    : BankAccount(accountNumber, accountHolder, balance)
{
    public decimal InterestRate { get; } = interestRate;
}