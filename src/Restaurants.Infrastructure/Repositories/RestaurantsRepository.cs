using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistences;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Infrastructure.Repositories
{
    // Concrete implementation of IRestaurantRepository.
    // This class talks directly to the database using Entity Framework Core.
    internal class RestaurantsRepository : IRestaurantsRepository
    {
        // Using primary constructor injection (C# 12 feature) for the DbContext.
        private readonly RestaurantsDbContext _dbContext;

        public RestaurantsRepository(RestaurantsDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        /// <summary>
        /// Returns all restaurants from the database asynchronously.
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            var restaurants = await this._dbContext.Restaurants.ToListAsync();
            return restaurants;
        }

        public async Task<Restaurant?> GetByIdAsync(int id)
        {
            var restaurants = await this._dbContext.Restaurants.FirstOrDefaultAsync(x => x.Id == id);
            return restaurants;
        }
    }
}
