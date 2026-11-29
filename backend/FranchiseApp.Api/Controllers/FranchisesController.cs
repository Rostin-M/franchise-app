using FranchiseApp.Api.Data;
using FranchiseApp.Api.Dtos;
using FranchiseApp.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FranchiseApp.Api.Controllers
{
    [ApiController]
    [Route("api/franchises")]
    public class FranchisesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public FranchisesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<Franchise>>> GetAll()
        {
            return await _db.Franchises.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Franchise>> Create(CreateFranchiseRequest request)
        {
            var name = request.Name.Trim();

            if (await _db.Franchises.AnyAsync(f => f.Name == name))
            {
                return Conflict(new { errors = new { Name = new[] { "This name already exists." } } });
            }

            var franchise = new Franchise { Name = name };
            _db.Franchises.Add(franchise);
            await _db.SaveChangesAsync();
            return Created($"/api/franchises/{franchise.Id}", franchise);
        }
    }
}