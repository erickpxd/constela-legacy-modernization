using Microsoft.Extensions.Configuration;


namespace C__API.Utils;

public static class AppConstants
{
    public static readonly IConfiguration Configuration;

    public static readonly string JavaApiUrl;

    static AppConstants()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        JavaApiUrl = Environment.GetEnvironmentVariable("API_JAVA_BASE_URL")
            ?? Configuration["JavaApi:BaseUrl"];
    }
}