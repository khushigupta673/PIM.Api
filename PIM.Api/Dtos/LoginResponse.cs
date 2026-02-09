namespace PIM.Api.Dtos
{

    public record LoginRequest(string Email, string Password);

    public record LoginResponse(
        int UserId,
        string FullName,
        string Email,
        string Role,
        string Token
    );

}
