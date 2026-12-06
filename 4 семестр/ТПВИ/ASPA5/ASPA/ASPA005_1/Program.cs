using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
Repository.JSONFileName = "Celebrities.json";
using (IRepository repository = Repository.Create("Celebrities"))
{
    app.UseExceptionHandler("/Celebrities/Error");
    app.MapGet("/", () => "Hello World!");
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());

    app.MapGet("/Celebrities/{id:int}", (int id) =>  // ASPA03
    {
        Celebrity? celebrity = repository.getCelebrityById(id);
        if (celebrity == null) throw new FoundByIdException2($"Celebrity Id = {id}");
        return celebrity;
    });

    app.MapDelete("/Celebrities/{id:int}", (int id) =>
    {
        if (repository.delCelebrityById(id)) { repository.SaveChanges(); return Results.Ok($"Celebrity with Id = {id} deleted"); }
        else return Results.NotFound($"Delete by Id:DELETE /Celebrities/error, Id = {id}");
    });

    app.MapPost("/Celebrities", (Celebrity celebrity) =>
    {
        int? id = repository.addCelebrity(celebrity);
        if (id == null) throw new AddCelebrityException("/Celebrities error, id == null");
        if (repository.SaveChanges() == 0) throw new FileNotFoundException();
        if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
        return new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
    }).AddEndpointFilter(async (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        if (celebrity == null) return Results.Problem(title: "Null celebrity", detail: "null", statusCode: 500);
        if (celebrity.Surname == null || celebrity.Surname.Length < 2) return Results.Conflict("Value:POST /Celerities/error, Surname is wrong");
        return await next(context);
    }).AddEndpointFilter(async (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        if (celebrity == null) return Results.Problem(title: "Null celebrity", detail: "null", statusCode: 500);

        var existingCelebrity = repository.getAllCelebrities()
        .FirstOrDefault(celeb => celeb.Surname == celebrity.Surname);
        if (existingCelebrity != null) return Results.Conflict("Value:POST /Celerities/error, Surname is doubled");

        return await next(context);
    }).AddEndpointFilter(async (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        if (celebrity == null)
            return Results.Problem(title: "Null celebrity", detail: "null", statusCode: 500);


        var fileName = Path.GetFileName(celebrity.PhotoPath);
        var basePath = Path.Combine(AppContext.BaseDirectory, "Celebrities");
        var filePath = Path.Combine(basePath, fileName);

        if (!File.Exists(filePath))
        {
            var result = await next(context);

            context.HttpContext.Response.Headers.Append("X-Celebrity", $"NotFound = {fileName}");

            return result;
        }


        return await next(context);
    });

    app.MapPut("/Celebrities/{id:int}", (int id, Celebrity celebrity) =>
    {
        int? idTest = repository.updCelebrityById(id, celebrity);
        if (idTest != null)
        {
            repository.SaveChanges();
            return new Celebrity(Id: id, Firstname: celebrity.Firstname, Surname: celebrity.Surname, PhotoPath: celebrity.PhotoPath);
        }
        else
        {
            throw new FoundByIdException2("/Celebrities error");
        }
    });


    app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));

    app.Map("/Celebrities/Error", (HttpContext ctx) =>
    {
        Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
        IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA000", statusCode: 500);
        if (ex != null)
        {
            if (ex is FoundByIdException2) rc = Results.NotFound(ex.Message);  // не найден 404
            if (ex is FileNotFoundException) rc = Results.Problem(
                           title: "ASPA004",
                           detail: $"Could not find file " +
                           $"'C:\\Users\\Антон Шевчик\\Documents\\2 курс\\4 семестр\\ТПВИ\\ASPA4\\ASPA004_1\\bin\\Release\\net8.0\\Celebrities\\celebrities.json" +
                           $" {ex.Message}",
                           instance: app.Environment.EnvironmentName,
                           statusCode: 500);
            if (ex is FoundByIdException) rc = Results.NotFound(ex.Message);  // не найден 404
            if (ex is BadHttpRequestException) rc = Results.BadRequest(ex.Message);  // ошибка в формате запроса 400
            if (ex is SaveException) rc = Results.Problem(title: "ASPA004/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is AddCelebrityException) rc = Results.Problem(title: "ASPA004/addCelebrity", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
        }
        return rc;
    });

    app.Run();
}
public class FoundByIdException2 : Exception { public FoundByIdException2(string message) : base($"Found by Id: /Celebrities, {message}") { } }
public class FoundByIdException : Exception { public FoundByIdException(string message) : base($"Found by Id: {message}") { } }
public class SaveException : Exception { public SaveException(string message) : base($"SaveChanges error:{message}") { } }
public class AddCelebrityException : Exception { public AddCelebrityException(string message) : base($"AddCelebrityException error:{message}") { } }


