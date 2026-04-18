using Microsoft.EntityFrameworkCore;
using Simple_Proj.Entities;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Simple_Proj.Context
{
    public class CTDbContext : DbContext
    {
        public CTDbContext(DbContextOptions<CTDbContext> options) : base(options) 
        {
        
        }

            public DbSet<Car> Cars { get; set; }
            public DbSet<User> Users { get; set; }
        
    }
}
