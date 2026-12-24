# C# 15 union types: Agent response simulator

How can one method return a text reply, a tool request, or a token limit error without making callers guess which fields are populated? In [uniontypes.cs](uniontypes.cs), each outcome has its own record. The `AgentResponse` union names the complete set of outcomes the caller needs to handle.

## Run the demo

With the .NET 11 SDK installed, run this command from the repository root:

```powershell
dotnet run --file .\uniontypes\uniontypes.cs
```

The program runs five fixed prompts. It simulates the responses locally: it doesn't call a model, fetch weather, or send email.

| Prompt | Union case | Console response |
| --- | --- | --- |
| `hello` | `TextResponse` | `Agent: Hello! How can I help?` |
| `weather` | `ToolCallRequest` | `Fetching weather for Seattle` |
| `employee` | `StructuredOutput` | `Structured data: {"name":"Justin","id":101}` |
| `send email` | `HumanApprovalRequired` | `Approval required before sending email.` |
| `large document` | `TokenLimitExceeded` | `Exceeded token limit by 6808 tokens.` |

## Follow a response

```csharp
public union AgentResponse(
    TextResponse,
    ToolCallRequest,
    StructuredOutput,
    HumanApprovalRequired,
    TokenLimitExceeded
);
```

For `send email`, `SimulateAgentResponse` creates a `ToolCallRequest` and wraps it in `HumanApprovalRequired` with a reason. The outer record matters: the caller receives a request for approval, not a direct request to run the tool.

C# implicitly converts each listed record to `AgentResponse`. No shared base class or explicit cast is needed. `HandleResponse` then switches directly on the union and matches the record it contains:

```csharp
HumanApprovalRequired { Request.ToolName: "SendEmail" } =>
    "Approval required before sending email.",
HumanApprovalRequired approval => $"Approval required: {approval.Reason}",
```

The first arm uses an **extended property pattern** to check the nested tool name. The second captures any other approval request. Order matters: the first matching arm wins.

The other cases demonstrate three more patterns:

- **Declaration:** `TextResponse text` captures the matching record so the handler can read `text.Text`.
- **Property:** `ToolCallRequest { ToolName: "GetWeather" } tool` selects the weather tool before reading `city` from its JSON arguments.
- **Positional:** `TokenLimitExceeded(var requested, var limit)` extracts both counts in record declaration order. The handler subtracts 8,192 from 15,000 to report the 6,808-token excess.

## Try exhaustiveness checking

The prompt switch uses `_` because users can enter arbitrary strings. The response switch deliberately avoids `_` because the set of response types is known. Its `null` arm handles an empty `default(AgentResponse)` without hiding new cases.

1. Add `public sealed record RateLimitExceeded(int RetryAfterSeconds);` beside the other records.
2. Add `RateLimitExceeded` to the `AgentResponse` declaration and rerun the demo. The compiler warns that `HandleResponse` no longer covers every case, even if no prompt produces the new response yet.
3. Add this arm to `HandleResponse` before the `null` arm and rerun to clear the warning:

```csharp
RateLimitExceeded(var seconds) => $"Try again in {seconds} seconds.",
```

See the [C# union types reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union) for more on conversions, pattern matching, and exhaustiveness.