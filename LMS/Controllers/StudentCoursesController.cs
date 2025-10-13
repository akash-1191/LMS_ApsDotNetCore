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
    public class StudentCoursesController : ControllerBase
    {
        private readonly LmsDbContext _context;

        public StudentCoursesController(LmsDbContext context)
        {
            _context = context;
        }

        [HttpGet("courses")]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Instructor)
                .Where(c => c.ApprovalStatus == "Approved")
                .Select(c => new
                {
                    c.CourseId,
                    c.Title,
                    c.Description,
                    c.ThumbnailUrl,
                    InstructorName = c.Instructor.FullName,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();

            return Ok(courses);
        }

        //done


        [HttpPost("enroll_course")]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> EnrollCourse([FromBody] EnrollCourseDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            // Check if already enrolled
            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.CourseId == dto.CourseId && e.UserId == userId);

            if (alreadyEnrolled)
                return BadRequest(new { message = "You are already enrolled in this course." });

            var enrollment = new Enrollment
            {
                CourseId = dto.CourseId,
                UserId = userId,
                EnrolledDate = DateTime.UtcNow,
                IsCompleted = false
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Enrolled successfully!", enrollmentId = enrollment.EnrollmentId });
        }
        //done


        [HttpGet("enrolledByLearner")]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> GetEnrolledCourses()
        {
            var learnerId = int.Parse(User.FindFirst("UserId").Value);

            var enrolledCourses = await _context.Enrollments
                .Where(e => e.UserId == learnerId)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                .Select(e => new EnrolledCourseDto
                {
                    EnrollmentId = e.EnrollmentId,
                    EnrolledDate = e.EnrolledDate,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    CourseDescription = e.Course.Description,
                    ThumbnailUrl = e.Course.ThumbnailUrl,
                    InstructorName = e.Course.Instructor.FullName,
                    IsCompleted = e.IsCompleted
                })
                .ToListAsync();

            return Ok(enrolledCourses);
        }
        //done



        //[HttpGet("learner-my-course/{courseId}")]
        //[Authorize(Roles = "Learner")]
        //public async Task<IActionResult> GetLearnerCourseById(int courseId)
        //{
        //    var learnerId = int.Parse(User.FindFirst("UserId").Value);

        //    // Check if learner is enrolled in this course
        //    var isEnrolled = await _context.Enrollments
        //        .AnyAsync(e => e.CourseId == courseId && e.UserId == learnerId);

        //    if (!isEnrolled)
        //        return NotFound(new { message = "You are not enrolled in this course." });

        //    var course = await _context.Courses
        //        .Where(c => c.CourseId == courseId && c.ApprovalStatus == "Approved")
        //        .Include(c => c.Units)
        //            .ThenInclude(u => u.Contents)
        //        .Include(c => c.Quizzes)
        //            .ThenInclude(q => q.Questions)
        //        .FirstOrDefaultAsync();

        //    if (course == null)
        //        return NotFound(new { message = "Course not found or not approved for learners." });

        //    var courseDto = new CourseDetailDto
        //    {
        //        CourseId = course.CourseId,
        //        Title = course.Title,
        //        Description = course.Description,
        //        ThumbnailUrl = course.ThumbnailUrl,
        //        CreatedDate = course.CreatedDate,
        //        Units = course.Units.Select(u => new CourseDetailDto.UnitDto
        //        {
        //            UnitId = u.UnitId,
        //            Title = u.Title,
        //            Order = u.Order,
        //            Contents = u.Contents.Select(cont => new CourseDetailDto.ContentDto
        //            {
        //                ContentId = cont.ContentId,
        //                FilePath = cont.FilePath,
        //                Duration = cont.Duration
        //            }).ToList()
        //        }).ToList(),
        //        Quizzes = course.Quizzes.Select(q => new CourseDetailDto.QuizDto
        //        {
        //            QuizId = q.QuizId,
        //            Title = q.Title,
        //            Duration = q.Duration,
        //            Questions = q.Questions.Select(ques => new CourseDetailDto.QuestionDto
        //            {
        //                QuestionId = ques.QuestionId,
        //                Text = ques.Text,
        //                Options = ques.Options,
        //                CorrectAnswer = ""
        //            }).ToList()
        //        }).ToList()
        //    };

        //    return Ok(courseDto);
        //}


        [HttpGet("learner-my-course/{courseId}")]
        public async Task<IActionResult> GetLearnerCourseSummary(int courseId)
        {
            var course = await _context.Courses
                .Where(c => c.CourseId == courseId && c.ApprovalStatus == "Approved")
                .Include(c => c.Units)
                    .ThenInclude(u => u.Contents)
                .Include(c => c.Quizzes)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound(new { message = "Course not found or not approved." });

            // Instructor info from User table
            var instructor = await _context.Users
                .Where(u => u.UserId == course.InstructorId)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.ProfilePic
                })
                .FirstOrDefaultAsync();

            // Prepare DTO
            var courseDto = new
            {
                course.CourseId,
                course.Title,
                course.Description,
                course.ThumbnailUrl,
                course.CreatedDate,
                TotalUnits = course.Units.Count,
                Units = course.Units.Select(u => new
                {
                    u.UnitId,
                    u.Title,
                    u.Order,
                    Contents = u.Contents.Select(cont => new
                    {
                        cont.ContentId,
                        cont.FilePath,
                        cont.Duration
                    }).ToList()
                }).ToList(),
                Quizzes = course.Quizzes.Select(q => new
                {
                    q.QuizId,
                    q.Title,
                    q.Duration
                }).ToList(),
                Instructor = instructor
            };

            return Ok(courseDto);
        }



        [HttpGet("learner-course-detail/{courseId}")]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> GetLearnerCourseDetail(int courseId)
        {
            // Learner Id fetch (optional, future use)
            var learnerId = int.Parse(User.FindFirst("UserId").Value);

            var course = await _context.Courses
                .Where(c => c.CourseId == courseId && c.ApprovalStatus == "Approved")
                .Include(c => c.Units)
                    .ThenInclude(u => u.Contents)
                .Include(c => c.Quizzes)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound(new { message = "Course not found or not approved." });

            // Instructor info from User table
            var instructor = await _context.Users
                .Where(u => u.UserId == course.InstructorId)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.ProfilePic
                })
                .FirstOrDefaultAsync();

            // Map DTO
            var courseDto = new
            {
                course.CourseId,
                course.Title,
                course.Description,
                course.ThumbnailUrl,
                Units = course.Units.Select(u => new
                {
                    u.UnitId,
                    u.Title,
                    u.Order,
                    Contents = u.Contents.Select(cont => new
                    {
                        cont.ContentId,
                        cont.FilePath,
                        cont.Duration
                    }).ToList()
                }).ToList(),
                Quizzes = course.Quizzes.Select(q => new
                {
                    q.QuizId,
                    q.Title,
                    q.Duration
                }).ToList(),
                Instructor = instructor,
                IsEnrolled = false,   // placeholder, later check enrollment table
                CertificateAvailable = false  // placeholder
            };

            return Ok(courseDto);
        }




        [HttpGet("learner-course-quiz/{courseId}/{quizId}")]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> GetQuizByCourseId(int courseId, int quizId)
        {
            try
            {
                // Pehle DB se raw data fetch karo
                var quiz = await _context.Quizzes
                    .Include(q => q.Questions)
                    .Where(q => q.CourseId == courseId && q.QuizId == quizId)
                    .FirstOrDefaultAsync();

                if (quiz == null)
                    return NotFound(new { message = "Quiz not found for this course." });

                // Client-side mapping (EF query ke baad)
                var result = new
                {
                    quiz.QuizId,
                    quiz.Title,
                    quiz.Duration,
                    Questions = quiz.Questions.Select(x => new
                    {
                        x.QuestionId,
                        x.Text,
                        Options = DeserializeOptions(x.Options),
                        x.CorrectAnswer
                    }).ToList()
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }

        // Static method
        private static List<string> DeserializeOptions(string optionsJson)
        {
            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<List<string>>(optionsJson ?? "[]") ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }


    }
}

