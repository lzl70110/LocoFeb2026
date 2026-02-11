using Loco.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Loco.Data
    {
    public class LocoDbContext : IdentityDbContext
        {
        public LocoDbContext(DbContextOptions<LocoDbContext> options)
            : base(options)
            {
            }
        override protected void OnModelCreating(ModelBuilder builder)
            {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(LocoDbContext).Assembly);
            }
        public DbSet<Locomotive> Locomotives { get; set; } = null!;
        public DbSet<ShiftWork> ShiftWorks { get; set; } = null!;

        public DbSet<Fuel> Fuels { get; set; } = null!;

        }

    }
