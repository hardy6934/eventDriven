using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;

using UserService.DataBase.Entities;

namespace UserService.DataBase
{
    public class UserServiceContext : DbContext
    {
        public DbSet<User> Users { get; set; } 

        public UserServiceContext(DbContextOptions<UserServiceContext> options)
        : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
             .HasIndex(u => u.Email)
             .IsUnique();

        }

    }
}
