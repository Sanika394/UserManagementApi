using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserRepository _repository;

        public UsersController(UserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<List<User>> GetUsers()
        {
            return _repository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = _repository.GetById(id);
            if (user == null)
            {
                return NotFound(new { message = $"User not found." });
            }
            return Ok(user);
        }

        [HttpPost]
        public ActionResult CreateUser (User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            _repository.Add(user);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = _repository.Update(id, user);
            if (!updated)
            {
                return NotFound(new { message = "User not found." });
            }
            return Ok(new { message = "User updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var deleted = _repository.Delete(id);
            if (!deleted)
            {
                return NotFound(new { message = "User not found." });
            }
            return Ok(new { message = "User deleted successfully." });
        }
    }
}