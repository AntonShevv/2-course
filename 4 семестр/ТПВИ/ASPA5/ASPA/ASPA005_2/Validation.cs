using DAL004;

namespace ASPA005_2
{
    internal static class Validation
    {

        internal class SurnameFilter : IEndpointFilter
        {
            public static IRepository? repository;
            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                var celebrity = context.GetArgument<Celebrity>(0);
                if (celebrity == null) return Results.Problem(
                        title: "Null celebrity",
                        detail: "null",
                        statusCode: 500);
                if (celebrity.Surname == null || celebrity.Surname.Length < 2) return Results.Conflict("Value:POST /Celerities/error, Surname is wrong");

                var existingCelebrity = repository.getAllCelebrities()
                .FirstOrDefault(celeb => celeb.Surname == celebrity.Surname);

                if (existingCelebrity != null) return Results.Conflict("Value:POST /Celerities/error, Surname is doubled");
                return await next(context);
            }
        }

        internal class PhotoExistFilter : IEndpointFilter
        {
            public static IRepository? repository;

            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                var celebrity = context.GetArgument<Celebrity>(0);
                if (celebrity == null)
                    return Results.Problem(
                        title: "Null celebrity",
                        detail: "null",
                        statusCode: 500);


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
            }
        }


        public class UpdateCelebrityFilter : IEndpointFilter
        {
            public static IRepository? repository;

            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                var id = context.GetArgument<int>(0);
                var celebrity = context.GetArgument<Celebrity>(1);

                if (celebrity == null)
                {
                    return Results.Problem(
                        title: "Null celebrity",
                        detail: "null",
                        statusCode: 500);
                }

                if (celebrity.Firstname == null || celebrity.Firstname.Length < 2)
                {
                    return Results.Conflict("Value:PUT /Celerities/error, Firstname is wrong");
                }

                if (celebrity.Surname == null || celebrity.Surname.Length < 2)
                {
                    return Results.Conflict("Value:PUT /Celerities/error, Surname is wrong");
                }

                var existingCelebrity = repository?.getCelebrityById(id);
                if (existingCelebrity == null)
                {
                    return Results.NotFound($"Celebrity with Id = {id} not found");
                }
                return await next(context);
            }
        }
        public class DeleteCelebrityFilter : IEndpointFilter
        {
            public static IRepository? repository;

            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                var id = context.GetArgument<int>(0);

                var celebrity = repository?.getCelebrityById(id);
                if (celebrity == null)
                {
                    return Results.NotFound($"Celebrity with Id = {id} not found");
                }

                return await next(context);
            }
        }
    }

}
