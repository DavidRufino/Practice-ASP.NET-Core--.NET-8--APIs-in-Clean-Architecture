using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Infrastructure.Persistences
{
    // Classe responsável pela criação e configuração do banco de dados da aplicação.
    // Essa classe herda de DbContext, fornecendo acesso às entidades e controle de persistência de dados.
    internal class RestaurantsDbContext : DbContext
    {
        // Construtor que recebe as opções de configuração do contexto (como string de conexão e provedores de banco).
        // A instância pode ser criada tanto manualmente quanto injetada via Dependency Injection.
        // Exemplo de uso alternativo:
        // internal class RestaurantsDbContext(DbContextOptions<RestaurantsDbContext> options) : DbContext(options)
        public RestaurantsDbContext(DbContextOptions<RestaurantsDbContext> options) : base(options)
        {

        }

        internal DbSet<Restaurant> Restaurants { get; set; }
        internal DbSet<Dish> Dishes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define que Address é parte de Restaurant (não tabela separada)
            modelBuilder.Entity<Restaurant>()
                .OwnsOne(r => r.Address);

            // Define relacionamento 1:N (um restaurante tem vários pratos)
            modelBuilder.Entity<Restaurant>()
                .HasMany(r => r.Dishes)
                .WithOne()
                .HasForeignKey(d => d.RestaurantId);
        }
    }
}