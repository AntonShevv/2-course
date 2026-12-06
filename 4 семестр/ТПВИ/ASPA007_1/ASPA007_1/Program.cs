using ANC25_WEBAPI_DLL;
using ANC25_WEBAPI_DLL.Services;
using ASPA007_1;
using DAL_Celebrity_MSSQL;


internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddCelebritiesConfiguration();
        builder.AddCelebritiesServices();

        builder.Services.AddRazorPages();
        builder.Services.AddRazorPages(options =>
        {
            options.Conventions.AddPageRoute("/Celebrities", "/");
            options.Conventions.AddPageRoute("/NewCelebrity", "/0");
            options.Conventions.AddPageRoute("/Celebrity", "/Celebrities/{id:int:min(1)}");
            options.Conventions.AddPageRoute("/Celebrity", "/{id:int:min(1)}");
        }

        );

        var app = builder.Build();
        app.UseStaticFiles();
        app.UseASPErrorHandler();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
        }

        app.UseRouting();
        app.UseAuthorization();
        app.MapRazorPages();

        app.MapCelebrities();
        app.MapLifeevents();
        app.MapPhotoCelebrities();

        app.Run();
    }
}