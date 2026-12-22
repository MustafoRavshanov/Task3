using System.Globalization;
using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://0.0.0.0:{Environment.GetEnvironmentVariable("PORT") ?? "8080"}");
var app = builder.Build();

app.MapGet("/", () => Results.Text("ok", "text/plain"));
app.MapGet("/ravshanovmustafo88_gmail_com", (string? x, string? y) => Results.Text(Lcm(x, y), "text/plain"));

app.Run();

static string Lcm(string? x, string? y)
{
    if (!Natural(x, out var a) || !Natural(y, out var b)) return "NaN";
    return (a / BigInteger.GreatestCommonDivisor(a, b) * b).ToString();
}

static bool Natural(string? s, out BigInteger n)
{
    n = BigInteger.Zero;
    return s is { Length: > 0 }
        && BigInteger.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out n)
        && n > 0;
}
