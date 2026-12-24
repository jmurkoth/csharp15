using System.Text.Json;

string[] prompts = ["hello", "weather", "employee", "send email", "large document"];

foreach (var prompt in prompts)
{
	AgentResponse response = SimulateAgentResponse(prompt);
	Console.WriteLine($"User: {prompt}");
	Console.WriteLine(HandleResponse(response));
	Console.WriteLine();
}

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
// Handling agent responses using pattern matching on the union type
static string HandleResponse(AgentResponse response) => response switch
{
	TextResponse text => $"Agent: {text.Text}",
	ToolCallRequest { ToolName: "GetWeather" } tool =>
		$"Fetching weather for {tool.Arguments.GetProperty("city")}",
	ToolCallRequest tool => $"Requested tool: {tool.ToolName}",
	StructuredOutput output => $"Structured data: {output.Data}",
	HumanApprovalRequired { Request.ToolName: "SendEmail" } =>
		"Approval required before sending email.",
	HumanApprovalRequired approval => $"Approval required: {approval.Reason}",
	TokenLimitExceeded(var requested, var limit) =>
		$"Exceeded token limit by {requested - limit} tokens.",
	null => "Empty agent response"
};

// The new union type for agent responses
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



