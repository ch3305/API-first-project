using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace Tests;

public class CategoryRepositoryTests
{
    [Fact]
    public async Task GetCategories_WithSeededCategories_ReturnsAllCategories()
    {
        await using var context = CreateContext();
        context.Categories.AddRange(
            new Category { Id = 1, CategoryName = "Bouquets" },
            new Category { Id = 2, CategoryName = "Potted Plants" });
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var categories = (await repository.GetCategories()).ToList();

        Assert.Equal(2, categories.Count);
    }

    [Fact]
    public async Task GetCategoryById_MissingCategory_ReturnsNull()
    {
        await using var context = CreateContext();
        var repository = new CategoryRepository(context);

        var category = await repository.GetCategoryById(999);

        Assert.Null(category);
    }

    private static StoreDbContext CreateContext()
    {
        return TestDbContextFactory.Create(nameof(CategoryRepositoryTests));
    }
}

public class ProductRepositoryTests
{
    [Fact]
    public async Task GetProducts_WithCategory_ReturnsProductsWithCategory()
    {
        await using var context = CreateContext();
        var category = new Category { Id = 1, CategoryName = "Bouquets" };
        context.Products.Add(new Product
        {
            Id = 1,
            ProductName = "Red Rose Bouquet",
            CategoryId = category.Id,
            Category = category,
            Price = 49.90m,
            Description = "A bouquet of fresh red roses",
            ImageName = "red-rose-bouquet.jpg"
        });
        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var product = Assert.Single(await repository.GetProducts());

        Assert.Equal("Bouquets", product.Category.CategoryName);
    }

    private static StoreDbContext CreateContext()
    {
        return TestDbContextFactory.Create(nameof(ProductRepositoryTests));
    }
}

public class UserRepositoryTests
{
    [Fact]
    public async Task AddUser_WithValidUser_PersistsAndReturnsUser()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);
        var user = new User
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            Password = "password"
        };

        var created = await repository.AddUser(user);

        Assert.True(created.Id > 0);
        Assert.Single(context.Users);
    }

    [Fact]
    public async Task UpdateUser_MissingUser_ReturnsFalse()
    {
        await using var context = CreateContext();
        var repository = new UserRepository(context);

        var updated = await repository.UpdateUser(new User
        {
            Id = 999,
            FirstName = "Missing",
            LastName = "User",
            Email = "missing@example.com",
            Password = "password"
        });

        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteUser_ExistingUser_RemovesUser()
    {
        await using var context = CreateContext();
        context.Users.Add(new User
        {
            Id = 1,
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            Password = "password"
        });
        await context.SaveChangesAsync();
        var repository = new UserRepository(context);

        var deleted = await repository.DeleteUser(1);

        Assert.True(deleted);
        Assert.Empty(context.Users);
    }

    [Fact]
    public void Login_InvalidCredentials_ReturnsNull()
    {
        using var context = CreateContext();
        var repository = new UserRepository(context);

        var result = repository.Login(new LoginUser
        {
            email = "missing@example.com",
            password = "wrong"
        });

        Assert.Null(result);
    }

    private static StoreDbContext CreateContext()
    {
        return TestDbContextFactory.Create(nameof(UserRepositoryTests));
    }
}

public class OrderRepositoryTests
{
    [Fact]
    public async Task PostOrder_MissingProduct_ReturnsNull()
    {
        await using var context = CreateContext();
        var repository = new OrderRepository(context);
        var order = new Order
        {
            UserId = 1,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = 999, Quantity = 2 }
            }
        };

        var result = await repository.PostOrder(order);

        Assert.Null(result);
    }

    [Fact]
    public async Task PostOrder_ValidItems_CalculatesOrderSum()
    {
        await using var context = CreateContext();
        context.Products.Add(new Product
        {
            Id = 1,
            ProductName = "Red Rose Bouquet",
            CategoryId = 1,
            Price = 49.90m,
            Description = "A bouquet of fresh red roses",
            ImageName = "red-rose-bouquet.jpg"
        });
        await context.SaveChangesAsync();
        var repository = new OrderRepository(context);
        var order = new Order
        {
            UserId = 1,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = 1, Quantity = 2 }
            }
        };

        var result = await repository.PostOrder(order);

        Assert.NotNull(result);
        Assert.Equal(99.80m, result.OrderSum);
    }

    private static StoreDbContext CreateContext()
    {
        return TestDbContextFactory.Create(nameof(OrderRepositoryTests));
    }
}
