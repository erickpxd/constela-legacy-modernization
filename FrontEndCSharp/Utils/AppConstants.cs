using Microsoft.Extensions.Configuration;
namespace Front_End_C_.Utils;

public static class AppConstants
{
    public static readonly IConfiguration Configuration;

    public static readonly string BaseHttpUrl;

    public static readonly string BaseHttpsUrl;

    static AppConstants()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        BaseHttpUrl = Environment.GetEnvironmentVariable("BACKEND_HTTP_URL")
            ?? Configuration["APICsharp:BaseHttpUrl"];

        BaseHttpsUrl = Environment.GetEnvironmentVariable("BACKEND_HTTPS_URL")
            ?? Configuration["APICsharp:BaseHttpsUrl"];
    }
}