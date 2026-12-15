using Microsoft.EntityFrameworkCore;
using Repositories;
using Entities;

namespace Tests;

internal static class TestDbContextFactory
{
    public static StoreDbContext Create(string testName)
    {
        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseInMemoryDatabase($"{testName}-{Guid.NewGuid()}")
            .Options;

        return new StoreDbContext(options);
    }
}
