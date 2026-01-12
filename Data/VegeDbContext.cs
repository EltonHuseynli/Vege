using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Vege.Models;

namespace Vege.Data
{
    public class VegeDbContext : IdentityDbContext<AppUser>
    {
        public VegeDbContext(DbContextOptions options) : base(options)
        {
        }
         public DbSet<Product>products { get; set; }
    }
}
