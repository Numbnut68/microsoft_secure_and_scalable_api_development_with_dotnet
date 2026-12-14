using Microsoft.AspNetCore.Mvc;
using TechHive.UserManagementApi.Models;
using TechHive.UserManagementApi.Validation;

namespace TechHive.UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly List<User> Users = new();
        private static readonly object UsersLock = new();
        private static int nextId = 1;

        // GET: api/users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            lock (UsersLock)
            {
                return Ok(Users.ToArray());
            }
        }

        // GET: api/users/1
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "User ID must be greater than zero."
                });

            lock (UsersLock)
            {
                var user = Users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound(new
                    {
                        message = $"User with ID {id} was not found."
                    });

                return Ok(user);
            }
        }

        // POST: api/users
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            var validationError = UserValidator.Validate(user);

            if (validationError != null)
                return BadRequest(new { message = validationError });

            lock (UsersLock)
            {
                // Prevent duplicate email addresses
                if (Users.Any(u =>
                    string.Equals(
                        u.Email,
                        user.Email,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    return Conflict(new
                    {
                        message = "A user with this email already exists."
                    });
                }

                user.Id = nextId++;
                user.CreatedAt = DateTime.UtcNow;

                Users.Add(user);

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = user.Id },
                    user
                );
            }
        }

        // PUT: api/users/1
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "User ID must be greater than zero."
                });

            var validationError = UserValidator.Validate(updatedUser);

            if (validationError != null)
                return BadRequest(new { message = validationError });

            lock (UsersLock)
            {
                var user = Users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound(new
                    {
                        message = $"User with ID {id} was not found."
                    });

                // Prevent duplicate emails
                if (Users.Any(u =>
                    u.Id != id &&
                    string.Equals(
                        u.Email,
                        updatedUser.Email,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    return Conflict(new
                    {
                        message = "Email is already in use."
                    });
                }

                user.FirstName = updatedUser.FirstName;
                user.LastName = updatedUser.LastName;
                user.Email = updatedUser.Email;
                user.Department = updatedUser.Department;

                return Ok(user);
            }
        }

        // DELETE: api/users/1
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "User ID must be greater than zero."
                });

            lock (UsersLock)
            {
                var user = Users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound(new
                    {
                        message = $"User with ID {id} was not found."
                    });

                Users.Remove(user);

                return NoContent();
            }
        }
    }
}