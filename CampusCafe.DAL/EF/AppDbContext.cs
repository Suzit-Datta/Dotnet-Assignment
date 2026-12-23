using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cafe> Cafes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admin>()
                .HasOne(a => a.Profile)
                .WithOne(p => p.Admin)
                .HasForeignKey<Profile>(p => p.AdminId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cafe>()
                .HasOne(c => c.Profile)
                .WithOne(p => p.Cafe)
                .HasForeignKey<Profile>(p => p.CafeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Profile)
                .WithOne(p => p.Customer)
                .HasForeignKey<Profile>(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Each customer has one cart
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Cart)
                .WithOne(c => c.Customer)
                .HasForeignKey<Cart>(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(i => i.FoodItem)
                .WithMany()
                .HasForeignKey(i => i.FoodItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Each cafe has its own menu
            modelBuilder.Entity<FoodItem>()
                .HasOne(f => f.Cafe)
                .WithMany(c => c.FoodItems)
                .HasForeignKey(f => f.CafeId)
                .OnDelete(DeleteBehavior.Cascade);

            // A food item appears once per cart; change Quantity to add more
            modelBuilder.Entity<CartItem>()
                .HasIndex(i => new { i.CartId, i.FoodItemId })
                .IsUnique();

            // Restrict: order history must survive, so these can't be deleted while orders use them
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Cafe)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CafeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.FoodItem)
                .WithMany()
                .HasForeignKey(i => i.FoodItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
