using System.Diagnostics;
using api_inspector.Models;

namespace api_inspector.Services
{
    public class RequestService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RequestService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ApiResponse> SendAsync(ApiRequest request)
        {
            using var httpRequest = CreateHttpRequest(request);

            var httpClient = _httpClientFactory.CreateClient();

            var stopwatch = Stopwatch.StartNew();

            using var httpResponse = await httpClient.SendAsync(httpRequest);

            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            stopwatch.Stop();

            return new ApiResponse
            {
                StatusCode = (int)httpResponse.StatusCode,
                ReasonPhrase = httpResponse.ReasonPhrase,
                DurationMs = stopwatch.ElapsedMilliseconds,
                Headers = GetResponseHeaders(httpResponse),
                Body = responseBody
            };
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