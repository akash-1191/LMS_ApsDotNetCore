using System.Text.Json;
using LMS.Models.DTO;
using LMS.Models.DTOs;
using LMS.Models.Entities;
using LMS.Repositories;

namespace LMS.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _repo;

        public InstructorService(IInstructorRepository repo)
        {
            _repo = repo;
        }

        public async Task<returbCourseDto> CreateCourseAsync(CourseCreateDto dto, int instructorId)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var instructor = await _repo.GetUserByIdAsync(instructorId);
            if (instructor == null)
                throw new Exception("Instructor not found.");

            if (!instructor.IsProfileComplete)
                throw new Exception("Your profile is incomplete. Please complete your profile before creating a course.");


            if (dto.ThumbnailUrl == null || dto.ThumbnailUrl.Length == 0)
                throw new Exception("Thumbnail image is required.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(dto.ThumbnailUrl.FileName).ToLower();

            if (!Array.Exists(allowedExtensions, e => e == extension))
                throw new Exception("Invalid file type. Only JPG, JPEG, PNG are allowed.");

            if (dto.ThumbnailUrl.Length > 5 * 1024 * 1024)
                throw new Exception("Thumbnail image size cannot exceed 5MB.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "thumbnail");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ThumbnailUrl.CopyToAsync(stream);
            }

            var thumbnailUrl = $"/thumbnail/{fileName}";

            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                ThumbnailUrl = thumbnailUrl,
                InstructorId = instructorId,
                ApprovalStatus = "Pending"
            };
            var savedCourse = await _repo.AddCourseAsync(course);

            return new returbCourseDto
            {
                CourseId = savedCourse.CourseId,
                Title = savedCourse.Title,
                Description = savedCourse.Description,
                ThumbnailUrl = savedCourse.ThumbnailUrl,
                InstructorId = savedCourse.InstructorId,
                ApprovalStatus = savedCourse.ApprovalStatus
            };
        }


        public async Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId)
        {
            var courses = await _repo.GetCoursesByInstructorAsync(instructorId);

            if (courses == null || !courses.Any())
                return new List<CourseDto>();

            return courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                ThumbnailUrl = c.ThumbnailUrl
            }).ToList();
        }


        //add unit 
        public async Task<UnitDto> AddUnitAsync(UnitCreateDto dto, int instructorId)
        {
            var course = await _repo.GetCourseByIdAsync(dto.CourseId);
            if (course == null)
                return null;

            if (course.InstructorId != instructorId)
                return null;

            var unit = new Unit
            {
                Title = dto.Title,
                CourseId = dto.CourseId,
                Order = dto.Order
            };

            var savedUnit = await _repo.AddUnitAsync(unit);
            return new UnitDto
            {
                UnitId = savedUnit.UnitId,
                Title = savedUnit.Title,
                Order = savedUnit.Order,
                CourseId = savedUnit.CourseId
            };
        }




        public async Task<UnitContentReturnDto> AddUnitContentAsync(UnitContentCreateDto dto, int instructorId)
        {
            if (dto.File == null || dto.File.Length == 0)
                throw new Exception("No video file provided.");

            var unit = await _repo.GetUnitByIdAsync(dto.UnitId);
            if (unit == null)
                throw new Exception($"Unit with ID {dto.UnitId} does not exist.");

            var course = await _repo.GetCourseByIdAsync(unit.CourseId);
            if (course == null || course.InstructorId != instructorId)
                throw new Exception("You are not authorized to add content to this unit.");

            var existingContent = await _repo.GetUnitContentByUnitIdAsync(dto.UnitId);
            if (existingContent != null)
                throw new Exception("This unit already has a video. Only one video is allowed per unit.");


            var allowedExtensions = new[] { ".mp4", ".mov", ".avi", ".mkv" };
            var extension = Path.GetExtension(dto.File.FileName).ToLower();

            if (!Array.Exists(allowedExtensions, e => e == extension))
                throw new Exception("Invalid file type. Only MP4, MOV, AVI, MKV are allowed.");

            var maxSizeBytes = 500 * 1024 * 1024;
            if (dto.File.Length > maxSizeBytes)
                throw new Exception("File size exceeds the limit of 500MB.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "course_video");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var fileUrl = $"/course_video/{fileName}";

            var content = new UnitContent
            {
                FilePath = fileUrl,
                Duration = dto.Duration,
                UnitId = dto.UnitId
            };

            var saved = await _repo.AddUnitContentAsync(content);

            return new UnitContentReturnDto
            {

                FilePath = saved.FilePath,
                Duration = saved.Duration,
                UnitId = saved.UnitId
            };
        }


        public async Task<QuizReturnDto> AddQuizAsync(QuizCreateDto dto, int instructorId)
        {

            var course = await _repo.GetCourseByIdAsync(dto.CourseId);
            if (course == null)
                throw new Exception($"The Course with ID {dto.CourseId} was not found.");
           

            if (course.InstructorId != instructorId)
                throw new Exception("You are not authorized to add a quiz for this course. This Quiz does not belong to your course.");


            var existingQuiz = await _repo.GetQuizByUnitIdAsync(dto.CourseId);
            if (existingQuiz != null)
                throw new Exception("A quiz already exists for this course. Each course can only have one quiz.");


            var quiz = new Quiz
            {
                Title = dto.Title,
                Duration = dto.Duration,
                CourseId = dto.CourseId
            };

            var savedQuiz = await _repo.AddQuizAsync(quiz);

            return new QuizReturnDto
            {
                QuizId = savedQuiz.QuizId,
                Title = savedQuiz.Title,
                Duration = savedQuiz.Duration,
                CourseId = savedQuiz.CourseId,
                Message = "Quiz created successfully for the selected unit."
            };
        }




        ////get quize by the unitwise of the course
        //public async Task<List<UnitWithQuizzesDto.UnitDto>> GetUnitsWithQuizzesAsync(int courseId)
        //{
        //    var units = await _repo.GetUnitsWithQuizzesAsync(courseId);

        //    var result = units.Select(u => new UnitWithQuizzesDto.UnitDto
        //    {
        //        UnitId = u.UnitId,
        //        Title = u.Title,
        //        Order = u.Order,
        //        Quizzes = u.Quizzes.Select(q => new UnitWithQuizzesDto.QuizDto
        //        {
        //            QuizId = q.QuizId,
        //            Title = q.Title,
        //            Questions = q.Questions.Select(ques => new UnitWithQuizzesDto.QuizQuestionDto
        //            {
        //                QuestionId = ques.QuestionId,
        //                Text = ques.Text,
        //                Options = ques.Options,
        //                CorrectAnswer = ques.CorrectAnswer
        //            }).ToList()
        //        }).ToList()
        //    }).ToList();

        //    return result;
        //}



        //Question Mate

        public async Task<QuestionReturnDto> AddQuestionAsync(QuestionCreateDto dto, int instructorId)
        {
            var quiz = await _repo.GetQuizByIdAsync(dto.QuizId);
            if (quiz == null)
                throw new Exception("The selected quiz was not found. Please choose a valid quiz.");

            var course = await _repo.GetCourseByIdAsync(quiz.CourseId);
            if (course == null || course.InstructorId != instructorId)
                throw new Exception("You are not authorized to add questions to this quiz.");

            List<string> options;
            try
            {
                options = JsonSerializer.Deserialize<List<string>>(dto.Options);
            }
            catch
            {
                throw new Exception("Options format is not correct. Please enter options like: [\"Option1\", \"Option2\", \"Option3\"]");
            }

            if (options == null || options.Count < 3)
                throw new Exception("Please provide at least 3 options for the question.");

            if (!options.Contains(dto.CorrectAnswer))
                throw new Exception("The correct answer must be one of the provided options. Please check and try again.");

            var question = new Question
            {
                Text = dto.Text,
                Options = JsonSerializer.Serialize(options),
                CorrectAnswer = dto.CorrectAnswer,
                QuizId = dto.QuizId
            };

            var saved = await _repo.AddQuestionAsync(question);

            return new QuestionReturnDto
            {
                QuestionId = saved.QuestionId,
                Text = saved.Text,
                Options = saved.Options,
                CorrectAnswer = saved.CorrectAnswer,
                QuizId = saved.QuizId
            };
        }


        public async Task<IEnumerable<UnitDto>> GetUnitsByCourseAsync(int courseId)
        {
            var units = await _repo.GetUnitsByCourseAsync(courseId);
            return units.Select(u => new UnitDto
            {
                UnitId = u.UnitId,
                Title = u.Title,
                Order = u.Order
            });
        }

        public async Task<IEnumerable<ContentSimpleDto>> GetContentsByCourseAsync(int courseId)
        {
            var contents = await _repo.GetContentsByCourseAsync(courseId);

            if (contents == null || !contents.Any())
                throw new Exception("No video contents found for the selected course.");

            return contents.Select(c => new ContentSimpleDto
            {
                ContentId = c.ContentId,
                UnitId = c.UnitId,
                Title = c.Unit.Title
            }).ToList();
        }

    }
}
