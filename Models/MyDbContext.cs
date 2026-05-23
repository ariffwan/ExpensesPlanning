using ExpensesPlanning.Controllers;
using ExpensesPlanning.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExpensesPlanning.Models
{
    public class MyDbContext : DbContext
    {
        // put all database connection here
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }


        // based on ERD diagram for any relationship between two tables
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
			modelBuilder.Entity<Account>()
		    .Property(p => p.accountid)
		    .HasDefaultValueSql("gen_random_uuid()"); // PostgreSQL built-in function
		}
        public DbSet<ExpensesPlanning.Models.Account> Account { get; set; } = default!;
        public DbSet<ExpensesPlanning.Models.BudgetPlan> BudgetPlan { get; set; } = default!;
        public DbSet<ExpensesPlanning.Models.BudgetDetail> BudgetDetail { get; set; } = default!;
    }
}
