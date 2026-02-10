using EfCompiledQueryBench.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCompiledQueryBench.Context;

internal class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
}
