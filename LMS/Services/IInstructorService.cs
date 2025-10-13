using LMS.Models.DTO;
using LMS.Models.DTOs;
using LMS.Models.Entities;

namespace LMS.Services
{
    public interface IInstructorService
    {
        Task<returbCourseDto> CreateCourseAsync(CourseCreateDto dto, int instructorId);
        Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId);
        Task<UnitDto> AddUnitAsync(UnitCreateDto dto, int instructorId);
        Task<UnitContentReturnDto> AddUnitContentAsync(UnitContentCreateDto dto, int instructorId);
        Task<QuizReturnDto> AddQuizAsync(QuizCreateDto dto, int instructorId);
        //Task<List<UnitWithQuizzesDto.UnitDto>> GetUnitsWithQuizzesAsync(int courseId);
        Task<IEnumerable<UnitDto>> GetUnitsByCourseAsync(int courseId);
        Task<IEnumerable<ContentSimpleDto>> GetContentsByCourseAsync(int courseId);

        //Question Mate

        Task<QuestionReturnDto> AddQuestionAsync(QuestionCreateDto dto, int instructorId);

    }
}
