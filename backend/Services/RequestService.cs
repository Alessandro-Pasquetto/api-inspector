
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

            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            stopwatch.Stop();

            var responseHeaders = GetResponseHeaders(httpResponse);

            var apiResponse = new ApiResponse
            {
                StatusCode = (int)httpResponse.StatusCode,
                ReasonPhrase = httpResponse.ReasonPhrase,
                DurationMs = stopwatch.ElapsedMilliseconds,
                Headers = responseHeaders,
                Body = responseBody
            };

            var history = new RequestHistory
            {
                Url = request.Url,
                Method = request.Method,
                RequestHeaders = JsonSerializer.Serialize(request.Headers),
                RequestBody = request.Body,

                StatusCode = apiResponse.StatusCode,
                ReasonPhrase = apiResponse.ReasonPhrase,
                DurationMs = apiResponse.DurationMs,
                ResponseHeaders = JsonSerializer.Serialize(apiResponse.Headers),
                ResponseBody = apiResponse.Body,

                CreatedAt = DateTime.UtcNow
            };

            _dbContext.RequestHistory.Add(history);
            await _dbContext.SaveChangesAsync();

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
    }
}
