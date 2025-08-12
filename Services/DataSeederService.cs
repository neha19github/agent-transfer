using TransferHubAPI.Data;
using TransferHubAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TransferHubAPI.Services
{
    public class DataSeederService
    {
        private readonly ApplicationDbContext _context;

        public DataSeederService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Check if data already exists
            if (await _context.Investors.AnyAsync())
            {
                return; // Data already seeded
            }

            // Seed Intermediaries
            var intermediaries = new List<Intermediary>
            {
                new Intermediary { Name = "ABC Securities", Type = "Broker", AccountsManaged = 150 },
                new Intermediary { Name = "XYZ Bank", Type = "Bank", AccountsManaged = 300 },
                new Intermediary { Name = "Investment Partners", Type = "DistributionPartner", AccountsManaged = 75 },
                new Intermediary { Name = "Capital Holdings", Type = "Broker", AccountsManaged = 200 }
            };

            _context.Intermediaries.AddRange(intermediaries);
            await _context.SaveChangesAsync();

            // Seed Funds
            var funds = new List<Fund>
            {
                new Fund { Name = "Blue Chip Equity Fund", NAV = 125.50m, Currency = "USD", FundType = "Equity" },
                new Fund { Name = "Government Bond Fund", NAV = 110.25m, Currency = "USD", FundType = "Debt" },
                new Fund { Name = "Balanced Growth Fund", NAV = 98.75m, Currency = "USD", FundType = "Hybrid" },
                new Fund { Name = "Tech Innovation Fund", NAV = 145.80m, Currency = "USD", FundType = "Equity" },
                new Fund { Name = "Global Income Fund", NAV = 105.90m, Currency = "USD", FundType = "Debt" }
            };

            _context.Funds.AddRange(funds);
            await _context.SaveChangesAsync();

            // Seed Investors
            var investors = new List<Investor>
            {
                new Investor { Name = "John Smith", Address = "123 Main St, New York, NY", Email = "john.smith@email.com", Phone = "+1-555-0101", KYCStatus = "Active" },
                new Investor { Name = "Sarah Johnson", Address = "456 Oak Ave, Los Angeles, CA", Email = "sarah.johnson@email.com", Phone = "+1-555-0102", KYCStatus = "Active" },
                new Investor { Name = "Michael Brown", Address = "789 Pine St, Chicago, IL", Email = "michael.brown@email.com", Phone = "+1-555-0103", KYCStatus = "Pending" },
                new Investor { Name = "Emily Davis", Address = "321 Elm St, Houston, TX", Email = "emily.davis@email.com", Phone = "+1-555-0104", KYCStatus = "Active" },
                new Investor { Name = "Robert Wilson", Address = "654 Maple Ave, Phoenix, AZ", Email = "robert.wilson@email.com", Phone = "+1-555-0105", KYCStatus = "Active" },
                new Investor { Name = "Jennifer Garcia", Address = "987 Cedar St, Philadelphia, PA", Email = "jennifer.garcia@email.com", Phone = "+1-555-0106", KYCStatus = "Rejected" }
            };

            _context.Investors.AddRange(investors);
            await _context.SaveChangesAsync();

            // Seed Accounts
            var accounts = new List<Account>
            {
                new Account { InvestorID = 1, FundID = 1, UnitsHeld = 100.5m, AccountType = "Regular", Status = "Active" },
                new Account { InvestorID = 1, FundID = 2, UnitsHeld = 250.0m, AccountType = "SIP", Status = "Active" },
                new Account { InvestorID = 2, FundID = 1, UnitsHeld = 75.25m, AccountType = "Premium", Status = "Active" },
                new Account { InvestorID = 2, FundID = 3, UnitsHeld = 150.75m, AccountType = "Regular", Status = "Active" },
                new Account { InvestorID = 3, FundID = 4, UnitsHeld = 50.0m, AccountType = "Regular", Status = "Inactive" },
                new Account { InvestorID = 4, FundID = 2, UnitsHeld = 300.5m, AccountType = "SIP", Status = "Active" },
                new Account { InvestorID = 4, FundID = 5, UnitsHeld = 125.25m, AccountType = "Premium", Status = "Active" },
                new Account { InvestorID = 5, FundID = 1, UnitsHeld = 200.0m, AccountType = "Regular", Status = "Active" },
                new Account { InvestorID = 5, FundID = 3, UnitsHeld = 175.5m, AccountType = "SIP", Status = "Active" }
            };

            _context.Accounts.AddRange(accounts);
            await _context.SaveChangesAsync();

            // Seed Transactions
            var transactions = new List<Transaction>
            {
                new Transaction { AccountID = 1, Type = "Purchase", Amount = 10000.00m, Units = 79.60m, Date = DateTime.Now.AddDays(-30), Status = "Completed" },
                new Transaction { AccountID = 1, Type = "Purchase", Amount = 2500.00m, Units = 20.90m, Date = DateTime.Now.AddDays(-15), Status = "Completed" },
                new Transaction { AccountID = 2, Type = "Purchase", Amount = 25000.00m, Units = 226.82m, Date = DateTime.Now.AddDays(-45), Status = "Completed" },
                new Transaction { AccountID = 2, Type = "Purchase", Amount = 2500.00m, Units = 23.18m, Date = DateTime.Now.AddDays(-5), Status = "Completed" },
                new Transaction { AccountID = 3, Type = "Purchase", Amount = 8000.00m, Units = 63.74m, Date = DateTime.Now.AddDays(-20), Status = "Completed" },
                new Transaction { AccountID = 3, Type = "Purchase", Amount = 1500.00m, Units = 11.51m, Date = DateTime.Now.AddDays(-10), Status = "Completed" },
                new Transaction { AccountID = 4, Type = "Purchase", Amount = 15000.00m, Units = 151.89m, Date = DateTime.Now.AddDays(-25), Status = "Completed" },
                new Transaction { AccountID = 5, Type = "Purchase", Amount = 7500.00m, Units = 51.43m, Date = DateTime.Now.AddDays(-35), Status = "Completed" },
                new Transaction { AccountID = 6, Type = "Purchase", Amount = 30000.00m, Units = 272.17m, Date = DateTime.Now.AddDays(-40), Status = "Completed" },
                new Transaction { AccountID = 6, Type = "Purchase", Amount = 3000.00m, Units = 28.33m, Date = DateTime.Now.AddDays(-8), Status = "Completed" },
                new Transaction { AccountID = 7, Type = "Purchase", Amount = 12500.00m, Units = 118.01m, Date = DateTime.Now.AddDays(-18), Status = "Completed" },
                new Transaction { AccountID = 8, Type = "Purchase", Amount = 20000.00m, Units = 159.36m, Date = DateTime.Now.AddDays(-22), Status = "Completed" },
                new Transaction { AccountID = 9, Type = "Purchase", Amount = 17500.00m, Units = 177.22m, Date = DateTime.Now.AddDays(-28), Status = "Completed" },
                new Transaction { AccountID = 1, Type = "Redemption", Amount = 2500.00m, Units = 19.92m, Date = DateTime.Now.AddDays(-3), Status = "Pending" },
                new Transaction { AccountID = 4, Type = "Transfer", Amount = 5000.00m, Units = 50.65m, Date = DateTime.Now.AddDays(-1), Status = "Completed" }
            };

            _context.Transactions.AddRange(transactions);
            await _context.SaveChangesAsync();

            // Seed Dividends
            var dividends = new List<Dividend>
            {
                new Dividend { FundID = 1, Amount = 2.50m, Date = DateTime.Now.AddDays(-60), ReinvestmentOption = "Reinvest" },
                new Dividend { FundID = 1, Amount = 2.75m, Date = DateTime.Now.AddDays(-30), ReinvestmentOption = "Reinvest" },
                new Dividend { FundID = 2, Amount = 1.80m, Date = DateTime.Now.AddDays(-90), ReinvestmentOption = "Payout" },
                new Dividend { FundID = 2, Amount = 1.85m, Date = DateTime.Now.AddDays(-60), ReinvestmentOption = "Payout" },
                new Dividend { FundID = 2, Amount = 1.90m, Date = DateTime.Now.AddDays(-30), ReinvestmentOption = "Reinvest" },
                new Dividend { FundID = 3, Amount = 1.25m, Date = DateTime.Now.AddDays(-45), ReinvestmentOption = "Reinvest" },
                new Dividend { FundID = 4, Amount = 3.20m, Date = DateTime.Now.AddDays(-75), ReinvestmentOption = "Payout" },
                new Dividend { FundID = 4, Amount = 3.45m, Date = DateTime.Now.AddDays(-45), ReinvestmentOption = "Reinvest" },
                new Dividend { FundID = 5, Amount = 1.65m, Date = DateTime.Now.AddDays(-50), ReinvestmentOption = "Payout" },
                new Dividend { FundID = 5, Amount = 1.70m, Date = DateTime.Now.AddDays(-20), ReinvestmentOption = "Reinvest" }
            };

            _context.Dividends.AddRange(dividends);
            await _context.SaveChangesAsync();
        }
    }
} 