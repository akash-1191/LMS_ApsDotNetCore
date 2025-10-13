using System.Security.Claims;
using LMS.Data;
using LMS.Models.DTO;
using LMS.Models.DTOs;
using LMS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Instructor")]

    public class UnitController : ControllerBase
    {

        private readonly LmsDbContext _context;

        public UnitController(LmsDbContext context)
        {
            _context = context;
        }



        //  Edit Unit

        [HttpPut("updateUnit")]
        public async Task<IActionResult> UpdateUnit([FromBody] UpdateUnitDto dto)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null)
                return Unauthorized("UserId claim missing.");

            var userId = int.Parse(userIdClaim.Value);

            var unit = await _context.Units
                .Include(u => u.Course)
                .FirstOrDefaultAsync(u => u.UnitId == dto.UnitId);

            if (unit == null)
                return NotFound("Unit not found.");

            if (unit.Course.InstructorId != userId)
                return Unauthorized("You are not allowed to update this unit.");

            unit.Title = dto.Title;
            unit.Order = dto.Order;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Unit updated successfully." });
        }


        //  Delete Unit
        [HttpDelete("delete/{unitId}")]
        public async Task<IActionResult> DeleteUnit(int unitId)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null)
                return Unauthorized("UserId claim missing.");

            var userId = int.Parse(userIdClaim.Value);

            var unit = await _context.Units
                .Include(u => u.Course)
                .FirstOrDefaultAsync(u => u.UnitId == unitId);

            if (unit == null)
                return NotFound("Unit not found.");

            if (unit.Course.InstructorId != userId)
                return Unauthorized("You are not authorized to delete this unit.");

            _context.Units.Remove(unit);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Unit deleted successfully." });
        }

        //update Quize content
        [HttpPut("update-quiz/{quizId}")]
        public async Task<IActionResult> UpdateQuiz(int quizId, [FromBody] QuizUpdateDto updatedQuiz)
        {
            var existingQuiz = await _context.Quizzes.FindAsync(quizId);
            if (existingQuiz == null)
                return NotFound("Quiz not found.");

            existingQuiz.Title = updatedQuiz.Title;
            existingQuiz.Duration = updatedQuiz.Duration;
            existingQuiz.CourseId = updatedQuiz.CourseId;

            _context.Quizzes.Update(existingQuiz);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Quiz updated successfully." });
        }


        [HttpDelete("DeleteQuestion/{questionId}")]
        public async Task<IActionResult> DeleteQuestion(int questionId)
        {
            var question = await _context.Questions.FindAsync(questionId);
            if (question == null)
            {
                return NotFound(new { message = "Question not found." });
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Question deleted successfully!" });
        }




        //delete content 

        [HttpDelete("delete-content/{contentId}")]
        public async Task<IActionResult> DeleteContent(int contentId)
        {
            var content = await _context.UnitContents.FindAsync(contentId);
            if (content == null)
                return NotFound(new { message = "Content not found" });

            if (!string.IsNullOrEmpty(content.FilePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "course_video", content.FilePath);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.UnitContents.Remove(content);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Content deleted successfully" });
        }




        [HttpPut("Update_course/{courseId}")]
        public async Task<IActionResult> UpdateCourse(int courseId, [FromForm] CourseCreateDto dto)
        {
            var userId = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            int instructorId = int.Parse(userId);

            try
            {
                var instructor = await _context.Users.FindAsync(instructorId);
                if (instructor == null)
                    return NotFound(new { message = "Instructor not found." });

                if (!instructor.IsProfileComplete)
                    return BadRequest(new { message = "Your profile is incomplete. Please complete your profile before updating a course." });

                var course = await _context.Courses.FindAsync(courseId);
                if (course == null)
                    return NotFound(new { message = "Course not found." });

                if (course.InstructorId != instructorId)
                    return Forbid("You are not authorized to update this course.");

                string thumbnailUrl = course.ThumbnailUrl;

                if (dto.ThumbnailUrl != null && dto.ThumbnailUrl.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(dto.ThumbnailUrl.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                        return BadRequest(new { message = "Invalid file type. Only JPG, JPEG, PNG are allowed." });

                    if (dto.ThumbnailUrl.Length > 5 * 1024 * 1024)
                        return BadRequest(new { message = "Thumbnail image size cannot exceed 5MB." });

                    if (!string.IsNullOrEmpty(course.ThumbnailUrl))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", course.ThumbnailUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "thumbnail");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.ThumbnailUrl.CopyToAsync(stream);
                    }

                    thumbnailUrl = $"/thumbnail/{fileName}";
                }   

                course.Title = dto.Title ?? course.Title;
                course.Description = dto.Description ?? course.Description;
                course.ThumbnailUrl = thumbnailUrl;
                course.ApprovalStatus = "Pending";

                _context.Courses.Update(course);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Course updated successfully!",
                    data = new
                    {
                        course.CourseId,
                        course.Title,
                        course.Description,
                        course.ThumbnailUrl,
                        course.ApprovalStatus
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpDelete("Delete_course/{courseId}")]
        public async Task<IActionResult> DeleteCourse(int courseId)
        {
            var userId = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            int instructorId = int.Parse(userId);

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null || course.InstructorId != instructorId)
                return NotFound("Course not found or you are not authorized.");

            try
            {
                if (!string.IsNullOrEmpty(course.ThumbnailUrl))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", course.ThumbnailUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                var units = _context.Units.Where(u => u.CourseId == courseId).ToList();
                _context.Units.RemoveRange(units);

                var quizzes = _context.Quizzes.Where(q => q.CourseId == courseId).ToList();
                _context.Quizzes.RemoveRange(quizzes);

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Course deleted successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

