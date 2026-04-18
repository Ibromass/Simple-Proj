using Microsoft.AspNetCore.Mvc;
using Simple_Proj.Entities;
using Simple_Proj.Interface.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Simple_Proj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _userService.GetUserAsync(id);
            return user != null ? Ok(user) : NotFound();
        }

        // POST: api/users
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var createdUser = await _userService.RegisterUserAsync(user);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }
    }
}
