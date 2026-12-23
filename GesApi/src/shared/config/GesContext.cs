using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.shared.data.modelsEFCore;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.shared.config {
    public class GesContext : DbContext {
        public GesContext(DbContextOptions<GesContext> options) : base(options) { }

        public DbSet<Buyer> Buyers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<ProfileTypes> ProfileTypes { get; set; }
        public DbSet<RefreshTokens> RefreshTokens { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<OrderTicket> OrderTicket { get; set; }
        public DbSet<ProductSales> ProductSales { get; set; }
        public DbSet<Tables> Tables { get; set; }
        public DbSet<TablesTime> TablesTime { get; set; }
    }
}