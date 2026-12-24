// Adding referecne to an SDK in this single file project
#:sdk Microsoft.NET.Sdk.Web
#:package Spectre.Console@0.57.2
// Disabling Ahead-of-Time compilation for this single file project
#:property PublishAot=false
// Including the Splash class for displaying the splash screen
#:include ./Splash.cs

Splash splash = new Splash();
splash.Show();

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/greeting", (string? name) =>
	Results.Ok(new GreetingResponse($"hello {name ?? "guest"}")));

app.Run();

public sealed record GreetingResponse(string Greeting);
