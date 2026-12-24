public closed class BankAccount(string accountNumber, string accountHolder, decimal balance)
{
    public string AccountNumber { get; } = accountNumber;
    public string AccountHolder { get; } = accountHolder;
    public decimal Balance { get; } = balance;
}