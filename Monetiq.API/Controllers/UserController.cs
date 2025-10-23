using Microsoft.AspNetCore.Mvc;
using Monetiq.Domain.Entities;
using Monetiq.Application.Services;

namespace Monetiq.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;

        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserEntity model)
        {
            await _service.RegisterAsync(model);
            return Ok("Usuário registrado com sucesso");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var token = await _service.LoginAsync(model.Email, model.Password);
            if (token == null)
                return Unauthorized("Credenciais inválidas");

            return Ok(new { Token = token });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            return Ok(users);
        }
    }

    public class LoginModel
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}