namespace api_inspector.Models;

public class ApiResponse
{
    public int StatusCode { get; set; }
    public string? ReasonPhrase { get; set; }
    public long DurationMs { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
    public string? Body { get; set; }
    public List<RedirectStep> Redirects { get; set; } = new();
    public string? Warning { get; set; }
}
