using System.Text.Json.Serialization;
// Base class for different types of bank accounts with closed type polymorphism for JSON serialization
// works outside of .NET as it uses a custom type discriminator instead of $type
// [JsonPolymorphic(TypeDiscriminatorPropertyName = "accountType")]
// [JsonDerivedType(typeof(SavingsAccount), "savings")]
// [JsonDerivedType(typeof(CheckingAccount), "checking")]
// [JsonDerivedType(typeof(FixedDepositAccount), "fixedDeposit")]
public closed class BankAccount(string accountNumber, string accountHolder, decimal balance)
{
    public string AccountNumber { get; } = accountNumber;
    public string AccountHolder { get; } = accountHolder;
    public decimal Balance { get; } = balance;
}