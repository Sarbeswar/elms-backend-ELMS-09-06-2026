using ELMS.Application.Features.Authentication;
using ELMS.Application.Interfaces.Repositories;
using ELMS.Application.Interfaces.Security;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto.Generators;

namespace ELMS.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService
        _jwtTokenService;

        private readonly IUserRepository
            _userRepository;
        public AuthController(
         IJwtTokenService jwtTokenService,
         IUserRepository userRepository)
        {
            _jwtTokenService = jwtTokenService;

            _userRepository = userRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDto request)
        {
            var user =
                await _userRepository
                    .GetByEmailAsync(
                        request.Email);

            if (user == null)
                return Unauthorized();

            var valid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!valid)
                return Unauthorized();

            var token =
                _jwtTokenService
                    .GetJwtToken(user);

            return Ok(new
            {
                token
            });
        }
    }

}

