namespace EFDataFirstTask1.DTOs
{
    public class SubmissionDto
    {
        public int SubmissionId { get; set; }

        public int StudentId { get; set; }


        public AssignemntDto Assignemnt { get; set; } = new();

        public string RepositoryUrl { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public int? Score { get; set; }

        public string? Feedback { get; set; }


    }
}
