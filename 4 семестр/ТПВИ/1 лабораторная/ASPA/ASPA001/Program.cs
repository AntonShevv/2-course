using Microsoft.AspNetCore.HttpLogging;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddHttpLogging(options =>
        {
            options.LoggingFields = HttpLoggingFields.All;
        });

        var app = builder.Build();
        app.UseHttpLogging();
        app.MapGet("/", () => "Мое первое ASPA");
        app.MapGet("/second", () => "Мое второе ASPA");
        app.Run();
    }
}
