namespace LMS.Models.DTO
{
    public class CourseDetailDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ApprovalStatus { get; set; }
        public string RejectionReason { get; set; }

        public List<UnitDto> Units { get; set; }
        public List<QuizDto> Quizzes { get; set; }

        // Nested DTOs inside same file
        public class UnitDto
        {
            public int UnitId { get; set; }
            public string Title { get; set; }
            public int Order { get; set; }
            public List<ContentDto> Contents { get; set; }
        }

        public class ContentDto
        {
            public int ContentId { get; set; }
            public string FilePath { get; set; }
            public int Duration { get; set; }
        }

        public class QuizDto
        {
            public int QuizId { get; set; }
            public string Title { get; set; }
            public int Duration { get; set; }
            public List<QuestionDto> Questions { get; set; }
        }

        public class QuestionDto
        {
            public int QuestionId { get; set; }
            public string Text { get; set; }
            public string Options { get; set; }
            public string CorrectAnswer { get; set; }
        }
    }

}
