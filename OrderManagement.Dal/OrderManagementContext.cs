using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderManagement.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Dal
{
    public class OrderManagementContext(DbContextOptions options) : DbContext(options)
    {

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Order> Orders => Set<Order>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Customer>().ToTable("TBL_CUSTOMER").HasKey(c => c.Id);

            //modelBuilder.Entity<Customer>().Property(c => c.Name).HasColumnName("COL_NAME").IsRequired(true);

            modelBuilder.Entity<Customer>().Property(c => c.TotalRevenue).HasPrecision(18, 2);

            //modelBuilder.Entity<Customer>().HasOne(c => c.Address).WithOne().HasForeignKey<Customer>();

            modelBuilder.Entity<Customer>().OwnsOne(c => c.Address);

            modelBuilder.Entity<Customer>().HasMany(c => c.Orders).WithOne(o => o.Customer).IsRequired(true);
        }
    }
}
