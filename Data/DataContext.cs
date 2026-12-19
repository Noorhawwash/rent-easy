using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentEasy.Models;

namespace RentEasy.Data
{
    public class DataContext : IdentityDbContext<ApplicationUser>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyDetails> PropertyDetails { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }

        


    }
}