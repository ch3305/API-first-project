using AutoMapper;
using DTO_s;
using Entities;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task GetCategories_WithRepositoryCategories_MapsAndReturnsDtos()
    {
        var categories = new[] { new Category { Id = 1, CategoryName = "Bouquets" } };
        var response = new[] { new CategoryDTOResponse(1, "Bouquets") };
        var repository = new Mock<ICategoryRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.GetCategories()).ReturnsAsync(categories);
        mapper.Setup(m => m.Map<IEnumerable<CategoryDTOResponse>>(categories)).Returns(response);

        var service = new CategoryService(repository.Object, mapper.Object);

        var result = await service.GetCategories();

        Assert.Equal(response, result);
        repository.Verify(r => r.GetCategories(), Times.Once);
    }

    [Fact]
    public async Task GetCategoryById_MissingCategory_ReturnsNull()
    {
        var repository = new Mock<ICategoryRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.GetCategoryById(999)).ReturnsAsync((Category)null!);

        var service = new CategoryService(repository.Object, mapper.Object);

        var result = await service.GetCategoryById(999);

        Assert.Null(result);
        mapper.Verify(m => m.Map<CategoryDTOResponse>(It.IsAny<Category>()), Times.Never);
    }
}

public class ProductServiceTests
{
    [Fact]
    public async Task GetProducts_WithRepositoryProducts_MapsEveryProduct()
    {
        var category = new Category { Id = 1, CategoryName = "Bouquets" };
        var products = new[]
        {
            new Product
            {
                Id = 1,
                ProductName = "Red Rose Bouquet",
                Description = "A bouquet of fresh red roses",
                Price = 49.90m,
                Category = category
            }
        };
        var response = new ProductDTOResponse(
            1,
            "Red Rose Bouquet",
            "A bouquet of fresh red roses",
            49.90m,
            new CategoryDTOResponse(1, "Bouquets"));
        var repository = new Mock<IProductRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.GetProducts()).ReturnsAsync(products);
        mapper.Setup(m => m.Map<ProductDTOResponse>(products[0])).Returns(response);

        var service = new ProductService(repository.Object, mapper.Object);

        var result = (await service.GetProducts()).ToList();

        Assert.Single(result);
        Assert.Equal(response, result[0]);
        repository.Verify(r => r.GetProducts(), Times.Once);
    }
}

public class UserServiceTests
{
    [Fact]
    public void GetUserById_MissingUser_ReturnsNull()
    {
        var repository = new Mock<IUserRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.GetUserById(999)).Returns((User)null!);

        var service = new UserService(repository.Object, mapper.Object);

        var result = service.GetUserById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_WithValidUser_ReturnsMappedUser()
    {
        var user = new User
        {
            Id = 1,
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            Password = "password"
        };
        var response = new UserDTOResponse(1, "test@example.com", "Test", "User");
        var repository = new Mock<IUserRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.AddUser(user)).ReturnsAsync(user);
        mapper.Setup(m => m.Map<UserDTOResponse>(user)).Returns(response);

        var service = new UserService(repository.Object, mapper.Object);

        var result = await service.AddUser(user);

        Assert.Equal(response, result);
        repository.Verify(r => r.AddUser(user), Times.Once);
    }

    [Fact]
    public async Task DeleteUser_WithRepositoryResult_DelegatesAndReturnsResult()
    {
        var repository = new Mock<IUserRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.DeleteUser(1)).ReturnsAsync(true);

        var service = new UserService(repository.Object, mapper.Object);

        var result = await service.DeleteUser(1);

        Assert.True(result);
        repository.Verify(r => r.DeleteUser(1), Times.Once);
    }
}

public class OrderServiceTests
{
    [Fact]
    public async Task GetOrderById_WithRepositoryOrder_MapsOrder()
    {
        var order = new Order { Id = 1, UserId = 7, OrderSum = 49.90m };
        var response = new OrderDTOResponse(
            1,
            7,
            DateOnly.FromDateTime(DateTime.Today),
            49.90m,
            new List<OrderItemDTOResponse>());
        var repository = new Mock<IOrderRepository>();
        var mapper = new Mock<IMapper>();
        repository.Setup(r => r.GetOrderById(1)).ReturnsAsync(order);
        mapper.Setup(m => m.Map<OrderDTOResponse>(order)).Returns(response);

        var service = new OrderService(repository.Object, mapper.Object);

        var result = await service.GetOrderById(1);

        Assert.Equal(response, result);
        repository.Verify(r => r.GetOrderById(1), Times.Once);
    }
}
