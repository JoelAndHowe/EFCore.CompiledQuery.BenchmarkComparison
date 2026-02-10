using BenchmarkDotNet.Attributes;
using EfCompiledQueryBench.Context;
using EfCompiledQueryBench.Faker;
using EfCompiledQueryBench.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCompiledQueryBench.CompiledQueryBench;

[MemoryDiagnoser]
public class Bench
{
    private const string TempDbFile = "bench.db";
    private int[] _ids = Array.Empty<int>();

    private static readonly Func<AppDbContext, int, User?> _compiledUserQueryById =
        EF.CompileQuery((AppDbContext ctx, int id) =>
        ctx.Users.AsNoTracking()
        .FirstOrDefault(u => u.Id == id));

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={TempDbFile}")
            .Options;

        return new AppDbContext(options);
    }

    [GlobalSetup]
    public void Setup()
    {
        if(File.Exists(TempDbFile))
        {
            File.Delete(TempDbFile);
        }

        using var ctx = CreateContext();
        ctx.Database.EnsureCreated();

        const int numberOfUsers = 2000;

        var faker = UserFaker.Create(seed: 123);
        var users = faker.Generate(numberOfUsers);

        ctx.Users.AddRange(users);
        ctx.SaveChanges();

        _ids = ctx.Users
            .Select(u => u.Id)
            .ToArray();
    }

    [Benchmark(Baseline = true)]
    public int NormalLinq_ById()
    {
        int found = 0;
        using var ctx = CreateContext();

        foreach (var id in _ids)
        {
            var u = ctx.Users.AsNoTracking()
                .FirstOrDefault(x => x.Id == id);

            if (u != null) found++;
        }

        return found;
    }

    [Benchmark]
    public int CompiledQuery_ById()
    {
        int found = 0;
        using var ctx = CreateContext();

        foreach (var id in _ids)
        {
            var u = _compiledUserQueryById(ctx, id);
            if (u != null) found++;
        }

        return found;
    }
}
