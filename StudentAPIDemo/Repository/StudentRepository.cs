using Microsoft.Data.SqlClient;
using StudentAPIDemo.Interface;
using StudentAPIDemo.Models;
using System.Data;

namespace StudentAPIDemo.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly IConfiguration _configuration;

        public StudentRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<StudentMarks>> GetStudentMarksAsync()
        {
            List<StudentMarks> studentMarkList = new List<StudentMarks>();

            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await con.OpenAsync();

                    using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            StudentMarks studentMarks = new StudentMarks();

                            studentMarks.StudentID = Convert.ToInt32(rdr["StudentId"]);
                            studentMarks.StudentName = rdr["StudentName"].ToString();
                            studentMarks.Age = Convert.ToInt32(rdr["Age"]);
                            studentMarks.City = rdr["City"].ToString();
                            studentMarks.SubjectName = rdr["SubjectName"].ToString();
                            studentMarks.ObtainedMarks = Convert.ToInt32(rdr["ObtainedMarks"]);
                            studentMarks.MaxMarks = Convert.ToInt32(rdr["MaxMarks"]);
                            studentMarks.ExamDate = Convert.ToDateTime(rdr["ExamDate"]);

                            studentMarkList.Add(studentMarks);
                        }
                    }
                }
            }
            return studentMarkList;
        }

        public async Task<List<StudentMarks>> GetStudentMarksByIDAsync(int Id)
        {
            List<StudentMarks> studentMarkList = new List<StudentMarks>();

            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetStudentMarksByID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", Id);

                    await con.OpenAsync();
                    using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            StudentMarks studentMarks = new StudentMarks();

                            studentMarks.StudentID = Convert.ToInt32(rdr["StudentId"]);
                            studentMarks.StudentName = rdr["StudentName"].ToString();
                            studentMarks.Age = Convert.ToInt32(rdr["Age"]);
                            studentMarks.City = rdr["City"].ToString();
                            studentMarks.SubjectName = rdr["SubjectName"].ToString();
                            studentMarks.ObtainedMarks = Convert.ToInt32(rdr["ObtainedMarks"]);
                            studentMarks.MaxMarks = Convert.ToInt32(rdr["MaxMarks"]);
                            studentMarks.ExamDate = Convert.ToDateTime(rdr["ExamDate"]);

                            studentMarkList.Add(studentMarks);
                        }
                    }
                }
            }
            return studentMarkList;
        }

        public async Task<string> AddStudentMarksAsync(StudentMarksRequest smr)
        {
            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_AddStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StudentID", smr.StudentID);
                    cmd.Parameters.AddWithValue("@SubjectID", smr.SubjectID);
                    cmd.Parameters.AddWithValue("@ObtainedMarks", smr.ObtainedMarks);
                    cmd.Parameters.AddWithValue("@ExamDate", smr.ExamDate);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            return "Student Marks Added Successfully.";
        }

        public async Task<string> UpdateStudentMarksAsync(StudentMarksRequest smr)
        {
            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MarkID", smr.MarkID);
                    cmd.Parameters.AddWithValue("@ObtainedMarks", smr.ObtainedMarks);
                    cmd.Parameters.AddWithValue("@ExamDate", smr.ExamDate);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            return "Student Marks Updated Successfully.";
        }

        public async Task<string> DeleteStudentMarksAsync(int Id)
        {
            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MarkID", Id);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            return "Student Marks Deleted Successfully.";
        }
    }
}
