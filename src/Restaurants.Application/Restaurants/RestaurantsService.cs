using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants
{
    // Public interface defining operations available for Restaurant-related features.
    // The controller depends on this, not on the concrete implementation.
    internal class RestaurantsService : IRestaurantsService
    {
        private readonly IRestaurantsRepository _restaurantsRepository;
        private readonly ILogger<RestaurantsService> _logger;

        public RestaurantsService(IRestaurantsRepository restaurantsRepository, ILogger<RestaurantsService> logger)
        {
            this._logger = logger;
            this._restaurantsRepository = restaurantsRepository;
        }

        // Retrieves all restaurants (domain -> DTO mapping could be added later).
        public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
        {
            this._logger.LogInformation($"[RestaurantsService] GetAllRestaurantsAsync Getting All Restaurants");
            var restaurants = await _restaurantsRepository.GetAllAsync();
            return restaurants;
        }

        public async Task<Restaurant?> GetRestaurantsByIdAsync(int id)
        {
            this._logger.LogInformation($"[RestaurantsService] GetRestaurantsByIdAsync Getting Restaurant {id}");
            var restaurants = await _restaurantsRepository.GetByIdAsync(id);
            return restaurants;
        }
    }
}
