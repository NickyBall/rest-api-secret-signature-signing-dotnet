using System.Security.Cryptography;
using System.Text;
using SignatureSecurity.Services;

namespace SignatureSecurity.Middleware;

public class SignatureValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SignatureValidationMiddleware> _logger;

    public SignatureValidationMiddleware(RequestDelegate next, ILogger<SignatureValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IApiKeyService apiKeyService)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Method == "GET")
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("Missing X-Api-Key header");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing X-Api-Key header" });
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Signature", out var signature) || string.IsNullOrEmpty(signature))
        {
            _logger.LogWarning("Missing X-Signature header");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing X-Signature header" });
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Timestamp", out var timestamp) || string.IsNullOrEmpty(timestamp))
        {
            _logger.LogWarning("Missing X-Timestamp header");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing X-Timestamp header" });
            return;
        }

        var secretKey = apiKeyService.GetSecretKey(apiKey!);
        if (string.IsNullOrEmpty(secretKey))
        {
            _logger.LogWarning("Invalid API key: {ApiKey}", apiKey);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid API key" });
            return;
        }

        if (!long.TryParse(timestamp, out var timestampValue))
        {
            _logger.LogWarning("Invalid timestamp format");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid timestamp format" });
            return;
        }

        var currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var timestampDiff = Math.Abs(currentTimestamp - timestampValue);
        if (timestampDiff > 300)
        {
            _logger.LogWarning("Request expired. Timestamp difference: {Diff} seconds", timestampDiff);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Request expired. Timestamp too old or too far in future" });
            return;
        }

        context.Request.EnableBuffering();
        var body = string.Empty;

        using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
        {
            body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? string.Empty;

        var stringToSign = $"{method}\n{path}\n{timestamp}\n{body}";
        var computedSignature = ComputeHmacSha256(stringToSign, secretKey);

        if (!string.Equals(signature, computedSignature, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid signature. Expected: {Expected}, Got: {Got}", computedSignature, signature);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid signature" });
            return;
        }

        _logger.LogInformation("Request authenticated successfully for API key: {ApiKey}", apiKey);
        await _next(context);
    }

    private static string ComputeHmacSha256(string data, string secretKey)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(hash).ToLower();
    }
}
