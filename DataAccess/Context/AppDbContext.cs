using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = (localdb)\\MSSQLLocalDB; Database = TurboazDb; TrustServerCertificate = true; ");
        }

        public DbSet<Bantype> BanTypes { get; set; }

        public DbSet<Brand> Brands {  get; set; }

        public DbSet<CarAnnouncement> CarAnnouncements { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Model> Models { get; set; }

        public DbSet<Photo> Photos { get; set; }
    }
}
