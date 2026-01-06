

using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

       modelBuilder.Entity<AppUser>().HasData(
                     new AppUser { Id = "bob-id", DisplyName = "Bob", Email = "bob@test.com" },
            new AppUser { Id = "tom-id", DisplyName = "Tom", Email = "tom@test.com" },
            new AppUser { Id = "jane-id", DisplyName = "Jane", Email = "jane@test.com" }
         );
    }
}













// using System;
// using System.Security.Cryptography.X509Certificates;
// using Microsoft.EntityFrameworkCore;

// namespace API.Data;


// // public class AppDbContext : DbContext
// // {
// //     public AppDbContext(DbContextOptions options) : base(options)

   
// //         public DbSet<AppUser> Users { get; set; }
// // }



// // using System;
// // using System.Security.Cryptography.X509Certificates;
// // using Microsoft.EntityFrameworkCore;

// // namespace API.Data;


// // public class AppDbContext : DbContext
// // {
// //     public AppDbC ptions options) : base(options)

   
// //         public DbSet<AppUser> Users { get; set; }
// // }