namespace EFDataFirstTask1.Models

{
    public partial class Course
    {
        public int AssignmentCount => Assignments.Count;
    }
}
