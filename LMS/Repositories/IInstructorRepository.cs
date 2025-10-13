using LMS.Models.Entities;

namespace LMS.Repositories
{
    public interface IInstructorRepository
    {
        Task<User> GetUserByIdAsync(int userId);
        Task<Course> AddCourseAsync(Course course);

        Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId);

        Task<Unit> AddUnitAsync(Unit unit);
        //Task<IEnumerable<Unit>> GetUnitsWithQuizzesAsync(int courseId);

        Task<UnitContent> AddUnitContentAsync(UnitContent content);
        Task<Quiz> AddQuizAsync(Quiz quiz);
        Task<Course> GetCourseByIdAsync(int courseId);
        Task<Quiz> GetQuizByUnitIdAsync(int CourseId);
        Task<Unit> GetUnitByIdAsync(int unitId);
        Task<UnitContent> GetUnitContentByUnitIdAsync(int unitId);

        Task<IEnumerable<Unit>> GetUnitsByCourseAsync(int courseId);
        Task<IEnumerable<UnitContent>> GetContentsByCourseAsync(int courseId);
        //Question Mate
        Task<Question> AddQuestionAsync(Question question);
        Task<Quiz> GetQuizByIdAsync(int quizId);


    }
}
