using LMS.Data;
using LMS.Models.DTO;
using LMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Learner")]
    public class ProgressController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public ProgressController(LmsDbContext context)
        {
            _context = context;
        }

        //  Create or update progress when user starts a unit
        [HttpPost("start")]
        public async Task<IActionResult> StartUnit([FromBody] StartUnitDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            // Check if progress already exists
            var existing = await _context.UserUnitProgress
                .FirstOrDefaultAsync(p => p.UserId == userId && p.CourseId == dto.CourseId && p.UnitId == dto.UnitId);

            if (existing == null)
            {
                var progress = new UserUnitProgress
                {
                    UserId = userId,
                    CourseId = dto.CourseId,
                    UnitId = dto.UnitId,
                    IsCompleted = false,
                    CompletedDate = DateTime.MinValue
                };

                _context.UserUnitProgress.Add(progress);
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Progress initialized or already exists" });
        }

        // Mark a unit as completed
        [HttpPost("complete")]
        public async Task<IActionResult> CompleteUnit([FromBody] CompleteUnitDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var progress = await _context.UserUnitProgress
                .FirstOrDefaultAsync(p => p.UserId == userId && p.CourseId == dto.CourseId && p.UnitId == dto.UnitId);

            if (progress == null)
            {
                return NotFound(new { message = "Progress record not found. Start the unit first." });
            }

            progress.IsCompleted = true;
            progress.CompletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Unit marked as completed." });
        }

        //[HttpGet("course-progress/{courseId}")]
        //public async Task<IActionResult> GetCourseProgress(int courseId)
        //{
        //    var userId = int.Parse(User.FindFirst("UserId").Value);

        //    var totalUnits = await _context.Units.CountAsync(u => u.CourseId == courseId);
        //    if (totalUnits == 0)
        //        return Ok(new { progressPercent = 0, message = "No units found for this course" });

        //    var completedUnits = await _context.UserUnitProgress
        //        .CountAsync(p => p.CourseId == courseId && p.UserId == userId && p.IsCompleted);

        //    var progressPercent = (completedUnits * 100) / totalUnits;

        //    return Ok(new
        //    {
        //        totalUnits,
        //        completedUnits,
        //        progressPercent
        //    });
        //}

        [HttpGet("course-progress/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(int courseId)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            // Get all units for the course
            var units = await _context.Units
                .Where(u => u.CourseId == courseId)
                .Select(u => new { u.UnitId, u.Title })
                .ToListAsync();

            if (!units.Any())
                return Ok(new { progressPercent = 0, message = "No units found for this course" });

            // Get user's completed units
            var completedUnits = await _context.UserUnitProgress
                .Where(p => p.CourseId == courseId && p.UserId == userId)
                .ToListAsync();

            var unitProgressList = units.Select(u => new
            {
                unitId = u.UnitId,
                title = u.Title,
                isCompleted = completedUnits.Any(c => c.UnitId == u.UnitId && c.IsCompleted),
                progressPercent = completedUnits.Any(c => c.UnitId == u.UnitId && c.IsCompleted) ? 100 : 0
            }).ToList();

            var totalUnits = units.Count;
            var completedCount = unitProgressList.Count(u => u.isCompleted);
            var overallPercent = (completedCount * 100) / totalUnits;

            return Ok(new
            {
                totalUnits,
                completedUnits = completedCount,
                progressPercent = overallPercent,
                unitProgress = unitProgressList
            });
        }

    }
}
