using FinanceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Data
{
    public class FinanceAppContext(DbContextOptions<FinanceAppContext> options) : DbContext(options)
    {
        public DbSet<Expense>? Expenses { get; set; }
    }
}
