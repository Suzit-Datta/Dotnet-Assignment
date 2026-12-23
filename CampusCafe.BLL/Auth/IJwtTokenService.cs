namespace CampusCafe.BLL.Auth
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(LoginResult account);
    }
}
