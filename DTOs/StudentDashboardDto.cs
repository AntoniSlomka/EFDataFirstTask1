namespace EFDataFirstTask1.DTOs
{
    public class StudentDashboardDto
    {
        public int StudentId { get; set; }

        public string IndexNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public bool ActiveStatus { get; set; }

        public int EnrollmentsCount { get; set; }

        public List<SubmissionDto> Submissions { get; set; } = new();

    }
}
