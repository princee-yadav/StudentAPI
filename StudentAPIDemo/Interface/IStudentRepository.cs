using StudentAPIDemo.Models;

namespace StudentAPIDemo.Interface
{
    public interface IStudentRepository
    {
        Task<List<StudentMarks>> GetStudentMarksAsync();
        Task<List<StudentMarks>> GetStudentMarksByIDAsync(int Id);
        Task<string> AddStudentMarksAsync(StudentMarksRequest smr);
        Task<string> UpdateStudentMarksAsync(StudentMarksRequest smr);
        Task<string> DeleteStudentMarksAsync(int Id);
    }
}
