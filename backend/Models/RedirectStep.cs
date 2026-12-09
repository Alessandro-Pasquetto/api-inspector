namespace api_inspector.Models;

public class RedirectStep
{
    public string Method { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? ReasonPhrase { get; set; }
    public long DurationMs { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
    public string? Body { get; set; }
}
