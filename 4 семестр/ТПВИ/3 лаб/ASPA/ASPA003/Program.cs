using DAL003;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");


app.UseStaticFiles();

string picturePath = Path.Combine(builder.Environment.ContentRootPath, "Photo");
string browserPath = Path.Combine(builder.Environment.ContentRootPath, "download");

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(picturePath),
    RequestPath = "/Photo",
});

app.UseDirectoryBrowser(new DirectoryBrowserOptions
{
    FileProvider = new PhysicalFileProvider(browserPath),
    RequestPath = "/Celebrities/download"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(browserPath),
    RequestPath = "/Celebrities/download",
    OnPrepareResponse = ctx =>
    {
        string fileName = Path.GetFileName(ctx.File.Name);

        ctx.Context.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{fileName}\"";
        ctx.Context.Response.Headers["Content-Type"] = "application/octet-stream";
    }
});

Repository.JSONFileName = "Celebrities.json";
using (IRepository repository = Repository.Create("Celebrities"))
{
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());
    app.MapGet("/Celebrities/{id:int}", (int id) => repository.getCelebrityById(id));
    app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.getCelebritiesBySurname(surname));


    app.MapGet("/Celebrities/PhotoPathById/{id:int}", (int id) =>
    {
        string? photoPath = repository.getPhotoPathById(id);

        if (photoPath == null)
        {
            return Results.NotFound();  
        }

        string imageUrl = $"/Photo/{Path.GetFileName(photoPath)}";

        return Results.Ok(imageUrl);
    });
}

app.Run();
