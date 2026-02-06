using Authentication.Models;
using Authentication.Models.DTOs;
using Authentication.Services.IAuthService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuth auth;
        public AuthController(IAuth auth)
        {
            this.auth = auth;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterRequestDto registerRequestDto)
        {
            var user = await auth.Register(registerRequestDto);


            if (user != null)
            {
                return StatusCode(201,user);
            }

            return StatusCode(400, user);
        }

        [HttpPost("assignrole")]
        public async Task<ActionResult> Login(string UserName, string RoleName)
        {
            var user = await auth.AssignRole(UserName,RoleName);
            
            if (user != null)
            {
                return StatusCode(201, user);
            }

            return StatusCode(400, user);
        }
    }
}
