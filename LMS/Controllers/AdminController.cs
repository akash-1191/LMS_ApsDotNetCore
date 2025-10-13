using LMS.Models.DTO;
using LMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // Get all pending instructors
        [HttpGet("pending-instructors")]
        public async Task<IActionResult> GetPendingInstructors()
        {
            var instructors = await _adminService.GetPendingInstructorsAsync();
            return Ok(instructors);
        }

        // Approve instructor
        [HttpPut("approve-instructor/{id}")]
        public async Task<IActionResult> ApproveInstructor(int id)
        {
            var result = await _adminService.ApproveInstructorAsync(id);
            if (!result) return NotFound("Instructor not found");

            return Ok(new { message = "Instructor approved successfully" });
        }

        // Reject instructor with reason
        [HttpPut("reject-instructor/{id}")]
        public async Task<IActionResult> RejectInstructor(int id, [FromBody] RejectInstructorDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Reason))
            {
                return BadRequest("Reason is required.");
            }

            var result = await _adminService.RejectInstructorAsync(id, dto.Reason);

            if (!result)
            {
                return NotFound("Instructor not found");
            }

            return Ok(new { message = "Instructor rejected successfully" });
        }

        //get all instructor
        [HttpGet("all-instructors")]
        public async Task<IActionResult> GetAllInstructors()
        {
            var instructors = await _adminService.GetAllInstructorsAsync();
            return Ok(instructors);
        }

        // Activate user
        [HttpPut("activate-user/{id}")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var result = await _adminService.SetUserActiveStatusAsync(id, true);
            if (!result) return NotFound("User not found");

            return Ok( new { message = "User account activated successfully" });
        }

        // Deactivate user
        [HttpPut("deactivate-user/{id}")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var result = await _adminService.SetUserActiveStatusAsync(id, false);
            if (!result) return NotFound("User not found");

            return Ok(new { message = "User account deactivated successfully" });
        }

        
        [HttpGet("all-learners")]
        public async Task<IActionResult> GetAllLearners()
        {
            var learners = await _adminService.GetAllLearnersAsync();
            return Ok(learners);
        }
    }
}
