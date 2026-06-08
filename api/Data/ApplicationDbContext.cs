using Microsoft.EntityFrameworkCore;
using DotnetLogistics.Models;

namespace DotnetLogistics.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> RegisteredUsers { get; set; }
        public DbSet<Order> userOrders { get; set; }

        public DbSet<Product> InventoryProduct { get; set; }

        public DbSet<Shipping> ShippingDetails { get; set; }
        
        public DbSet<ReturnRequest> ReturnDetails { get; set; }

    }
}
