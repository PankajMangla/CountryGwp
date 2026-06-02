using CountryGwp.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Self-host on Kestrel, plain HTTP, port 9091.
builder.WebHost.UseUrls("http://localhost:9091");

// Application + infrastructure services (registration lives with each layer).
builder.Services.RegisterApplicationServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

app.UseProblemDetailsExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Country GWP API v1"));

app.MapControllers();

app.Run();

// So the integration tests can reference the entry point.
public partial class Program { }

// API-host wiring kept out of the top-level statements for readability.
internal static class WebApplicationExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Country GWP API", Version = "v1" });

            var xmlPath = Path.Combine(AppContext.BaseDirectory,
                $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml");
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }

    // Turns unhandled exceptions into RFC 7807 ProblemDetails responses.
    public static void UseProblemDetailsExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var feature = context.Features.Get<IExceptionHandlerFeature>();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Detail = feature?.Error.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }));
    }
}
