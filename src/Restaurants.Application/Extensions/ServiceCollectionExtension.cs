using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Extensions
{
    /// <summary>
    /// Classe estática responsável por conter métodos de extensão
    /// relacionados à configuração dos serviços da camada de Application.
    /// </summary>
    public static class ServiceCollectionExtension
    {
        /// <summary>
        /// Método de extensão que adiciona à coleção de serviços (DI container)
        /// todas as dependências da camada de Application.
        /// </summary>
        /// <param name="services">
        /// A coleção de serviços usada para registrar as dependências da aplicação.
        /// Normalmente acessada através de <c>builder.Services</c> no <c>Program.cs</c>.
        /// </param>
        public static void AddApplication(this IServiceCollection services)
        {
            // O método AddScoped<TInterface, TImplementation>() registra o serviço com "lifetime" do tipo Scoped.
            // Isso significa:
            // - Uma nova instância de TImplementation é criada uma vez por requisição HTTP.
            // - Essa mesma instância é reutilizada em toda a requisição atual.
            //
            // Neste exemplo:
            // Sempre que a aplicação requisitar uma instância de IRestaurantsService,
            // o container de injeção de dependência fornecerá uma instância de RestaurantsService.
            services.AddScoped<IRestaurantsService, RestaurantsService>();
        }
    }
}
