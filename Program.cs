using Microsoft.OpenApi;

namespace PersonDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Swagger services
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "PersonDemo API",
                    Version = "v1",
                    Description = "Simple demo API exposing person endpoints."
                });
            });

            var app = builder.Build();

            // Enable Swagger middleware
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "PersonDemo v1");
                c.RoutePrefix = string.Empty; // serve Swagger UI at application root
            });

            var people = new List<Person>
            {
                new("Tom", "Hanks"),
                new("Denzel", "Washington"),
                new("Denise", "Washington"),
                new("Leondardo", "DiCaprio"),
                new("Al", "Pacino"),
                new("Morgan", "Freeman"),
            };

            app.MapGet("/person/{name}", (string name) =>
            {
                return people.Where(p => p.FirstName.StartsWith(name));
            });

            app.Run();
        }
    }
}
