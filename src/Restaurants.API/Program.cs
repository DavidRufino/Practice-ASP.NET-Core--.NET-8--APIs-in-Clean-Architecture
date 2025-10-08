//using Restaurants.API.Controllers;
using Restaurants.Application.Extensions;
using Restaurants.Infrastructure.Extensions;
using Restaurants.Infrastructure.Seeders;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------------
// Configure Services (Dependency Injection Container)
// --------------------------------------------------------

// Adds support for controllers in the application.
// This enables ASP.NET Core to detect and route incoming HTTP requests to controller actions.
builder.Services.AddControllers();

// --------------------------------------------------------
// Scoped Service Registration
// --------------------------------------------------------

builder.Services.AddApplication();

// --------------------------------------------------------
// Infrastructure Layer Registration
// --------------------------------------------------------
// This custom extension method (defined in Infrastructure project)
// registers all dependencies related to the Infrastructure layer,
// such as the Entity Framework DbContext and database connection.
// It also reads the connection string dynamically from appsettings.json.
builder.Services.AddInfrastructure(builder.Configuration);

// --------------------------------------------------------
// Build the Application
// --------------------------------------------------------
var app = builder.Build();

// --------------------------------------------------------
// Database seeding logic before app starts handling requests
// --------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
    await seeder.Seed(); // Ensures data is in the DB before serving requests
}

// --------------------------------------------------------
// Configure the HTTP Request Pipeline (Middlewares)
// --------------------------------------------------------

// Middleware for redirecting all HTTP requests to HTTPS.
// Ensures secure communication by default.
app.UseHttpsRedirection();

// Middleware that checks and enforces user authorization
// before allowing access to protected endpoints.
// (Requires controllers/actions decorated with [Authorize] attributes)
app.UseAuthorization();

// --------------------------------------------------------
// Endpoint Mapping
// --------------------------------------------------------
// Maps incoming HTTP requests to the appropriate controller actions
// based on routing configuration (attributes like [Route] and [HttpGet])
app.MapControllers();

// --------------------------------------------------------
// Run the Application
// --------------------------------------------------------
// Starts the Web API, enabling it to listen for and respond to incoming HTTP requests.
app.Run();
