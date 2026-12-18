var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

var useHttps = bool.Parse(config["Https:Enabled"]);

builder.WebHost.ConfigureKestrel(x =>
{
    var certPath = config["Https:CertPath"];
    var certPass = config["Https:CertPassword"];

    var port = int.Parse(config["Port"]);
    //x.ListenAnyIP(port);

    if (useHttps)
    {
        if (!string.IsNullOrWhiteSpace(certPath) && !string.IsNullOrWhiteSpace(certPass))
        {
            x.ListenAnyIP(port, x => x.UseHttps(certPath, certPass));
        }
        else
        {
            x.ListenAnyIP(port, x => x.UseHttps());
        }
    }
    else
    {
        x.ListenAnyIP(port);
    }
});

builder.Services.AddCors(x => x.AddDefaultPolicy(y => y.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddSystemd();
builder.Services.AddWindowsService();

var app = builder.Build();

app.UseCors();

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.StartsWith("_framework"))
        {
            ctx.Context.Response.Headers.CacheControl = "public,max-age=31536000";
        }
    }
});

app.UseRouting();

app.MapFallbackToFile("index.html");

await app.RunAsync();

