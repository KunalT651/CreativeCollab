using Microsoft.EntityFrameworkCore;
using GroceryInsuranceAPI.Models;

namespace GroceryInsuranceAPI.Data
{
    public class GroceryDbContext : DbContext
    {
        public GroceryDbContext(DbContextOptions<GroceryDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<InsurancePolicy> InsurancePolicies { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Reimbursement> Reimbursements { get; set; }
        public DbSet<PolicyType> PolicyTypes { get; set; }
        public DbSet<Coverage> Coverages { get; set; }
        public DbSet<Risk> Risks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Add any custom model configuration here if needed
            // Seed PolicyType, Coverage, etc. as needed
        }
    }
}
