namespace LMS.Models.DTO
{
    

        public class UnitWithQuizzesDto
        {
            // Question level DTO
            public class QuizQuestionDto
            {
                public int QuestionId { get; set; }
                public string Text { get; set; }
                public string Options { get; set; } // JSON string
                public string CorrectAnswer { get; set; }
            }

            // Quiz level DTO
            public class QuizDto
            {
                public int QuizId { get; set; }
                public string Title { get; set; }
                public List<QuizQuestionDto> Questions { get; set; } = new List<QuizQuestionDto>();
            }

            // Unit level DTO
            public class UnitDto
            {
                public int UnitId { get; set; }
                public string Title { get; set; }
                public int Order { get; set; }
                public List<QuizDto> Quizzes { get; set; } = new List<QuizDto>();
            }
        }
    }
