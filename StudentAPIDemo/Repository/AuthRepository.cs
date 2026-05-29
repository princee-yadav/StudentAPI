using Microsoft.Data.SqlClient;
using StudentAPIDemo.Interface;
using StudentAPIDemo.Models;
using System.Data;

namespace StudentAPIDemo.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _config;

        public AuthRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<UserModel> ValidateUserAsync(LoginModel login)
        {
            UserModel user = null;

            string connectionString = _config.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ValidateUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", login.Username);
                    cmd.Parameters.AddWithValue("@Password", login.Password);

                    await con.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            user = new UserModel();

                            user.UserID = Convert.ToInt32(reader["UserID"]);
                            user.Username = reader["Username"].ToString();
                            user.FullName = reader["FullName"].ToString();
                            user.RoleName = reader["RoleName"].ToString();
                        }
                    }
                }
            }
            return user;
        }

        public async Task SaveRefreshTokenAsync(int userId, string refreshToken)
        {
            string connectionString = _config.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_SaveRefreshToken", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Token", refreshToken);
                    cmd.Parameters.AddWithValue("@ExpiryDate", DateTime.Now.AddDays(7));

                    con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<UserModel> ValidateRefreshTokenAsync(string refreshToken)
        {
            UserModel user = null;

            string connectionString = _config.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ValidateRefreshToken", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RefreshToken", refreshToken);

                    await con.OpenAsync();
                    using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                    {
                        if(await rdr.ReadAsync())
                        {
                            user = new UserModel();

                            user.UserID = Convert.ToInt32(rdr["UserID"]);
                            user.Username = rdr["Username"].ToString();
                            user.RoleName = rdr["RoleName"].ToString();
                            user.FullName = rdr["FullName"].ToString();
                        }
                    }
                }
            }
            return user;
        }

        public async Task DeactivateRefreshTokenAsync(string refreshToken)
        {
            string connectionString = _config.GetConnectionString("MyConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeactivateRefreshToken", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RefreshToken", refreshToken);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
