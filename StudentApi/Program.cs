using StudentApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Optional: bind Kestrel from config
builder.WebHost.ConfigureKestrel(options =>
{
    options.Configure(builder.Configuration.GetSection("Kestrel"));
});

// ✅ Parse command-line args for username/password
var usernameArg = args.FirstOrDefault(a => a.StartsWith("--username="))?.Split('=')[1];
var passwordArg = args.FirstOrDefault(a => a.StartsWith("--password="))?.Split('=')[1];

// Store in configuration (fallback to env/config if not provided)
builder.Configuration["ApiCredentials:Username"] = usernameArg ?? builder.Configuration["username"] ?? "defaultUser";
builder.Configuration["ApiCredentials:Password"] = passwordArg ?? builder.Configuration["password"] ?? "defaultPass";

// Validate required credentials
var username = builder.Configuration["ApiCredentials:Username"];
var password = builder.Configuration["ApiCredentials:Password"];
if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
{
    throw new Exception("Username and password must be provided via command-line args.");
}

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // ✅ Required for Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student API",
        Version = "v1",
        Description = "API for managing students with Basic Auth"
    });


});

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        x => x.MigrationsAssembly("StudentApi")
              .MigrationsHistoryTable("__EFMigrationsHistory", "public")));

var app = builder.Build();

// Apply EF Core migrations at runtime
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
        Console.WriteLine("✅ Database migrated successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Migration failed: {ex.Message}");
        throw;
    }
}

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1");
    c.RoutePrefix = string.Empty; // Swagger UI at root (http://localhost:5000)
});

// 🔐 Basic Auth Middleware
app.Use(async (context, next) =>
{
    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
    if (authHeader != null && authHeader.StartsWith("Basic "))
    {
        var encoded = authHeader.Substring("Basic ".Length).Trim();
        var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
        var parts = decoded.Split(':');

        var user = builder.Configuration["ApiCredentials:Username"];
        var pass = builder.Configuration["ApiCredentials:Password"];

        if (parts[0] == user && parts[1] == pass)
        {
            await next();
            return;
        }
    }

    context.Response.StatusCode = 401;
    context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"StudentApi\"";
    await context.Response.WriteAsync("Unauthorized");
});

// Enable routing and authorization
app.UseAuthorization();
app.MapControllers();

app.Run();



