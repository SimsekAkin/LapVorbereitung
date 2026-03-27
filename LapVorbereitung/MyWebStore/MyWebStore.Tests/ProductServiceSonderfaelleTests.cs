using Microsoft.EntityFrameworkCore;
using MyWebStore.Models;
using MyWebStore.Models.Entities;
using MyWebStore.Models.Enums;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Services.ProductService;
using Xunit;

namespace MyWebStore.Tests;

// The ProductServiceSonderfaelleTests class contains unit tests for the UpdateProductAsync method of the ProductService class, specifically testing edge cases such as when a product is not found, when there are no changes to update, and when a product is successfully updated.
public class ProductServiceSonderfaelleTests
{
    [Fact]
    public async Task UpdateProductAsync_Sonderfaelle_ReturnsExpectedResult()
    {
        // Set up an in-memory database for testing
        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=app.test.db")
            .Options;

        // Ensure a clean database state before running the test
        await using var context = new AppDbContext(dbOptions);
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        // Seed the database with initial data for testing
        context.Types.AddRange(
            new MyWebStore.Models.Entities.Type { Id = 1, Name = "Type 1" },
            new MyWebStore.Models.Entities.Type { Id = 2, Name = "Type 2" });
        context.Products.Add(new Product
        {
            Id = 1,
            Name = "Red Rose",
            Description = "Fresh red rose bouquet",
            Price = 19,
            ImageUrl = "red-rose.png",
            TypeId = 1
        });
        await context.SaveChangesAsync();

        // Create a fake product repository and the product service for testing
        var repository = new FakeProductRepository(context);
        var service = new ProductService(repository, context);

        // Test case: Product not found
        var notFound = await service.UpdateProductAsync(new Product
        {
            Id = 404,
            Name = "White Lily",
            Description = "White lily bouquet",
            Price = 15,
            ImageUrl = "white-lily.png",
            TypeId = 1
        });
        Assert.Equal(UpdateEnum.NotFound, notFound);

        // Test case: No changes to update
        var noChanges = await service.UpdateProductAsync(new Product
        {
            Id = 1,
            Name = "Red Rose",
            Description = "Fresh red rose bouquet",
            Price = 19,
            ImageUrl = "red-rose.png",
            TypeId = 1
        });
        Assert.Equal(UpdateEnum.NoChanges, noChanges);

        // Test case: Successful update
        var updated = await service.UpdateProductAsync(new Product
        {
            Id = 1,
            Name = "Blue Rose",
            Description = "Rare blue rose bouquet",
            Price = 30,
            ImageUrl = "blue-rose.png",
            TypeId = 2
        });
        Assert.Equal(UpdateEnum.Updated, updated);

        // Verify that the product was updated in the database
        var persisted = await context.Products.SingleAsync(p => p.Id == 1);
        Assert.Equal("Blue Rose", persisted.Name);
        Assert.Equal(30, persisted.Price);
        Assert.Equal(2, persisted.TypeId);
    }

    // The FakeProductRepository class is a simple implementation of the IProductRepository interface that interacts with the in-memory database context for testing purposes. It provides a method to retrieve a product by its ID, while other methods throw a NotSupportedException since they are not used in this test.
    private class FakeProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public FakeProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return NotUsed<Task<IEnumerable<Product>>>();
        }

        //Only the GetProductByIdAsync method is implemented to retrieve a product by its ID from the in-memory database context, while the other methods throw a NotSupportedException since they are not used in this test.
        public Task<Product?> GetProductByIdAsync(int id)
        {
            return _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task<IEnumerable<Product>> GetProductsByTypeIdAsync(int typeId)
        {
            return NotUsed<Task<IEnumerable<Product>>>();
        }

        public Task AddProductAsync(Product product)
        {
            return NotUsed<Task>();
        }

        public Task DeleteProductByIdAsync(int id)
        {
            return NotUsed<Task>();
        }

        private static T NotUsed<T>()
        {
            throw new NotSupportedException("This method is not used in this test.");
        }
    }
}
