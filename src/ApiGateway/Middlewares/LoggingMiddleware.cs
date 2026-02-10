namespace ApiGateway.Middlewares;

public class LoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();

        var requestBody = await ReadRequestBody(context.Request);
        var maskedRequest = MaskSensitiveData(requestBody);

        Log.Information("Incoming Request: {Method} {Path} | Payload: {Payload}",
            context.Request.Method, context.Request.Path,
            string.IsNullOrWhiteSpace(maskedRequest) ? "[Empty]" : maskedRequest);

        var originalResponseBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await next(context);

        responseBody.Seek(0, SeekOrigin.Begin);
        var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
        responseBody.Seek(0, SeekOrigin.Begin);

        var maskedResponse = MaskSensitiveData(responseBodyText);

        Log.Information("Outgoing Response: {StatusCode} for {Method} {Path} | Payload: {Payload}",
            context.Response.StatusCode, context.Request.Method, context.Request.Path,
            string.IsNullOrWhiteSpace(maskedResponse) ? "[Empty]" : maskedResponse);

        await responseBody.CopyToAsync(originalResponseBodyStream);
    }

    private async Task<string> ReadRequestBody(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body, Encoding.UTF8, false, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    private string MaskSensitiveData(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return content;

        var patterns = new[]
        {
            @"(?<=""password""\s*:\s*"")[^""]+",
            @"(?<=""passwordConfirm""\s*:\s*"")[^""]+",
            @"(?<=""cardNumber""\s*:\s*"")[^""]+",
            @"(?<=""cvv""\s*:\s*"")[^""]+",
            @"(?<=""creditCard""\s*:\s*"")[^""]+",
            @"(?<=""secret""\s*:\s*"")[^""]+",
            @"(?<=""token""\s*:\s*"")[^""]+"
        };

        foreach (var pattern in patterns)
            content = Regex.Replace(content, pattern, "***MASKED***", RegexOptions.IgnoreCase);

        return content;
    }
}

public static class LoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<LoggingMiddleware>();
    }
}