using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;

namespace ANC25_WEBAPI_DLL
{
    public static class CelebritiesAPExtensions
    {
        public static void AddCelebritiesConfiguration(this WebApplicationBuilder builder)
        {
            builder.Configuration.AddJsonFile("Celebrities.config.json", optional: false, reloadOnChange: true);
            builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));
        }

        public static void AddCelebritiesServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) =>
            {
                var config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
                return new Repository(config.ConnectionString);
            });
        }

        public static void UseANCErrorHandler(this IApplicationBuilder app, string errorCode)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async ctx =>
                {
                    var ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
                    var env = ctx.RequestServices.GetRequiredService<IWebHostEnvironment>();

                    var result = ex switch
                    {
                        UpdateCelebrityException or DeleteCelebrityException or FoundByIdException
                            => Results.NotFound(ex.Message),
                        AddCelebrityException
                            => Results.Problem(title: $"{errorCode}/addcelebrity", detail: ex.Message, statusCode: 500),
                        SaveException
                            => Results.Problem(title: $"{errorCode}/savechanges", detail: ex.Message, statusCode: 500),
                        BadHttpRequestException
                            => Results.BadRequest(ex.Message),
                        _ => Results.Problem(detail: ex?.Message, instance: env.EnvironmentName, title: "Unhandled error", statusCode: 500)
                    };

                    ctx.Response.ContentType = "application/json";
                    //ctx.Response.StatusCode = (int)(result.StatusCode ?? 500);
                    await result.ExecuteAsync(ctx);
                });
            });
        }


        public static void MapCelebrities(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Celebrities");

            group.MapGet("/", (IRepository repo) =>
            {
                return Results.Ok(repo.GetAllCelebrities());
            });

            group.MapGet("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                var celebrity = repo.GetCelebrityById(id);
                return celebrity is not null
                    ? Results.Ok(celebrity)
                    : throw new FoundByIdException($"Celebrity with id {id} not found.");
            });

            group.MapPost("/", (IRepository repo, Celebrity celebrity) =>
            {
                repo.AddCelebrity(celebrity);
                return Results.Ok();
            });

            group.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Celebrity celebrity) =>
            {
                repo.UpdCelebrity(id, celebrity);
                return Results.Ok();
            });

            group.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                if (!repo.DelCelebrity(id)) throw new DeleteCelebrityException($"Delete error for id: {id}");
                return Results.Ok();
            });

            group.MapGet("/Lifeevents/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                var le = repo.GetCelebrityByLifeeventId(id);
                return le is not null
                    ? Results.Ok(le)
                    : throw new FoundByIdException("Lifeevent not found.");
            });
        }

        public static void MapLifeevents(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/Lifeevents");

            group.MapGet("/", (IRepository repo) =>
            {
                return Results.Ok(repo.GetAllLifeevents());
            });

            group.MapGet("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                var lifeevent = repo.GetLifeeventById(id);
                return lifeevent is not null
                    ? Results.Ok(lifeevent)
                    : throw new FoundByIdException($"Lifeevent with id {id} not found.");
            });

            group.MapGet("/Celebrities/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                return Results.Ok(repo.GetLifeeventsByCelebrityId(id));
            });

            group.MapPost("/", (IRepository repo, Lifeevent lifeevent) =>
            {
                repo.AddLifeevent(lifeevent);
                return Results.Ok();
            });

            group.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Lifeevent lifeevent) =>
            {
                repo.UpdLifeevent(id, lifeevent);
                return Results.Ok();
            });

            group.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) =>
            {
                if (!repo.DelLifeevent(id)) throw new DeleteCelebrityException($"Delete error for Lifeevent id: {id}");
                return Results.Ok();
            });
        }

        public static void MapPhotoCelebrities(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/Celebrities/photo/{fname}", async (IOptions<CelebritiesConfig> config, string fname) =>
            {
                var folder = config.Value.PhotosFolder;
                if (string.IsNullOrWhiteSpace(folder)) throw new Exception("Photo folder not configured.");

                var file = Path.Combine(folder, fname);
                if (!File.Exists(file)) throw new FileNotFoundException($"Photo file '{fname}' not found.");

                var content = await File.ReadAllBytesAsync(file);
                return Results.File(content, "image/jpeg", fname);
            });
        }
    }
    public class FoundByIdException : Exception
    {
        public FoundByIdException(string message)
            : base($"FoundByIdException: {message}") { }
    }

    public class SaveException : Exception
    {
        public SaveException(string message)
            : base($"SaveException: {message}") { }
    }

    public class AddCelebrityException : Exception
    {
        public AddCelebrityException(string message)
            : base($"AddCelebrityException: {message}") { }
    }

    public class DeleteCelebrityException : Exception
    {
        public DeleteCelebrityException(string message)
            : base($"DeleteCelebrityException: {message}") { }
    }

    public class UpdateCelebrityException : Exception
    {
        public UpdateCelebrityException(string message)
            : base($"UpdateCelebrityException: {message}") { }
    }
}
