using FranchiseApp.Api.Data;
using FranchiseApp.Api.Dtos;
using FranchiseApp.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FranchiseApp.Api.Controllers
{
    [ApiController]
    [Route("api")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("branches/{branchId}/products")]
        public async Task<ActionResult<List<Product>>> GetAll(int branchId)
        {
            if (!await _db.Branches.AnyAsync(b => b.Id == branchId))
            {
                return NotFound($"Branch with ID {branchId} not found.");
            }

            return await _db.Products.Where(p => p.BranchId == branchId).ToListAsync();
        }

        [HttpPost("branches/{branchId}/products")]
        public async Task<ActionResult<Product>> Create(int branchId, CreateProductRequest request)
        {
            if (!await _db.Branches.AnyAsync(b => b.Id == branchId))
            {
                return NotFound($"Branch with ID {branchId} not found.");
            }

            var product = new Product
            {
                BranchId = branchId,
                Name = request.Name.Trim(),
                Stock = request.Stock!.Value
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return Created($"/api/branches/{branchId}/products/{product.Id}", product);
        }

        [HttpPatch("products/{productId}/stock")]
        public async Task<ActionResult<Product>> UpdateStock(int productId, UpdateStockRequest request)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound($"Product with ID {productId} not found.");
            }

            product.Stock = request.Stock!.Value;
            await _db.SaveChangesAsync();
            return product;
        }
            

    }
}