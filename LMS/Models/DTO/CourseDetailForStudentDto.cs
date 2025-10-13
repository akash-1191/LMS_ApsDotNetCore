namespace LMS.Models.DTO
{
    public class CourseDetailForStudentDto
    {
       
            public int CourseId { get; set; }
            public string Title { get; set; } = null!;
            public string Description { get; set; } = null!;
            public string ThumbnailUrl { get; set; } = null!;
            

            public List<UnitDto> Units { get; set; } = new List<UnitDto>();
            public List<QuizDto> Quizzes { get; set; } = new List<QuizDto>();
            public InstructorDto Instructor { get; set; } = null!;
            public bool IsEnrolled { get; set; }
            public bool CertificateAvailable { get; set; }

            public class UnitDto
            {
                public int UnitId { get; set; }
                public string Title { get; set; } = null!;
                public int Order { get; set; }
                public List<ContentDto> Contents { get; set; } = new List<ContentDto>();
            }

            public class ContentDto
            {
                public int ContentId { get; set; }
                public string FilePath { get; set; } = null!;
                public int Duration { get; set; } // minutes
            }

            public class QuizDto
            {
                public int QuizId { get; set; }
                public string Title { get; set; } = null!;
                public int Duration { get; set; } // minutes
            }

            public class InstructorDto
            {
                public int UserId { get; set; }
                public string Name { get; set; } = null!;
                public string Email { get; set; } = null!;
                public string? Bio { get; set; }
                public string? ProfilePhotoUrl { get; set; }
            }
        }

    }

