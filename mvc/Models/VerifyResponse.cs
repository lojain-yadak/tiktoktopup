using TikTokTopup.Models;

public class VerifyResponse
{
    public bool Success { get; set; }
    public bool AuthRequired { get; set; }
    public string? AuthPayload { get; set; }
    public string? Message { get; set; }
    public string? Nickname { get; set; }
    public string? Avatar { get; set; }
    public StorageData? Storage { get; set; }
    public string? SessionId { get; set; }
    public string? Uuid { get; set; }
}