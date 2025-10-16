using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Models;
using LoanManagementSystem.Enums;


namespace LoanManagementSystem.Data
{
    public class LoanDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; } = null!;

        public DbSet<Loan> Loans { get; set; } = null!;

        public DbSet<Payment> Payments { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LoanManagement.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //configure the database connection 
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);

            });

            //configure loan entity
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(e => e.LoanId);
                
                //one custome rcan have many loans
                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.Loans)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                //store enum as string in database
                entity.Property(e => e.LoanType)
                      .HasConversion<string>();

                entity.Property(e => e.Status)
                .HasConversion<string>();




            });

            //configure payment entity
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.PaymentId);
                entity.HasOne(p => p.Loan)
                      .WithMany(l => l.Payments)
                      .HasForeignKey(p => p.LoanId)
                      .OnDelete(DeleteBehavior.Cascade);

                //store enum as string in database
                entity.Property(p => p.PaymentType)
                      .HasConversion<string>();
            });
        }
    }
}
