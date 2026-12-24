# System.Text.Json in .NET 11: JSON Lines, unions, and closed types

[JsonStuff.cs](JsonStuff.cs) reads people from JSON Lines (JSONL), serializes a C# 15 union of agent responses, and compares ways to serialize a closed hierarchy of bank accounts.

## Run the sample

With the .NET 11 SDK installed, run these commands from the repository root:

```powershell
cd .\jsonstuff
dotnet run --file .\JsonStuff.cs
```

Run from this directory because the program uses relative paths. It prints the five people in [persons.jsonl](persons.jsonl), adds John Doe to the list, and overwrites `output.jsonl` with all six people **as one JSON array**. The input stays unchanged. The agent responses and bank accounts appear only in the console, formatted with `WriteIndented = true`.

## Read JSON Lines

The first two lines of the input are independent JSON objects:

```jsonl
{"firstname":"Maya","lastname":"Patel","dateofbirth":"1992-04-18"}
{"firstname":"Daniel","lastname":"Brooks","dateofbirth":"1985-11-03"}
```

`DeserializeAsyncEnumerable<Person>` normally expects one JSON array. With `topLevelValues: true`, it reads successive whitespace-separated values, including JSON Lines. `JsonSerializerOptions.Web` matches lowercase keys such as `firstname` to `FirstName` without regard to case. The date strings become `DateOnly` values.

The `await foreach` loop reads one person at a time, but this sample keeps every person in a list before writing. For large files, passing an asynchronous sequence directly to the writer avoids keeping the full list in memory.

## Write JSON Lines in .NET 11

The current call, `JsonSerializer.Serialize(output, persons, options)`, serializes the list as one array. The `.jsonl` extension does not change the format.

To write six separate lines instead, keep `File.Create` and replace only the `JsonSerializer.Serialize` call with:

```csharp
await JsonSerializer.SerializeAsyncEnumerable(
    output,
    persons.ToAsyncEnumerable(),
    topLevelValues: true,
    options: options);
```

`ToAsyncEnumerable()` adapts the existing list to the asynchronous sequence the writer accepts. With `topLevelValues: true`, the writer adds a line feed after each value. Omit that flag to write a single JSON array instead.

The last line of the JSONL output would be:

```json
{"firstName":"John","lastName":"Doe","dateofBirth":"1990-01-01"}
```

See [Microsoft Learn: Stream serialization](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/supported-types#stream-serialization) for the writer API.

## Serialize an `AgentResponse` union

`SimulateAgentResponse` returns one of five cases: `TextResponse`, `ToolCallRequest`, `StructuredOutput`, `HumanApprovalRequired`, or `TokenLimitExceeded`. Each item in the serialized list contains the active case's properties, without a wrapper or `$type` field. For example, the `weather` prompt produces this item:

```json
{
    "CallId": "call-001",
    "ToolName": "GetWeather",
    "Arguments": {
        "city": "Seattle"
    }
}
```

## Compare closed bank account types

The sample serializes the same `BankAccount[]` three times. With the attributes in [BankAccount.cs](BankAccount.cs) commented out, expect these results:

| Console block | What appears in the JSON |
| --- | --- |
| 1. Default | Only `AccountNumber`, `AccountHolder`, and `Balance` from the base class. |
| 2. `InferClosedTypePolymorphism = true` | Derived properties and a discriminator such as `"$type": "CheckingAccount"`. |
| 3. Outside .NET | The same output as block 1 until you enable the attributes below. |

`$type` is a valid JSON key. A non-.NET consumer can read it, but needs to know what each value means. Inferred values come from C# class names, so renaming a class can change the JSON contract.

### Try stable discriminators

Uncomment these four attributes above `BankAccount` in [BankAccount.cs](BankAccount.cs) and run the sample again:

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "accountType")]
[JsonDerivedType(typeof(SavingsAccount), "savings")]
[JsonDerivedType(typeof(CheckingAccount), "checking")]
[JsonDerivedType(typeof(FixedDepositAccount), "fixedDeposit")]
```

**All three blocks change.** The attributes apply to the base type, and explicit registrations replace inference. Each checking account now includes `"accountType": "checking"` alongside its derived properties. Consumers can rely on `checking` even if you rename the C# class, provided you keep the string unchanged. Comment the attributes out again to restore the original comparison.

See Microsoft Learn for [union types](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/union-types) and [polymorphic serialization](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/polymorphism).