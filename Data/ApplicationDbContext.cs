using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Models;

namespace TransferHubAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        public DbSet<Investor> Investors { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Fund> Funds { get; set; }
        public DbSet<Dividend> Dividends { get; set; }
        public DbSet<Intermediary> Intermediaries { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure relationships
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Investor)
                .WithMany(i => i.Accounts)
                .HasForeignKey(a => a.InvestorID)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Fund)
                .WithMany(f => f.Accounts)
                .HasForeignKey(a => a.FundID)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountID)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Dividend>()
                .HasOne(d => d.Fund)
                .WithMany(f => f.Dividends)
                .HasForeignKey(d => d.FundID)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Configure indexes for better performance
            modelBuilder.Entity<Account>()
                .HasIndex(a => new { a.InvestorID, a.FundID })
                .IsUnique();
                
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.Date);
                
            modelBuilder.Entity<Investor>()
                .HasIndex(i => i.Email)
                .IsUnique();
                
            // Configure decimal precision
            modelBuilder.Entity<Fund>()
                .Property(f => f.NAV)
                .HasPrecision(18, 4);
                
            modelBuilder.Entity<Account>()
                .Property(a => a.UnitsHeld)
                .HasPrecision(18, 4);
                
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Units)
                .HasPrecision(18, 4);
                
            modelBuilder.Entity<Dividend>()
                .Property(d => d.Amount)
                .HasPrecision(18, 2);
        }
    }
} 