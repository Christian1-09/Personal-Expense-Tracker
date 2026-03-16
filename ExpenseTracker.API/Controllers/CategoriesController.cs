using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _repo;
        private readonly IUserRepository _userRepo;

        public CategoriesController(ICategoryRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        // ── GET /api/categories ───────────────────────────────────
        /// <summary>Get all categories</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoryResponseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var cats = await _repo.GetAllAsync();
            return Ok(cats.Select(MapToResponse));
        }

        // ── GET /api/categories/{id} ──────────────────────────────
        /// <summary>Get a single category by ID</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CategoryResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var cat = await _repo.GetByIdAsync(id);
            return cat is null ? NotFound(new { message = $"Category {id} not found." })
                               : Ok(MapToResponse(cat));
        }

        // ── GET /api/categories/user/{userId} ─────────────────────
        /// <summary>Get all categories belonging to a user</summary>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(IEnumerable<CategoryResponseDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return NotFound(new { message = $"User {userId} not found." });

            var cats = await _repo.GetByUserIdAsync(userId);
            return Ok(cats.Select(MapToResponse));
        }

        // ── POST /api/categories ──────────────────────────────────
        /// <summary>Create a new category for a user</summary>
        [HttpPost]
        [ProducesResponseType(typeof(CategoryResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _userRepo.ExistsAsync(dto.UserId))
                return NotFound(new { message = $"User {dto.UserId} not found." });

            if (await _repo.NameExistsForUserAsync(dto.Name, dto.UserId))
                return Conflict(new { message = $"Category '{dto.Name}' already exists for this user." });

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Color = dto.Color,
                Icon = dto.Icon,
                UserId = dto.UserId
            };

            var created = await _repo.CreateAsync(category);

            // Reload with navigation
            var full = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(full!));
        }

        // ── PUT /api/categories/{id} ──────────────────────────────
        /// <summary>Update a category</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoryResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new { message = $"Category {id} not found." });

            var updated = await _repo.UpdateAsync(id, new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Color = dto.Color,
                Icon = dto.Icon
            });

            var full = await _repo.GetByIdAsync(updated!.Id);
            return Ok(MapToResponse(full!));
        }

        // ── DELETE /api/categories/{id} ───────────────────────────
        /// <summary>Delete a category (only if it has no expenses)</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _repo.GetByIdAsync(id);
            if (cat is null)
                return NotFound(new { message = $"Category {id} not found." });

            if (cat.Expenses.Count > 0)
                return BadRequest(new { message = $"Cannot delete category '{cat.Name}' — it has {cat.Expenses.Count} linked expense(s). Reassign them first." });

            await _repo.DeleteAsync(id);
            return NoContent();
        }

        // ── Helper ────────────────────────────────────────────────
        private static CategoryResponseDto MapToResponse(Category c) => new(
            c.Id,
            c.Name,
            c.Description,
            c.Color,
            c.Icon,
            c.UserId,
            c.User?.Username ?? "—",
            c.Expenses.Count
        );

    }
}
