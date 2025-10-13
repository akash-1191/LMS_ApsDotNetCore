using LMS.Models.DTOs;
using LMS.Models.Entities;

namespace LMS.Services
{
    public interface ICourseService
    {
        Task<Course> CreateCourseAsync(int instructorId, CourseCreateDto dto);
        Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId);
    }
}
