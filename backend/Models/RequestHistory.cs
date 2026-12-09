namespace api_inspector.Models;

public class RequestHistory
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string? RequestHeaders { get; set; }
    public string? RequestBody { get; set; }
    public int? StatusCode { get; set; }
    public string? ReasonPhrase { get; set; }
    public double? DurationMs { get; set; }
    public string? ResponseHeaders { get; set; }
    public string? ResponseBody { get; set; }
    public string? Redirects { get; set; }
    public DateTime CreatedAt { get; set; }
}
