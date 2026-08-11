using Entities.Entities;
using Entities.Entities.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace DataAccess.Context
{
    public class AppDbContext : IdentityDbContext<AppUser,AppRole,Guid>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = (localdb)\\MSSQLLocalDB; Database = MiniTurboAzDb;Trusted_Connection=True; TrustServerCertificate = true; ");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CarAnnouncement>().HasOne(x=> x.Brand).WithMany(x=>x.Cars).HasForeignKey(x=>x.BrandId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<CarAnnouncement>().HasOne(x=>x.Bantype).WithMany().HasForeignKey(x=>x.BanTypeId).OnDelete(DeleteBehavior.NoAction);
        }
        public DbSet<Bantype> BanTypes { get; set; }

        public DbSet<Brand> Brands {  get; set; }

        public DbSet<CarAnnouncement> CarAnnouncements { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Model> Models { get; set; }

        public DbSet<Photo> Photos { get; set; }

     
    }
}
