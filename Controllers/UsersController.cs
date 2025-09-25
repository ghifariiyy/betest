using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WarehouseAPI.Data;
using WarehouseAPI.Dtos;
using WarehouseAPI.Models;
using BCrypt.Net;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.SignalR;
using WarehouseAPI.Hubs;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly WarehouseContext _context;
        private readonly ILogger<UsersController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<UserStatusHub> _hubContext;

        public UsersController(WarehouseContext context, ILogger<UsersController> logger, IConfiguration configuration, IHubContext<UserStatusHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _hubContext = hubContext;
        }

        private async Task UpdateUserActivity(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.LastActive = DateTime.Now;
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("UserStatusChanged", userId, true);
            }
        }

        private int GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue("uid");
            if (int.TryParse(userIdString, out var userId))
            {
                return userId;
            }
            throw new SecurityTokenException("User ID ('uid') not found in token.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> GetAllUsers()
        {
            await UpdateUserActivity(GetCurrentUserId());
            var users = await _context.Users
                .OrderBy(u => u.FullName)
                .Select(u => new UserReadDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Username = u.Username,
                    Email = u.Email,
                    Phone = u.Phone,
                    LastActive = u.LastActive
                }).ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto createUserDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _context.Users.AnyAsync(u => u.Username == createUserDto.Username))
                return BadRequest(new { message = "Username already exists." });

            var user = new User
            {
                FullName = createUserDto.FullName,
                Username = createUserDto.Username,
                Email = createUserDto.Email,
                Phone = createUserDto.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userReadDto = new UserReadDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                LastActive = user.LastActive
            };
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, userReadDto);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<UserReadDto>> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var userDto = new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                LastActive = user.LastActive
            };
            return Ok(userDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto updateUserDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _context.Users.AnyAsync(u => u.Username == updateUserDto.Username && u.Id != id))
                return BadRequest(new { message = "Username already exists." });
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "User not found." });

            user.FullName = updateUserDto.FullName;
            user.Username = updateUserDto.Username;
            user.Email = updateUserDto.Email;
            user.Phone = updateUserDto.Phone;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id, [FromBody] UserDeleteDto deleteDto)
        {
            if (deleteDto.Confirmation != "confirm")
                return BadRequest(new { message = "Confirmation text is incorrect." });
            
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "User not found." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "User deleted successfully." });
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            var userId = GetCurrentUserId();
            await UpdateUserActivity(userId);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound(new { message = "User not found." });

            var userDto = new UserReadDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                LastActive = user.LastActive
            };
            return Ok(userDto);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UserProfileUpdateDto profileDto)
        {
            var userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound(new { message = "User not found." });

            user.FullName = profileDto.FullName;
            user.Email = profileDto.Email;
            user.Phone = profileDto.Phone;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully." });
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] UserPasswordChangeDto passwordDto)
        {
            var userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound(new { message = "User not found." });
            if (!BCrypt.Net.BCrypt.Verify(passwordDto.CurrentPassword, user.PasswordHash))
                return BadRequest(new { message = "Incorrect current password." });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordDto.NewPassword);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Password changed successfully." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var secretKey = _configuration["ReCaptcha:SecretKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                _logger.LogError("ReCaptcha SecretKey is not configured in appsettings.json.");
                return StatusCode(500, "Server configuration error.");
            }
            var isCaptchaValid = await IsRecaptchaValid(loginDto.RecaptchaToken, secretKey);
            if (!isCaptchaValid)
            {
                _logger.LogWarning("Login failed for {Username}: Invalid reCAPTCHA.", loginDto.Username);
                return BadRequest(new { message = "reCAPTCHA validation failed. Please try again." });
            }
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginDto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed for username: {Username}", loginDto.Username);
                return Unauthorized(new { message = "Invalid username or password." });
            }

            user.LastActive = DateTime.Now; 

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("UserStatusChanged", user.Id, true);

            _logger.LogInformation("User {Username} logged in successfully.", user.Username);
            string token = GenerateJwtToken(user);
            return Ok(new { 
                message = "Login successful.",
                token = token,
                user = new UserReadDto {
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName
                }
            });
        }

        private async Task<bool> IsRecaptchaValid(string token, string secretKey)
        {
            if (string.IsNullOrEmpty(token)) return false;
            try
            {
                using var client = new HttpClient();
                var response = await client.GetStringAsync($"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={token}");
                var jsonResponse = JObject.Parse(response);
                var successToken = jsonResponse["success"];
                if (successToken != null && successToken.Type == JTokenType.Boolean)
                {
                    return (bool)successToken;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during reCAPTCHA verification.");
                return false;
            }
        }
        
        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey))
                throw new ArgumentNullException("JWT configuration is missing in appsettings.json");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("uid", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}