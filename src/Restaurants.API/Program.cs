using Restaurants.API.Controllers;
using Restaurants.Infrastructure.Extensions;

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
// AddScoped<TInterface, TImplementation>() means:
// - A new instance of TImplementation is created once per HTTP request.
// - That same instance is shared throughout the duration of that request.
// In this example:
// Whenever the app needs an IWeatherForecastService, it will receive a WeatherForecastService.
builder.Services.AddScoped<IWeatherForecastService, WeatherForecastService>();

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
