
using System.Diagnostics;
using System.Text.Json;
using api_inspector.Data;
using api_inspector.Models;

namespace api_inspector.Services
{
    public class RequestService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AppDbContext _dbContext;

        public RequestService(
            IHttpClientFactory httpClientFactory,
            AppDbContext dbContext)
        {
            _httpClientFactory = httpClientFactory;
            _dbContext = dbContext;
        }
        
        public async Task<ApiResponse> SendAsync(ApiRequest request)
        {
            using var httpRequest = CreateHttpRequest(request);

            var httpClient = _httpClientFactory.CreateClient();

            var stopwatch = Stopwatch.StartNew();

            using var httpResponse = await httpClient.SendAsync(httpRequest);

            var responseBody = await ReadResponseBodyAsync(httpResponse);

            stopwatch.Stop();

            var apiResponse = CreateApiResponse(
                httpResponse,
                responseBody,
                stopwatch.ElapsedMilliseconds
            );

            await SaveHistoryAsync(request, apiResponse);

            return apiResponse;
        }

        private HttpRequestMessage CreateHttpRequest(ApiRequest request)
        {
            var httpRequest = new HttpRequestMessage(
                new HttpMethod(request.Method),
                request.Url
            );

            if (request.Body != null)
            {
                httpRequest.Content = new StringContent(request.Body);
            }

            foreach (var header in request.Headers)
            {
                if (!httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    httpRequest.Content?.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value
                    );
                }
            }

            return httpRequest;
        }
        
        private async Task<string> ReadResponseBodyAsync(HttpResponseMessage response)
        {
            var contentType = response.Content.Headers.ContentType?.MediaType;

            if (IsTextualContent(contentType))
            {
                return await response.Content.ReadAsStringAsync();
            }

            var responseBytes = await response.Content.ReadAsByteArrayAsync();

            if (contentType?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) == true)
            {
                var base64 = Convert.ToBase64String(responseBytes);

                return $"data:{contentType};base64,{base64}";
            }

            return $"[Binary content: {contentType ?? "unknown"}, {responseBytes.Length} bytes]";
        }

        private bool IsTextualContent(string? contentType)
        {
            if (string.IsNullOrEmpty(contentType))
                return false;

            const StringComparison comparison = StringComparison.OrdinalIgnoreCase;

            return contentType.StartsWith("text/", comparison)
                || contentType.Equals("application/json", comparison)
                || contentType.EndsWith("+json", comparison)
                || contentType.Equals("application/xml", comparison)
                || contentType.EndsWith("+xml", comparison)
                || contentType.Equals("application/javascript", comparison)
                || contentType.Equals("application/x-www-form-urlencoded", comparison)
                || contentType.Equals("application/graphql", comparison);
        }

        private ApiResponse CreateApiResponse(
            HttpResponseMessage response,
            string responseBody,
            long durationMs)
        {
            return new ApiResponse
            {
                StatusCode = (int)response.StatusCode,
                ReasonPhrase = response.ReasonPhrase,
                DurationMs = durationMs,
                Headers = GetResponseHeaders(response),
                Body = responseBody
            };
        }

        private Dictionary<string, string> GetResponseHeaders(HttpResponseMessage response)
        {
            var headers = new Dictionary<string, string>();

            foreach (var header in response.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            foreach (var header in response.Content.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            return headers;
        }

        private async Task SaveHistoryAsync(ApiRequest request, ApiResponse response)
        {
            var history = new RequestHistory
            {
                Url = request.Url,
                Method = request.Method,
                RequestHeaders = JsonSerializer.Serialize(request.Headers),
                RequestBody = request.Body,

                StatusCode = response.StatusCode,
                ReasonPhrase = response.ReasonPhrase,
                DurationMs = response.DurationMs,
                ResponseHeaders = JsonSerializer.Serialize(response.Headers),
                ResponseBody = response.Body,

                CreatedAt = DateTime.UtcNow
            };

            _dbContext.RequestHistory.Add(history);
            await _dbContext.SaveChangesAsync();
        }
    }
}
