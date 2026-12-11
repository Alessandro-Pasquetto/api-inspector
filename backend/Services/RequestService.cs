using System.Diagnostics;
using System.Net;
using System.Text.Json;
using api_inspector.Data;
using api_inspector.Models;

namespace api_inspector.Services
{
    public class RequestService
    {
        private const int MaxRedirects = 10;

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
            var httpClient = _httpClientFactory.CreateClient("NoRedirect");

            var method = new HttpMethod(request.Method);
            var currentUri = new Uri(request.Url);
            var body = request.Body;
            var headers = new Dictionary<string, string>(
                request.Headers,
                StringComparer.OrdinalIgnoreCase
            );

            var redirects = new List<RedirectStep>();
            var cookieContainer = new CookieContainer();
            ApiResponse apiResponse;

            var totalStopwatch = Stopwatch.StartNew();

            for (var redirectCount = 0; ; redirectCount++)
            {
                using var httpRequest = CreateHttpRequest(method, currentUri, headers, body);

                var stopwatch = Stopwatch.StartNew();

                using var httpResponse = await httpClient.SendAsync(httpRequest);

                var responseBody = await ReadResponseBodyAsync(httpResponse);

                stopwatch.Stop();

                StoreCookies(cookieContainer, currentUri, httpResponse);

                var nextUri = GetRedirectUri(httpResponse, currentUri);

                if (nextUri == null)
                {
                    apiResponse = CreateApiResponse(
                        httpResponse,
                        responseBody,
                        stopwatch.ElapsedMilliseconds
                    );
                    break;
                }

                if (redirectCount >= MaxRedirects)
                {
                    apiResponse = CreateApiResponse(
                        httpResponse,
                        responseBody,
                        stopwatch.ElapsedMilliseconds
                    );
                    apiResponse.Warning =
                        $"Too many redirects (limit: {MaxRedirects}). Next: {nextUri}";
                    break;
                }

                redirects.Add(CreateRedirectStep(
                    method,
                    currentUri,
                    httpResponse,
                    responseBody,
                    stopwatch.ElapsedMilliseconds
                ));

                if (ShouldSwitchToGet(httpResponse.StatusCode, method))
                {
                    method = HttpMethod.Get;
                    body = null;
                    headers.Remove("Content-Type");
                    headers.Remove("Content-Length");
                }

                if (!string.Equals(nextUri.Host, currentUri.Host, StringComparison.OrdinalIgnoreCase))
                {
                    headers.Remove("Authorization");
                    headers.Remove("Cookie");
                }

                var cookieHeader = cookieContainer.GetCookieHeader(nextUri);

                if (cookieHeader.Length > 0)
                {
                    headers["Cookie"] = cookieHeader;
                }

                currentUri = nextUri;
            }

            totalStopwatch.Stop();
            apiResponse.DurationMs = totalStopwatch.ElapsedMilliseconds;

            apiResponse.Redirects = redirects;

            await SaveHistoryAsync(request, apiResponse);

            return apiResponse;
        }

        private HttpRequestMessage CreateHttpRequest(
            HttpMethod method,
            Uri uri,
            Dictionary<string, string> headers,
            string? body)
        {
            var httpRequest = new HttpRequestMessage(method, uri);

            if (body != null)
            {
                httpRequest.Content = new StringContent(body);
                httpRequest.Content.Headers.ContentType = null;
            }

            foreach (var header in headers)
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

        private static void StoreCookies(
            CookieContainer cookieContainer,
            Uri uri,
            HttpResponseMessage response)
        {
            if (!response.Headers.TryGetValues("Set-Cookie", out var values))
                return;

            foreach (var value in values)
            {
                try
                {
                    cookieContainer.SetCookies(uri, value);
                }
                catch (CookieException)
                {
                }
            }
        }

        private static Uri? GetRedirectUri(HttpResponseMessage response, Uri currentUri)
        {
            if (!IsRedirectStatus(response.StatusCode))
                return null;

            var location = response.Headers.Location;

            if (location == null)
                return null;

            var next = location.IsAbsoluteUri ? location : new Uri(currentUri, location);

            return next.Scheme is "http" or "https" ? next : null;
        }

        private static bool IsRedirectStatus(HttpStatusCode status) =>
            (int)status is 301 or 302 or 303 or 307 or 308;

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

            foreach (var header in response.Headers.Concat(response.Content.Headers))
            {
                var separator = header.Key.Equals("Set-Cookie", StringComparison.OrdinalIgnoreCase)
                    ? "\n"
                    : ", ";

                headers[header.Key] = string.Join(separator, header.Value);
            }

            return headers;
        }

        private RedirectStep CreateRedirectStep(
            HttpMethod method,
            Uri uri,
            HttpResponseMessage response,
            string responseBody,
            long durationMs)
        {
            return new RedirectStep
            {
                Method = method.Method,
                Url = uri.ToString(),
                StatusCode = (int)response.StatusCode,
                ReasonPhrase = response.ReasonPhrase,
                DurationMs = durationMs,
                Headers = GetResponseHeaders(response),
                Body = responseBody
            };
        }

        private static bool ShouldSwitchToGet(HttpStatusCode status, HttpMethod method)
        {
            if (method == HttpMethod.Get || method == HttpMethod.Head)
                return false;

            return status == HttpStatusCode.SeeOther
                || ((status == HttpStatusCode.Moved || status == HttpStatusCode.Found)
                    && method == HttpMethod.Post);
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
                Redirects = JsonSerializer.Serialize(response.Redirects, JsonSerializerOptions.Web),

                CreatedAt = DateTime.UtcNow
            };

            _dbContext.RequestHistory.Add(history);
            await _dbContext.SaveChangesAsync();
        }
    }
}
