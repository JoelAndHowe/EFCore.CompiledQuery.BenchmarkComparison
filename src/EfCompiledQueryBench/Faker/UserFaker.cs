using Bogus;
using EfCompiledQueryBench.Models;

namespace EfCompiledQueryBench.Faker;


public static class UserFaker
{
    public static Faker<User> Create(int seed = 123)
    {
        Randomizer.Seed = new Random(seed);

        return new Faker<User>()
            .RuleFor(u => u.Forename, f => f.Name.FirstName())
            .RuleFor(u => u.Surname, f => f.Name.LastName())
            .RuleFor(u => u.DateOfBirth, f =>
                DateOnly.FromDateTime(
                    f.Date.Between(
                        new DateTime(1940, 1, 1),
                        new DateTime(2010, 12, 31)
                    )
                )
            );
    }
}

