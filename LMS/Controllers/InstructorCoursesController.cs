using System.Security.Claims;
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
    [Authorize(Roles = "Instructor,Admin")]
    public class InstructorCoursesController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public InstructorCoursesController(LmsDbContext context)
        {
            _context = context;
            this._context = context;
        }

        [HttpGet("instructor-my-courses")]
        public async Task<IActionResult> GetCoursesByInstructor()
        {
            var instructorId = int.Parse(User.FindFirst("UserId").Value);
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


        [HttpGet("instructor-my-courses/{courseId}")]
        public async Task<IActionResult> GetInstructorCourseById(int courseId)
        {
            //var instructorId = int.Parse(User.FindFirst("UserId").Value);

            var course = await _context.Courses
                .Where(c => c.CourseId == courseId )
                .Include(c => c.Units)
                    .ThenInclude(u => u.Contents)
                .Include(c => c.Quizzes)
                    .ThenInclude(q => q.Questions)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound(new { message = "Course not found or access denied." });

            var courseDto = new CourseDetailDto
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                ThumbnailUrl = course.ThumbnailUrl,
                CreatedDate = course.CreatedDate,
                ApprovalStatus = course.ApprovalStatus,
                RejectionReason=course.RejectionReason,
                Units = course.Units.Select(u => new CourseDetailDto.UnitDto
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
                Quizzes = course.Quizzes.Select(q => new CourseDetailDto.QuizDto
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
            };

            return Ok(courseDto);
        }

    }
}
