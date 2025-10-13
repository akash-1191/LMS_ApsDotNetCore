using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    [Route("api/")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class QuizController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public QuizController(LmsDbContext context)
        {
            _context = context;
        }

        //[HttpGet("Quizzesby-course/{courseId}")]
        //public async Task<IActionResult> GetQuizzesByCourse(int courseId)
        //{
        //    try
        //    {
        //        var quizzes = await _context.Quizzes
        //            .Include(q => q.Unit)
        //            .Where(q => q.Unit.CourseId == courseId)
        //            .Select(q => new
        //            {
        //                q.QuizId,
        //                q.UnitId,
        //                q.Title
        //            })
        //            .ToListAsync();

        //        // Even if no quizzes, return 200 with message or empty list
        //        if (quizzes == null || !quizzes.Any())
        //        {
        //            return Ok(new
        //            {
        //                message = "No quizzes found for this course.",
        //                quizzes = new List<object>()
        //            });
        //        }

        //        return Ok(quizzes);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An error occurred while fetching quizzes.", error = ex.Message });
        //    }
        //}
    }
}

