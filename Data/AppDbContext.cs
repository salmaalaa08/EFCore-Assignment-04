using Microsoft.EntityFrameworkCore;

namespace EFCore04
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=BankManagementSystem;User Id=sa;Password=saLma@287;TrustServerCertificate=True;"
            );
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(b =>
            {
                b.HasKey(x => x.Code);
                b.Property(x => x.Code).HasMaxLength(20);
                b.Property(x => x.Name).IsRequired().HasMaxLength(100);
                b.Property(x => x.Address).IsRequired().HasMaxLength(200);
                b.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
            });

            modelBuilder.Entity<Manager>(m =>
            {
                m.HasOne(x => x.Branch)
                .WithOne(b => b.Manager)
                .HasForeignKey<Manager>(x => x.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Customer>(c =>
            {
                c.HasIndex(x => x.NationalId).IsUnique();
                c.Property(x => x.CustomerType).HasConversion<string>();
            });

            modelBuilder.Entity<Account>(a =>
            {
                a.HasKey(x => x.AccountNumber);
                a.Property(x => x.CurrentBalance).HasColumnType("decimal(18,2)");
                a.Property(x => x.AccountType).HasConversion<string>();
                a.Property(x => x.AccountStatus).HasConversion<string>();
                a.HasOne(x => x.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(x => x.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CustomerAccount>(ca =>
            {
                ca.HasKey(x => new { x.CustomerId, x.AccountNumber });
                ca.Property(x => x.OwnershipType).HasConversion<string>();
                ca.Property(x => x.AccountStatus).HasConversion<string>();
                ca.HasOne(x => x.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(x => x.CustomerId);
                ca.HasOne(x => x.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(x => x.AccountNumber);
            });

            modelBuilder.Entity<Transaction>(t =>
            {
                t.HasKey(x => x.TransactionNumber);
                t.Property(x => x.Amount).HasColumnType("decimal(18,2)");
                t.Property(x => x.TransactionType).HasConversion<string>();
                t.HasOne(x => x.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(x => x.AccountNumber);
            });

            SeedData(modelBuilder);
        }
        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>().HasData(
                new Branch { Code = "CAI-01", Name = "Cairo Main Branch",  Address = "5 Tahrir Square, Cairo",      PhoneNumber = "0223456789" },
                new Branch { Code = "ALX-01", Name = "Alexandria Branch",  Address = "12 Corniche St, Alexandria",  PhoneNumber = "0345678901" },
                new Branch { Code = "GIZ-01", Name = "Giza Branch",        Address = "88 Pyramids Ave, Giza",       PhoneNumber = "0238765432" }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@bank.com", PhoneNumber = "0111000001", HireDate = new DateTime(2015, 3, 1),  BranchCode = "CAI-01" },
                new Manager { Id = 2, FullName = "Sara Mahmoud", Email = "sara.mahmoud@bank.com", PhoneNumber = "0111000002", HireDate = new DateTime(2017, 7, 15), BranchCode = "ALX-01" },
                new Manager { Id = 3, FullName = "Khaled Fawzy", Email = "khaled.fawzy@bank.com", PhoneNumber = "0111000003", HireDate = new DateTime(2019, 1, 20), BranchCode = "GIZ-01" }
            );
        }
    }
}