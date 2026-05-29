namespace StudentAPIDemo.Models
{
    public class StudentMarksRequest
    {
        public int MarkID { get; set; } 
        public int StudentID { get; set; }
        public int SubjectID { get; set; }
        public int ObtainedMarks { get; set; }
        public DateTime ExamDate { get; set; }
    }
}
