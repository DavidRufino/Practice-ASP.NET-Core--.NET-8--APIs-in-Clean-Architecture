using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories
{
    // Abstraction (interface) for data access logic related to restaurants.
    // It allows the Application layer to work with data WITHOUT knowing how it’s stored (SQL, file, etc.).
    public interface IRestaurantsRepository
    {
        // Async method to get all restaurants from the data store.
        // Returns a list of Restaurant domain entities.
        Task<IEnumerable<Restaurant>> GetAllAsync();

        Task<Restaurant?> GetByIdAsync(int id);
    }
}
