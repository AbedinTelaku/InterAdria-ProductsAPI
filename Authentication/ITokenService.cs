namespace InterAdria.API.Authentication;

public interface ITokenService
{
    string GenerateToken(string username);
}
