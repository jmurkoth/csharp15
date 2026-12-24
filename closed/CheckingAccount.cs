public sealed class CheckingAccount(
    string accountNumber, string accountHolder, decimal balance, decimal overdraftLimit)
    : BankAccount(accountNumber, accountHolder, balance)
{
    public decimal OverdraftLimit { get; } = overdraftLimit;
}