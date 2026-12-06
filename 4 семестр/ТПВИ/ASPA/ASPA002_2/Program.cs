internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        app.UseWelcomePage("/aspnetcore"); // Исправленный путь - отключаем

        app.UseDefaultFiles();

        app.UseStaticFiles(); // Обрабатываем статические файлы из wwwroot

        app.MapGet("/2", () => "Привет, мир!");  // MapGet для корневого пути - отключаем

        app.Run();
    }
}

