using HomeWorkInfrastraction.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWorkInfrastraction.BaseDb;

public class AppDbContext : DbContext
{
    public  AppDbContext(DbContextOptions options) : base(options) {}
    
    public DbSet<Product>  Products { get; set; }
}