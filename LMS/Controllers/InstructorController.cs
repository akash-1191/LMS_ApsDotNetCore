using System.Security.Claims;
using LMS.Models.DTO;
using LMS.Models.DTOs;
using LMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    [Route("api/")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorService _service;

        public InstructorController(IInstructorService service)
        {
            _service = service;
        }

        [HttpPost("Create_course")]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateDto dto)
        {
            var userId = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            int instructorId = int.Parse(userId);

            try
            {
                var course = await _service.CreateCourseAsync(dto, instructorId);
                return Ok(course);
            }
            catch (Exception ex)
            {

                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("Get_Courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                    return Unauthorized("Instructor not found. Please login.");

                int instructorId = int.Parse(userIdClaim);

                var courses = await _service.GetCoursesByInstructorAsync(instructorId);

                if (!courses.Any())
                    return Ok(new { Message = "You have not created any courses yet.", Courses = courses });

                return Ok(new { Courses = courses });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Something went wrong.", Details = ex.Message });
            }
        }


        [HttpPost("Add_Unit")]
        public async Task<IActionResult> AddUnit([FromBody] UnitCreateDto dto)
        {
            var userId = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            int instructorId = int.Parse(userId);
            var unit = await _service.AddUnitAsync(dto, instructorId);

            if (unit == null)
                return BadRequest($"Course with ID {dto.CourseId} does not exist or you are not authorized.");

            return Ok(unit);
        }


        [HttpPost("Add_Unit_Content")]
        public async Task<IActionResult> AddUnitContent([FromForm] UnitContentCreateDto dto)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not logged in");

                int instructorId = int.Parse(userId);

                var result = await _service.AddUnitContentAsync(dto, instructorId);
                return Ok(new
                {
                    Success = true,
                    Message = "Video uploaded successfully for the unit.",
                    Data = result
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("Create_Quiz")]
        public async Task<IActionResult> AddQuiz([FromBody] QuizCreateDto dto)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not logged in. Please login to continue." });

                int instructorId = int.Parse(userId);

                var quiz = await _service.AddQuizAsync(dto, instructorId);
                return Ok(quiz);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpPost("Create_Question")]
        public async Task<IActionResult> CreateQuestion([FromBody] QuestionCreateDto dto)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not logged in");

                int instructorId = int.Parse(userId);

                var question = await _service.AddQuestionAsync(dto, instructorId);
                return Ok(question);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //[HttpGet("GetQuizeByCourse/{courseId}")]
        //public async Task<IActionResult> GetUnitsWithQuizzes(int courseId)
        //{
        //    var units = await _service.GetUnitsWithQuizzesAsync(courseId);
        //    return Ok(units);
        //}



        [HttpGet("UnitsByCourse/{courseId}")]
        public async Task<ActionResult<IEnumerable<UnitDto>>> GetUnitsByCourse(int courseId)
        {
            var units = await _service.GetUnitsByCourseAsync(courseId);
            return Ok(units);
        }



        [HttpGet("contents/by-course/{courseId}")]
        public async Task<IActionResult> GetContentsByCourse(int courseId)
        {
            try
            {
                var result = await _service.GetContentsByCourseAsync(courseId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}

