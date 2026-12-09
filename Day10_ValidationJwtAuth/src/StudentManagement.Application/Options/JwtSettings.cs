namespace StudentManagement.Application.Options;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "StudentManagement.Api";
    public string Audience { get; set; } = "StudentManagement.Client";
    public int ExpiryMinutes { get; set; } = 60;
}
