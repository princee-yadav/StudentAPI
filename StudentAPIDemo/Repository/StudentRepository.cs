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

        public List<StudentMarks> GetStudentMarks()
        {
            List<StudentMarks> studentMarkList = new List<StudentMarks>();

            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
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

        public List<StudentMarks> GetStudentMarksByID(int Id)
        {
            List<StudentMarks> studentMarkList = new List<StudentMarks>();

            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetStudentMarksByID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", Id);

                    con.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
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

        public string AddStudentMarks(StudentMarksRequest smr)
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

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return "Student Marks Added Successfully.";
        }

        public string UpdateStudentMarks(StudentMarksRequest smr)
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

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return "Student Marks Updated Successfully.";
        }

        public string DeleteStudentMarks(int Id)
        {
            string connectionString = _configuration.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteStudentMarks", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MarkID", Id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return "Student Marks Deleted Successfully.";
        }
    }
}
