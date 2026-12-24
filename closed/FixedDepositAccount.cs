public sealed class FixedDepositAccount(
    string accountNumber, string accountHolder, decimal balance, decimal interestRate, DateOnly maturityDate)
    : BankAccount(accountNumber, accountHolder, balance)
{
    public decimal InterestRate { get; } = interestRate;
    public DateOnly MaturityDate { get; } = maturityDate;
}