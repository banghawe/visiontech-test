using Microsoft.EntityFrameworkCore;
using SimpleRestApi.Data;
using SimpleRestApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add environment variables to configuration
builder.Configuration.AddEnvironmentVariables();

// Add services to the container

// Database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set it in appsettings.{Environment}.json or via environment variable 'ConnectionStrings__DefaultConnection'.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Application services
builder.Services.AddScoped<IProductService, ProductService>();

// Controllers with Newtonsoft.Json for form-friendly validation (shows all errors)
builder.Services.AddControllers()
    .AddNewtonsoftJson()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = new Dictionary<string, string[]>();

            foreach (var kvp in context.ModelState)
            {
                if (kvp.Value?.Errors.Count > 0)
                {
                    var fieldName = kvp.Key;
                    var errorMessages = kvp.Value.Errors
                        .Select(e => FormatErrorMessage(fieldName, e.ErrorMessage))
                        .Where(msg => !string.IsNullOrEmpty(msg))
                        .ToArray();

                    if (errorMessages.Length > 0)
                    {
                        // Clean up field name (remove $. prefix from JSON path)
                        var cleanFieldName = fieldName.TrimStart('$', '.');
                        if (!string.IsNullOrEmpty(cleanFieldName))
                        {
                            errors[cleanFieldName] = errorMessages;
                        }
                    }
                }
            }

            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new
            {
                type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                title = "One or more validation errors occurred.",
                status = StatusCodes.Status400BadRequest,
                errors
            });
        };
    });

// Helper function to format error messages
static string FormatErrorMessage(string fieldName, string errorMessage)
{
    // Skip empty field names or root object errors
    if (string.IsNullOrEmpty(fieldName)
        || fieldName.Equals("request", StringComparison.OrdinalIgnoreCase)
        || fieldName.Equals("$", StringComparison.OrdinalIgnoreCase))
    {
        return string.Empty;
    }

    return errorMessage;
}

// Swagger/OpenAPI with XML documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Products API",
        Version = "v1",
        Description = "A simple REST API for managing products"
    });

    // Include XML comments in Swagger
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Problem details for consistent error responses
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline

// Global exception handling
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Products API v1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Apply pending migrations
    await context.Database.MigrateAsync();

    // Seed initial data
    await DbSeeder.SeedAsync(context);
}

app.Run();
