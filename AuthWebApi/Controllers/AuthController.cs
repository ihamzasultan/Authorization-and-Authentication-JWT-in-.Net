using AuthWebApi.Entities;
using AuthWebApi.Models;
using AuthWebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            this._authService = authService;
        }


        [HttpPost("register")]
        public async Task<ActionResult<User?>> Register(Userdto request)
        {
            var users = await _authService.RegisterAsync(request);

            if (users == null)
                return BadRequest("User already exists");

            return Ok(users);   
        }

        [HttpPost("login")]
        public async Task<ActionResult<String>> Login(Userdto request)
        {
           var jwtToken = await _authService.LoginAsync(request);

            if (jwtToken == null)
                return BadRequest("Invalid username or password");
            return Ok(jwtToken);
        }

        [HttpGet("auth_check")]
        [Authorize]
        public ActionResult authcheck()
        {
            return Ok();
        }

        [HttpGet("Admin_auth")]
        [Authorize(Roles ="Admin, Manager")]
        public ActionResult adminAuth()
        {
            return Ok();
        }
    }
}
