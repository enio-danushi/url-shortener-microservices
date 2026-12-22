using Redirect.Api;

var builder = WebApplication.CreateBuilder(args);

var linksBaseAddress = builder.Configuration["Links:BaseAddress"]
    ?? throw new InvalidOperationException("Links:BaseAddress is not configured.");

builder.Services.AddHttpClient<LinksClient>(client => client.BaseAddress = new Uri(linksBaseAddress));
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Redirect service is running");
app.MapHealthChecks("/health");

app.MapGet("/{code}", async (string code, LinksClient links, CancellationToken ct) =>
{
    var link = await links.FindAsync(code, ct);
    if (link is null)
    {
        return Results.NotFound();
    }

    if (link.DisabledAt is not null)
    {
        return Results.StatusCode(StatusCodes.Status410Gone); // the link existed and was switched off
    }

    return Results.Redirect(link.Url); // 302 Found, Location: the long URL
});

app.Run();