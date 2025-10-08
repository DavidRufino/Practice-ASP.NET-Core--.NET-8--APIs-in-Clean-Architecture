using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Domain.Entities
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }

        // Addind new property KiloCalories
        // Create and then review the migration for new changes
        // Tools > Nuget Package Manager > Package Manager Console (attempt the to the Default project)
        // PM> add-migration KiloCaloriesAddedToDish
        // *Check the migrations is created successfully
        // apply the migration, Go again to Tools > Nuget Package Manager > Package Manager
        // PM> update-database
        public int? KiloCalories { get; set; }

        public int RestaurantId { get; set; }
    }
}