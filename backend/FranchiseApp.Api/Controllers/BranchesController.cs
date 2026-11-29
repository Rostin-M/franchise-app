using FranchiseApp.Api.Data;
using FranchiseApp.Api.Dtos;
using FranchiseApp.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FranchiseApp.Api.Controllers
{
    [ApiController]
    [Route("api/franchises/{franchiseId}/branches")]
    public class BranchesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BranchesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<Branch>>> GetAll(int franchiseId)
        {

            if (!await _db.Franchises.AnyAsync(f => f.Id == franchiseId))
            {
                return NotFound();
            }

            var branches = await _db.Branches
                .Where(b => b.FranchiseId == franchiseId)
                .ToListAsync();
            return branches;
        }

        [HttpPost]
        public async Task<ActionResult<Branch>> Create(int franchiseId, CreateBranchRequest request)
        {
            if (!await _db.Franchises.AnyAsync(f => f.Id == franchiseId))
            {
                return NotFound();
            }

            var branch = new Branch
            {
                FranchiseId = franchiseId,
                Name = request.Name.Trim()
            };
            _db.Branches.Add(branch);
            await _db.SaveChangesAsync();
            return Created($"/api/franchises/{franchiseId}/branches/{branch.Id}", branch);
        }
    }
}