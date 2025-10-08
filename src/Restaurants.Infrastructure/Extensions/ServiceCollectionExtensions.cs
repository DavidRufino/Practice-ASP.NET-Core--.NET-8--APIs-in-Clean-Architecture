using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistences;
using Restaurants.Infrastructure.Repositories;
using Restaurants.Infrastructure.Seeders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Extensão responsável por configurar e registrar a camada de infraestrutura da aplicação,
        /// incluindo o <see cref="RestaurantsDbContext"/> no contêiner de injeção de dependência do ASP.NET Core.
        /// </summary>
        /// <param name="services">A coleção de serviços usada para registrar dependências.</param>
        /// <param name="configuration">A configuração da aplicação, utilizada para obter a string de conexão.</param>
        /// <remarks>
        /// Este método utiliza o provedor de banco de dados PostgreSQL via Entity Framework Core.
        /// A string de conexão deve estar definida em <c>appsettings.json</c> com a chave "RestaurantsDb".
        /// </remarks>
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Retrieve the connection string from appsettings.json (or another configuration source).
            // This defines how your application connects to the database (e.g., PostgreSQL).
            // Example: "Host=localhost;Database=RestaurantsDb;Username=postgres;Password=secret"
            var connection = configuration.GetConnectionString("RestaurantsDb");

            // Register the EF Core DbContext with the Dependency Injection container.
            // - RestaurantsDbContext: your custom class that represents the database session.
            // - UseNpgsql(): tells EF Core to use PostgreSQL as the provider (instead of SQL Server, etc.).
            // - The DbContext is registered as *scoped*, meaning:
            //   -> one instance per HTTP request (ideal for web apps, avoids cross-thread issues).
            services.AddDbContext<RestaurantsDbContext>(options => options.UseNpgsql(connection));

            // Register the database seeder class.
            // - IRestaurantSeeder: abstraction for the seeding logic.
            // - RestaurantSeeder: concrete class that populates the DB with initial data (sample restaurants, etc.).
            // - Scoped lifetime means each HTTP request that needs a seeder gets a fresh instance.
            services.AddScoped<IRestaurantSeeder, RestaurantSeeder>();

            // Register the repository implementation.
            // - IRestaurantsRepository: the interface from the Domain layer (abstraction).
            // - RestaurantsRepository: the concrete EF Core-based implementation in the Infrastructure layer.
            services.AddScoped<IRestaurantsRepository, RestaurantsRepository>();
        }
    }
}
