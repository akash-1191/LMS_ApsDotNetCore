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
    [Authorize(Roles = "Learner,Instructor,Admin")]
    public class QuizAttemptController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public QuizAttemptController(LmsDbContext context)
        {
            _context = context;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitQuizAttempt([FromBody] QuizAttemptDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if user already attempted this quiz
            var existingAttempt = await _context.quizAttempts
                .FirstOrDefaultAsync(a => a.UserId == dto.UserId && a.CourseId == dto.CourseId && a.QuizId == dto.QuizId);

            if (existingAttempt != null)
            {
                return BadRequest(new { message = "You have already attempted this quiz. Re-attempt not allowed." });
            }

            var attempt = new QuizAttempt
            {
                UserId = dto.UserId,
                CourseId = dto.CourseId,
                QuizId = dto.QuizId,
                Score = dto.Score,
                TotalMarks = dto.TotalMarks,
                IsPassed = dto.IsPassed,
                AttemptDate = DateTime.UtcNow,
                IsAttempted = true
            };

            _context.quizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Quiz submitted successfully!", attemptId = attempt.AttemptId });
        }

        [HttpGet("check")]
        public async Task<IActionResult> CheckIfAttempted(int userId, int courseId, int quizId)
        {
            var existing = await _context.quizAttempts
                .FirstOrDefaultAsync(a => a.UserId == userId && a.CourseId == courseId && a.QuizId == quizId);

            if (existing != null)
                return Ok(new { alreadyAttempted = true });
            else
                return Ok(new { alreadyAttempted = false });
        }

        //  GET: Get all attempts by user
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserAttempts(int userId)
        {
            var attempts = await _context.quizAttempts
        .Where(a => a.UserId == userId)
        .Include(a => a.Quiz)
        .Include(a => a.User) 
        .Include(a=>a.Course)
        .Select(a => new QuizAttemptResponseDto
        {
            AttemptId = a.AttemptId,
            UserId = a.UserId,
            CourseId = a.CourseId,
            QuizId = a.QuizId,
            Score = a.Score,
            TotalMarks = a.TotalMarks,
            IsPassed = a.IsPassed,
            AttemptDate = a.AttemptDate,
            QuizTitle = a.Quiz.Title,       
            UserName = a.User.FullName,
            coursename=a.Course.Title
        })
        .ToListAsync();

            if (!attempts.Any())
                return NotFound(new { message = "No quiz attempts found for this user." });

            return Ok(attempts);
        }

        // ✅ GET: Get attempts for a specific course
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseAttempts(int courseId)
        {
            var attempts = await _context.quizAttempts
                .Where(a => a.CourseId == courseId)
                .Include(a => a.User)
                .Include(a => a.Quiz)
                .Select(a => new
                {
                    a.AttemptId,
                    a.UserId,
                    UserName = a.User.FullName,
                    a.CourseId,
                    a.QuizId,
                    QuizTitle = a.Quiz.Title,
                    a.Score,
                    a.TotalMarks,
                    a.IsPassed,
                    a.AttemptDate
                })
                .ToListAsync();

            return Ok(attempts);
        }

        //  Get single attempt details
        [HttpGet("{attemptId}")]
        public async Task<IActionResult> GetAttemptById(int attemptId)
        {
            var attempt = await _context.quizAttempts
                .Include(a => a.Quiz)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AttemptId == attemptId);

            if (attempt == null)
                return NotFound(new { message = "Attempt not found" });

            return Ok(new QuizAttemptResponseDto
            {
                AttemptId = attempt.AttemptId,
                UserId = attempt.UserId,
                CourseId = attempt.CourseId,
                QuizId = attempt.QuizId,
                Score = attempt.Score,
                TotalMarks = attempt.TotalMarks,
                IsPassed = attempt.IsPassed,
                AttemptDate = attempt.AttemptDate
            });
        }


    }
}

