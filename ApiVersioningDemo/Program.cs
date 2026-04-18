using Asp.Versioning;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------
// 1. Controllers — configure JSON serialisation to prevent cycles
// -----------------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Prevents infinite-cycle errors when navigation properties reference each other
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// -----------------------------------------------------------------
// 2. API Versioning — URL segment style (v1, v2 …)
//    Also supports query string (?api-version=1.0) and
//    header (X-Api-Version: 1.0) out of the box.
// -----------------------------------------------------------------
builder.Services.AddApiVersioning(options =>
{
    // Default version when the client doesn't specify one
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;

    // Report available and deprecated versions in response headers:
    //   api-supported-versions: 1.0, 2.0
    //   api-deprecated-versions: (if any)
    options.ReportApiVersions = true;

    // Read the version from URL segment, query string, or header — in that priority
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),                        // /api/v1/products
        new QueryStringApiVersionReader("api-version"),         // ?api-version=1.0
        new HeaderApiVersionReader("X-Api-Version")            // X-Api-Version: 2.0
    );
})
.AddApiExplorer(options =>
{
    // Format version as "v{major}" in the Swagger UI dropdown
    options.GroupNameFormat = "'v'VVV";
    // Substitute {version:apiVersion} in route templates
    options.SubstituteApiVersionInUrl = true;
});

// -----------------------------------------------------------------
// 3. Swagger — one document per API version
// -----------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Versioning Demo",
        Version = "v1",
        Description = "Version 1.0 — basic product endpoints (Id, Name, Price)."
    });

    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "API Versioning Demo",
        Version = "v2",
        Description = "Version 2.0 — extended product endpoints with Category, Stock, and a category-filter query."
    });
});

var app = builder.Build();

// -----------------------------------------------------------------
// 4. Middleware pipeline
// -----------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // One Swagger endpoint per API version so developers can explore each independently
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API Versioning Demo v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "API Versioning Demo v2");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Make Program accessible to the test project via WebApplicationFactory
public partial class Program { }
