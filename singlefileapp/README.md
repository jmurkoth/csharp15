# Single-file greeting API

An ASP.NET Core Minimal API that returns a JSON greeting. The entire application lives in [webapi.cs](singlefileapp/webapi.cs), with no separate project file.

## Run locally

With the .NET 11 SDK installed, run this command from the repository root:

```powershell
dotnet run --file .\singlefileapp\webapi.cs -- --urls http://localhost:5000
```

Keep the terminal open while testing. Press `Ctrl+C` to stop the API.

## Try the API

Open either URL in a browser. The `name` query parameter is optional.

| Request | Expected JSON response |
| --- | --- |
| [GET /greeting?name=Justin](http://localhost:5000/greeting?name=Justin) | `{"greeting":"hello Justin"}` |
| [GET /greeting](http://localhost:5000/greeting) | `{"greeting":"hello guest"}` |

In VS Code, install [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client), open [webapi.http](singlefileapp/webapi.http), and click **Send Request** above either request.

If port `5000` is already in use, replace it with `5187` in the run command and in the URLs you test.

## How it works

- `#:sdk Microsoft.NET.Sdk.Web` selects the Web SDK for the single C# file.
- `#:property PublishAot=false` disables Native AOT publishing so System.Text.Json can use reflection to serialize `GreetingResponse` without a custom JSON context.