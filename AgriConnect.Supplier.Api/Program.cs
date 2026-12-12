using AgriConnect.Shared;
using AgriConnect.Supplier.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgriConnect.Supplier.Api",
        Version = "v1"
    });
    foreach (var header in new[]
    {
        "X-Internal-Key",
        "X-Actor",
        "X-Role"
    })
    {
        options.AddSecurityDefinition(header, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = header
        });
    }
    var requirement = new OpenApiSecurityRequirement();
    foreach (var header in new[]
    {
        "X-Internal-Key",
        "X-Actor",
        "X-Role"
    })
    requirement.Add(new OpenApiSecurityScheme
    {
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = header
        }
    },
    Array.Empty<string>());
    options.AddSecurityRequirement(requirement);
});

// SQL Server connection (same EF Core pattern as the reference)
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inter-service HTTP client
builder.Services.AddHttpClient();
builder.Services.AddScoped(sp => new ServiceClient(
sp.GetRequiredService<IHttpClientFactory>().CreateClient(),
builder.Configuration.GetSection("Services").Get<Dictionary<string, string>>()!,
builder.Configuration["InternalApiKey"]!));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
throw new InvalidOperationException("Local demonstration only. Configure production authentication and HTTPS first.");

app.UseSwagger();
app.UseSwaggerUI();

// Local service authorization and error handling
app.Use(async (ctx, next) =>
{
    try
    {
        if (ctx.Request.Path == "/health")
        {
            await next(ctx);
            return;
        }
        var k = ctx.Request.Headers["X-Internal-Key"].ToString();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(k), Encoding.UTF8.GetBytes(builder.Configuration["InternalApiKey"]!)))
        {
            ctx.Response.StatusCode = 401;
            return;
        }
        await next(ctx);
    }
    catch (ServiceException ex)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsJsonAsync(new ErrorMessage(ex.Message));
    }
    catch (DbUpdateConcurrencyException)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsJsonAsync(new ErrorMessage("Record changed; refresh and retry."));
    }
    catch (DbUpdateException)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsJsonAsync(new ErrorMessage("Database update rejected; check for duplicate records."));
    }
});

app.MapControllers();

// Apply included Code First migration, then seed the demo accounts.
await DbSeeder.SeedAsync(app.Services);
app.Run();
