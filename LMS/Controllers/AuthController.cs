using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LMS.Models.DTO;
using LMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [Route("api/")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _userService.RegisterAsync(dto);
            if (result.Contains("already"))
                return BadRequest(result);
            return Ok(result);
        }

        //update profile 

        //[HttpPut("update-profile/{userId}")]
        //public async Task<IActionResult> UpdateProfile(int userId, [FromForm] UpdateProfileDto dto)
        //{
        //    await _userService.UpdateProfileAsync(userId, dto);
        //    return Ok("Profile updated successfully!");
        //}
        //update profile 
        [HttpPut("update-profile/{userId}")]
        public async Task<IActionResult> UpdateProfile(int userId, [FromForm] UpdateProfileDto dto)
        {
            await _userService.UpdateProfileInfoAsync(userId, dto);
            return Ok("Profile info updated successfully!");
        }

        //  Update only profile picture
        [HttpPut("update-profile-pic/{userId}")]
        public async Task<IActionResult> UpdateProfilePic(int userId, [FromForm] UpdateProfilePicDto dto)
        {
            await _userService.UpdateProfilePicAsync(userId, dto);
            return Ok("Profile picture updated successfully!");
        }


        //login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var token = await _userService.LoginAsync(dto);

                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Login Error: " + ex.Message);
                return BadRequest(new { Message = ex.Message });
            }
        }

        //user Profile data

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);

                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var profile = await _userService.GetUserProfileAsync(email);
                return Ok(profile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }

}

