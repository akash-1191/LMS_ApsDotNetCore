using LMS.Data;
using LMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly LmsDbContext _context;

        public InstructorRepository(LmsDbContext context)
        {
            _context = context;
        }


        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<Course> AddCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId)
        {
            return await _context.Courses
                .Include(c => c.Units)
            
                .Where(c => c.InstructorId == instructorId)
                .ToListAsync();
        }


        public async Task<Course> GetCourseByIdAsync(int courseId)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId);
        }

        public async Task<Quiz> GetQuizByUnitIdAsync(int CourseId)
        {
            return await _context.Quizzes.FirstOrDefaultAsync(q => q.CourseId == CourseId);
        }

        public async Task<Unit> AddUnitAsync(Unit unit)
        {
            _context.Units.Add(unit);
            await _context.SaveChangesAsync();
            return unit;
        }

        //get Quize data
        //public async Task<IEnumerable<Unit>> GetUnitsWithQuizzesAsync(int courseId)
        //{
        //    return await _context.Units
        //        .Where(u => u.CourseId == courseId)
        //        .Include(u => u.Quizzes)
        //            .ThenInclude(q => q.Questions)
        //        .ToListAsync();
        //}

        public async Task<UnitContent> AddUnitContentAsync(UnitContent content)
        {
            _context.UnitContents.Add(content);
            await _context.SaveChangesAsync();
            return content;
        }

        public async Task<Quiz> AddQuizAsync(Quiz quiz)
        {
            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();
            return quiz;
        }
        public async Task<UnitContent> GetUnitContentByUnitIdAsync(int unitId)
        {
            return await _context.UnitContents.FirstOrDefaultAsync(c => c.UnitId == unitId);
        }
        public async Task<Unit> GetUnitByIdAsync(int unitId)
        {
            return await _context.Units.FindAsync(unitId);
        }
        //Question Mate

        public async Task<Question> AddQuestionAsync(Question question)
        {
            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<Quiz> GetQuizByIdAsync(int quizId)
        {
            return await _context.Quizzes.FirstOrDefaultAsync(q => q.QuizId == quizId);
        }

        public async Task<IEnumerable<Unit>> GetUnitsByCourseAsync(int courseId)
        {
            return await _context.Units
                .Where(u => u.CourseId == courseId)
                .OrderBy(u => u.Order)  
                .ThenBy(u => u.UnitId)  
                .ToListAsync();
        }

        public async Task<IEnumerable<UnitContent>> GetContentsByCourseAsync(int courseId)
        {
            return await _context.UnitContents
                .Include(c => c.Unit)
                .Where(c => c.Unit.CourseId == courseId)
                .ToListAsync();
        }


    }
}

