using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HydroMap.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HydroMap.Data
{
    public class MyContext:DbContext
    {
        public DbSet<River> Rivers { get; set; }
        public DbSet<Dam> Dams { get; set; }
        public DbSet<Lake> Lakes { get; set; }

        public MyContext() { }
        public MyContext(DbContextOptions options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(Configuration.ConnectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<River>()
                .HasMany(r => r.Dams);

            modelBuilder.Entity<River>()
                .HasMany(r => r.Lakes);

            modelBuilder.Entity<Dam>()
                .HasOne(d => d.River);

            modelBuilder.Entity<Lake>()
                .HasOne(l => l.River);
        }
    }
}
