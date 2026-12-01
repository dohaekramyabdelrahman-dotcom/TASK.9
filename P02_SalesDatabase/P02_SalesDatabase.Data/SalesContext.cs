using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.P02_SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Data
{
    internal class SalesContext  : DbContext
    {
            public DbSet<Product> Products { get; set; }
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Store> Stores { get; set; }
            public DbSet<Sale> Sales { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Data Source=.;Integrated Security=True; initial catalog =TASK;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
            }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasMaxLength(250)
                .IsRequired()
                .HasDefaultValue("No description");
            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()");
        }
        }
}
