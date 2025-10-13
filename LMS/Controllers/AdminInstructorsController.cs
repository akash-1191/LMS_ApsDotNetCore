using LMS.Data;
using LMS.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Route("api/")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminInstructorsController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public AdminInstructorsController(LmsDbContext context)
        {
            _context = context;
            this._context = context;
        }

        [HttpGet("all-instructors")]
        public async Task<IActionResult> GetAllInstructors()
        {
            var instructors = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Courses)
                 .Where(u => u.Role.RoleName == "Instructor" && u.ApprovalStatus == "Approved")
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.ProfilePic,
                    u.PhoneNumber,
                    u.Address,
                    u.CreatedDate,
                    u.IsProfileComplete,
                    u.ApprovalStatus,
                    TotalCourses = u.Courses.Count()
                })
                .ToListAsync();

            return Ok(instructors);
        }



        [HttpGet("admin/instructor-courses/{instructorId}")]
        public async Task<IActionResult> GetCoursesByInstructorAdmin(int instructorId)
        {
            var instructor = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == instructorId && u.Role.RoleName == "Instructor");

            if (instructor == null)
                return NotFound(new { message = "Instructor not found." });

            var courses = await _context.Courses
                .Where(c => c.InstructorId == instructorId)
                .Include(c => c.Units)
                    .ThenInclude(u => u.Contents)
                .Include(c => c.Quizzes)
                    .ThenInclude(q => q.Questions)
                .ToListAsync();

            var courseDtos = courses.Select(c => new CourseDetailDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                ThumbnailUrl = c.ThumbnailUrl,
                CreatedDate = c.CreatedDate,
                ApprovalStatus = c.ApprovalStatus,
                Units = c.Units.Select(u => new CourseDetailDto.UnitDto
                {
                    UnitId = u.UnitId,
                    Title = u.Title,
                    Order = u.Order,
                    Contents = u.Contents.Select(cont => new CourseDetailDto.ContentDto
                    {
                        ContentId = cont.ContentId,
                        FilePath = cont.FilePath,
                        Duration = cont.Duration
                    }).ToList()
                }).ToList(),
                Quizzes = c.Quizzes.Select(q => new CourseDetailDto.QuizDto
                {
                    QuizId = q.QuizId,
                    Title = q.Title,
                    Duration = q.Duration,
                    Questions = q.Questions.Select(ques => new CourseDetailDto.QuestionDto
                    {
                        QuestionId = ques.QuestionId,
                        Text = ques.Text,
                        Options = ques.Options,
                        CorrectAnswer = ques.CorrectAnswer
                    }).ToList()
                }).ToList()
            }).ToList();

            return Ok(courseDtos);
        }


        [HttpPut("course/approve/{courseId}")]
        public async Task<IActionResult> ApproveCourse(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return NotFound(new { message = "Course not found." });

            course.ApprovalStatus = "Approved";
            course.RejectionReason = null;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Course approved successfully." });
        }

     
        [HttpPut("course/reject/{courseId}")]
        public async Task<IActionResult> RejectCourse(int courseId, [FromBody] RejectCourseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Reason))
                return BadRequest(new { message = "Rejection reason is required." });

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return NotFound(new { message = "Course not found." });

            course.ApprovalStatus = "Rejected";
            course.RejectionReason = dto.Reason;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Course rejected successfully." });
        }
    }

}

