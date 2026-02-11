namespace authentication_api.DTOs
{
    public record RegisterDto(string Email, string Password);

    public record LoginDto(string Email, string Password);

    public record AuthResponseDto(
        string AccessToken,
        string RefreshToken
    );

}
