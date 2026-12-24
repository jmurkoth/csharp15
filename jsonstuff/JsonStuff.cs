

// Disabling Ahead-of-Time compilation for this single file project
#:property PublishAot=false
#:package Spectre.Console@0.57.2
// Including the Splash class for displaying the splash screen
#:include ./Splash.cs
#:include ./BankAccount.cs
#:include ./SavingsAccount.cs
#:include ./CheckingAccount.cs
#:include ./FixedDepositAccount.cs
using System.Text.Json;


Splash splash = new Splash();
splash.Show();

string path = "persons.jsonl"; // Replace with the actual path to your JSON file
var options=JsonSerializerOptions.Web;
using var input = File.OpenRead(path);
List<Person> persons = new();
await foreach (var person in JsonSerializer.DeserializeAsyncEnumerable<Person>(input, topLevelValues: true, options: options))
{
    if (person is null) continue;

    Console.WriteLine($"{person.FirstName} {person.LastName} born on {person.DateofBirth:yyyy-MM-dd}");
    persons.Add(person);
}

// Add an extra person to the list
persons.Add(new Person("John", "Doe", new DateOnly(1990, 1, 1)));
// write this out as a JSONL file
using var output = File.Create("output.jsonl");
JsonSerializer.Serialize(output, persons, options);

string[] prompts = ["hello", "weather", "employee", "send email", "large document"];
List<AgentResponse> responses = new();
foreach (var prompt in prompts)
{
	AgentResponse response = SimulateAgentResponse(prompt);
	responses.Add(response);
}
string serialized = JsonSerializer.Serialize(responses, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(serialized);
// using a union type for agent responses
static AgentResponse SimulateAgentResponse(string prompt) => prompt.ToLowerInvariant() switch
{
	"hello" => new TextResponse("Hello! How can I help?"),
	"weather" => new ToolCallRequest(
		"call-001", "GetWeather", JsonElement.Parse("""{"city":"Seattle"}""")),
	"employee" => new StructuredOutput(
		JsonElement.Parse("""{"name":"Justin","id":101}""")),
	"send email" => new HumanApprovalRequired(
		new ToolCallRequest("call-002", "SendEmail", JsonElement.Parse("""{"to":"demo@example.com"}""")),
		"Sending email requires approval"),
	"large document" => new TokenLimitExceeded(15000, 8192),
	_ => new TextResponse("I don't understand the request.")
};

// Demonstrating closed type serialization with different bank account types
BankAccount[] accounts =
[
	new SavingsAccount("S001", "Maya Patel", 10_000m, 0.05m),
	new CheckingAccount("C002", "Daniel Brooks", 5_000m, 500m),
	new FixedDepositAccount("F003", "Sofia Rivera", 25_000m, 0.07m, new DateOnly(2028, 1, 1))
];
// We loose the details of the specific bank account types when serializing as the base type array
Console.WriteLine("***Serialized bank accounts without detailed type information:****");
JsonSerializerOptions bankAccountOptions = new() { WriteIndented = true };
string bankAccountsSerialized = JsonSerializer.Serialize(accounts, bankAccountOptions);
Console.WriteLine(bankAccountsSerialized);
//Demonstrate without loosing the specific bank account type details however it adds the $type which 
// works for .net but a consumer of the JSON outside of .net may not understand the $type property.
Console.WriteLine("***Serialized bank accounts with detailed type information but may not be understood outside .NET:****");
JsonSerializerOptions detailedBankAccountOptions = new() { WriteIndented = true, InferClosedTypePolymorphism  = true };
string detailedBankAccountsSerialized = JsonSerializer.Serialize(accounts, detailedBankAccountOptions);
Console.WriteLine(detailedBankAccountsSerialized);
// How do we make it work for  other consumers of the JSON outside of .NET? 
// One approach is to include a custom type discriminator property instead of relying on $type.
// Uncomment the JsonPolymorphic and JsonDerivedType attributes in BankAccount.cs to enable custom type discriminator for outside .NET consumers.
Console.WriteLine("***Serialized bank accounts with detailed type information for outside .NET consumers:****");
JsonSerializerOptions outsideDotNetOptions = new() { WriteIndented = true };
string outsideDotNetBankAccountsSerialized = JsonSerializer.Serialize(accounts, outsideDotNetOptions);
Console.WriteLine(outsideDotNetBankAccountsSerialized);


record  Person(string FirstName, string LastName, DateOnly DateofBirth);


// Using this to demonstrate serialization annd deserialization of Union types
public union AgentResponse(
	TextResponse,
	ToolCallRequest,
	StructuredOutput,
	HumanApprovalRequired,
	TokenLimitExceeded
);

// Different types of agent responses
public sealed record TextResponse(string Text);

public sealed record ToolCallRequest(string CallId, string ToolName, JsonElement Arguments);

public sealed record StructuredOutput(JsonElement Data);

public sealed record HumanApprovalRequired(ToolCallRequest Request, string Reason);

public sealed record TokenLimitExceeded(int TokensRequested, int TokenLimit);
