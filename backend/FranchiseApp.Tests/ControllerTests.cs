using FranchiseApp.Api.Controllers;
using FranchiseApp.Api.Data;
using FranchiseApp.Api.Dtos;
using FranchiseApp.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FranchiseApp.Tests
{
    public class ControllerTests
    {
        // Each test uses its own empty database in memory, not SQL Server
        private static AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateFranchise_WithDuplicateName_ReturnsConflict()
        {
            using var db = CreateDb();
            var controller = new FranchisesController(db);
            await controller.Create(new CreateFranchiseRequest { Name = "Coffee House" });

            var response = await controller.Create(new CreateFranchiseRequest { Name = "Coffee House" });

            Assert.IsType<ConflictObjectResult>(response.Result);
        }

        [Fact]
        public async Task CreateProduct_InMissingBranch_ReturnsNotFound()
        {
            using var db = CreateDb();
            var controller = new ProductsController(db);

            var response = await controller.Create(99, new CreateProductRequest { Name = "Coffee", Stock = 5 });

            Assert.IsType<NotFoundObjectResult>(response.Result);
        }

        [Fact]
        public async Task UpdateStock_WithExistingProduct_SavesNewStock()
        {
            using var db = CreateDb();
            var product = new Product { BranchId = 1, Name = "Coffee", Stock = 10 };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            var controller = new ProductsController(db);

            await controller.UpdateStock(product.Id, new UpdateStockRequest { Stock = 4 });

            var saved = await db.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
            Assert.Equal(4, saved.Stock);
        }
    }
}
