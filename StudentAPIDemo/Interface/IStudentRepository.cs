using StudentAPIDemo.Models;

namespace StudentAPIDemo.Interface
{
    public interface IStudentRepository
    {
        List<StudentMarks> GetStudentMarks();
        List<StudentMarks> GetStudentMarksByID(int Id);
        string AddStudentMarks(StudentMarksRequest smr);
        string UpdateStudentMarks(StudentMarksRequest smr);
        string DeleteStudentMarks(int Id);
    }
}
