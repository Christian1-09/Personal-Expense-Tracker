using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Tags("👤 Users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo) => _repo = repo;

        // ── GET /api/users ────────────────────────────────────────
        /// <summary>Get all users</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repo.GetAllAsync();
            var response = users.Select(MapToResponse);
            return Ok(response);
        }

        // ── GET /api/users/{id} ───────────────────────────────────
        /// <summary>Get a user by ID</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user is null ? NotFound(new { message = $"User {id} not found." })
                                : Ok(MapToResponse(user));
        }

        // ── GET /api/users/username/{username} ────────────────────
        /// <summary>Get a user by username</summary>
        [HttpGet("username/{username}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByUsername(string username)
        {
            var user = await _repo.GetByUsernameAsync(username);
            return user is null ? NotFound(new { message = $"Username '{username}' not found." })
                                : Ok(MapToResponse(user));
        }

        // ── POST /api/users ───────────────────────────────────────
        /// <summary>Create a new user</summary>
        [HttpPost]
        [ProducesResponseType(typeof(UserResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _repo.UsernameExistsAsync(dto.Username))
                return Conflict(new { message = $"Username '{dto.Username}' is already taken." });

            if (await _repo.EmailExistsAsync(dto.Email))
                return Conflict(new { message = $"Email '{dto.Email}' is already registered." });

            var user = new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Email = dto.Email
            };

            var created = await _repo.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(created));
        }

        // ── PUT /api/users/{id} ───────────────────────────────────
        /// <summary>Update an existing user</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new { message = $"User {id} not found." });

            // Check conflicts only if values changed
            if (!existing.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)
                && await _repo.UsernameExistsAsync(dto.Username))
                return Conflict(new { message = $"Username '{dto.Username}' is already taken." });

            if (!existing.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)
                && await _repo.EmailExistsAsync(dto.Email))
                return Conflict(new { message = $"Email '{dto.Email}' is already registered." });

            var updated = await _repo.UpdateAsync(id, new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Email = dto.Email
            });

            return Ok(MapToResponse(updated!));
        }

        // ── DELETE /api/users/{id} ────────────────────────────────
        /// <summary>Delete a user and all their data</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? NoContent()
                           : NotFound(new { message = $"User {id} not found." });
        }

        // ── Helper ────────────────────────────────────────────────
        private static UserResponseDto MapToResponse(User u) => new(
            u.Id,
            u.FullName,
            u.Username,
            u.Email,
            u.CreatedAt,
            u.Expenses.Count,
            u.Categories.Count
        );
    }
}
