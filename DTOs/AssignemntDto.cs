namespace EFDataFirstTask1.DTOs
{
    public class AssignemntDto
    {
        public int AssignmentId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public int MaxPoints { get; set; }

        public bool IsPublished { get; set; }

        public int SubmissionCount { get; set; }
    }
}
