using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PerfectEmployeeCRUDDotnet.Models;
using PerfectEmployeeCRUDDotnet.Models.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PerfectEmployeeCRUDDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IConfiguration configuration, ILogger<AuthController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        #region Authentication Endpoints

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login process started for user: {Username}", request.Username);

            try
            {
                string role = string.Empty;

                // Credentials updated as per user request
                if (request.Username == "Admin" && request.Password == "admin123")
                {
                    role = "Admin";
                }
                else if (request.Username == "User" && request.Password == "user123")
                {
                    role = "User";
                }

                if (!string.IsNullOrEmpty(role))
                {
                    var token = GenerateJwtToken(request.Username, role);
                    var response = ApiResponse<object>.Success(
                        new { Token = token, Role = role }, 
                        $"Login successful. Your current role is {role}");
                    
                    _logger.LogInformation("Login process completed successfully for user: {Username}", request.Username);
                    return Ok(response);
                }

                _logger.LogWarning("Login failed for user: {Username} - Invalid credentials", request.Username);
                return Unauthorized(ApiResponse<string>.Error(AppStatusCode.Unauthorized, "Invalid credentials"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the login process for user: {Username}", request.Username);
                return StatusCode(500, ApiResponse<string>.Error(AppStatusCode.InternalServerError, "Internal server error during login"));
            }
        }

        #endregion

        #region Private Helper Methods

        private string GenerateJwtToken(string username, string role)
        {
            _logger.LogInformation("Generating JWT token for user: {Username}", username);

            var jwtSettings = _configuration.GetSection("Jwt");
            var keyStr = jwtSettings["Key"] ?? "super_secret_key_that_is_long_enough_to_be_secure_256_bit";
            var key = Encoding.ASCII.GetBytes(keyStr);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            
            _logger.LogInformation("JWT token successfully generated for user: {Username}", username);
            return tokenHandler.WriteToken(token);
        }

        #endregion
    }
}
