namespace PoCJwt
{
    public record LoginRequest(string UserName, string Password);
    public record LoginResponse(string AccessToken);
}
