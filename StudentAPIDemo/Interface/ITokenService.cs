using StudentAPIDemo.Models;

namespace StudentAPIDemo.Interface
{
    public interface ITokenService
    {
        string GenerateJwtToken(UserModel user);
        string GenerateRefreshToken();
    }
}
