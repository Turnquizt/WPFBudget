using WPFBudget.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace WPFBudget.Data
{
    public class BudgetDbContext : DbContext
    {
        public DbSet<RecurringExpense> RecurringExpenses { get; set; }
        public DbSet<ExpenseTransaction> ExpenseTransactions { get; set; }
        public DbSet<IncomeTransaction> IncomeTransactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=WPFBudgetDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RecurringExpense>()
                .HasMany(r => r.Transactions)
                .WithOne(t => t.RecurringExpense)
                .HasForeignKey(t => t.RecurringExpenseId);
        }
    }
}
