using Bookify.Core.DTOs.Auth;
using Bookify.Data;
using Microsoft.AspNetCore.Mvc;

namespace Bookify.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

     
        [HttpGet]
        public ActionResult<IEnumerable<UserDto>> GetAllUsers()
        {
            var users = _context.Users.Select(u => new UserDto
            {
                UserId = u.Id,
                FullName = u.UserName,
                Email = u.Email
            }).ToList();

            return Ok(users);
        }

 
        [HttpGet("{id}")]
        public ActionResult<UserDto> GetUserById(int id)
        {
            var user = _context.Users.Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    UserId = u.Id,
                    FullName = u.UserName,
                    Email = u.Email
                }).FirstOrDefault();

            if (user == null)
                return NotFound();

            return Ok(user);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            user.UserName = dto.Name;
            user.Email = dto.Email;

            _context.SaveChanges();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
