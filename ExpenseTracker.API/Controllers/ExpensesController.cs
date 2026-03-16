using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ICategoryRepository _catRepo;

        public ExpensesController(
            IExpenseRepository repo,
            IUserRepository userRepo,
            ICategoryRepository catRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
            _catRepo = catRepo;
        }

        // ── GET /api/expenses ─────────────────────────────────────
        /// <summary>Get all expenses across all users</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var expenses = await _repo.GetAllAsync();
            return Ok(expenses.Select(MapToResponse));
        }

        // ── GET /api/expenses/{id} ────────────────────────────────
        /// <summary>Get a single expense by ID</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ExpenseResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var expense = await _repo.GetByIdAsync(id);
            return expense is null ? NotFound(new { message = $"Expense {id} not found." })
                                   : Ok(MapToResponse(expense));
        }

        // ── GET /api/expenses/user/{userId} ───────────────────────
        /// <summary>Get all expenses for a specific user</summary>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return NotFound(new { message = $"User {userId} not found." });

            var expenses = await _repo.GetByUserIdAsync(userId);
            return Ok(expenses.Select(MapToResponse));
        }

        // ── GET /api/expenses/user/{userId}/category/{categoryId} ─
        /// <summary>Get expenses for a user filtered by category</summary>
        [HttpGet("user/{userId:int}/category/{categoryId:int}")]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByUserAndCategory(int userId, int categoryId)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return NotFound(new { message = $"User {userId} not found." });

            if (!await _catRepo.ExistsAsync(categoryId))
                return NotFound(new { message = $"Category {categoryId} not found." });

            var expenses = await _repo.GetByUserIdAndCategoryAsync(userId, categoryId);
            return Ok(expenses.Select(MapToResponse));
        }

        // ── GET /api/expenses/user/{userId}/range ─────────────────
        /// <summary>
        /// Get expenses for a user within a date range.
        /// Query params: from (yyyy-MM-dd), to (yyyy-MM-dd)
        /// </summary>
        [HttpGet("user/{userId:int}/range")]
        [ProducesResponseType(typeof(IEnumerable<ExpenseResponseDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByDateRange(
            int userId,
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return NotFound(new { message = $"User {userId} not found." });

            if (from > to)
                return BadRequest(new { message = "'from' must be earlier than or equal to 'to'." });

            var expenses = await _repo.GetByDateRangeAsync(userId, from, to);
            return Ok(expenses.Select(MapToResponse));
        }

        // ── GET /api/expenses/user/{userId}/summary ───────────────
        /// <summary>Get total spending summary for a user</summary>
        [HttpGet("user/{userId:int}/summary")]
        [ProducesResponseType(typeof(ExpenseSummaryDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSummary(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user is null)
                return NotFound(new { message = $"User {userId} not found." });

            var total = await _repo.GetTotalByUserIdAsync(userId);
            var count = (await _repo.GetByUserIdAsync(userId)).Count();

            return Ok(new ExpenseSummaryDto(userId, user.Username, total, count));
        }

        // ── GET /api/expenses/user/{userId}/summary/category/{catId}
        /// <summary>Get total spending for a user in a specific category</summary>
        [HttpGet("user/{userId:int}/summary/category/{categoryId:int}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSummaryByCategory(int userId, int categoryId)
        {
            if (!await _userRepo.ExistsAsync(userId))
                return NotFound(new { message = $"User {userId} not found." });

            var cat = await _catRepo.GetByIdAsync(categoryId);
            if (cat is null)
                return NotFound(new { message = $"Category {categoryId} not found." });

            var total = await _repo.GetTotalByUserIdAndCategoryAsync(userId, categoryId);
            return Ok(new { userId, categoryId, categoryName = cat.Name, totalAmount = total });
        }

        // ── POST /api/expenses ────────────────────────────────────
        /// <summary>Log a new expense</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ExpenseResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Create([FromBody] ExpenseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _userRepo.ExistsAsync(dto.UserId))
                return NotFound(new { message = $"User {dto.UserId} not found." });

            if (!await _catRepo.ExistsAsync(dto.CategoryId))
                return NotFound(new { message = $"Category {dto.CategoryId} not found." });

            var expense = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                ExpenseDate = dto.ExpenseDate,
                Notes = dto.Notes,
                UserId = dto.UserId,
                CategoryId = dto.CategoryId
            };

            var created = await _repo.CreateAsync(expense);
            var full = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(full!));
        }

        // ── PUT /api/expenses/{id} ────────────────────────────────
        /// <summary>Update an existing expense</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ExpenseResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _repo.ExistsAsync(id))
                return NotFound(new { message = $"Expense {id} not found." });

            if (!await _catRepo.ExistsAsync(dto.CategoryId))
                return NotFound(new { message = $"Category {dto.CategoryId} not found." });

            var updated = await _repo.UpdateAsync(id, new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                ExpenseDate = dto.ExpenseDate,
                Notes = dto.Notes,
                CategoryId = dto.CategoryId
            });

            var full = await _repo.GetByIdAsync(updated!.Id);
            return Ok(MapToResponse(full!));
        }

        // ── DELETE /api/expenses/{id} ─────────────────────────────
        /// <summary>Delete an expense</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? NoContent()
                           : NotFound(new { message = $"Expense {id} not found." });
        }

        // ── Helper ────────────────────────────────────────────────
        private static ExpenseResponseDto MapToResponse(Expense e) => new(
            e.Id,
            e.Title,
            e.Amount,
            e.ExpenseDate,
            e.Notes,
            e.CreatedAt,
            e.UserId,
            e.User?.Username ?? "—",
            e.CategoryId,
            e.Category?.Name ?? "—",
            e.Category?.Color ?? "#ccc"
        );
    }
}
