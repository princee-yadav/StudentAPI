using StudentAPIDemo.Models;

namespace StudentAPIDemo.Interface
{
    public interface IAuthRepository
    {
        Task<UserModel> ValidateUserAsync(LoginModel login);

        Task SaveRefreshTokenAsync(int userId, string refreshToken);

        Task<UserModel> ValidateRefreshTokenAsync(string refreshToken);

        Task DeactivateRefreshTokenAsync(string refreshToken);
    }
}
