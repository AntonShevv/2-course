using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var defaultFilesOptions = new DefaultFilesOptions();
defaultFilesOptions.DefaultFileNames = new List<string> { "Neumann.html" };
app.UseDefaultFiles(defaultFilesOptions);

app.UseStaticFiles("/static"); 

string picturePath = Path.Combine(Directory.GetCurrentDirectory(), "Picture");

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(picturePath),
    RequestPath = "/Picture"
});


app.Run();
