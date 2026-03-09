using System.Security.Cryptography;
using System.Text;

namespace Interview_Test.Middlewares;

public class AuthenMiddleware : IMiddleware
{
    private readonly IConfiguration _config;

    public AuthenMiddleware(IConfiguration config)
    {
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (context.Request.Method == "OPTIONS")
        {
            await next(context);
            return;
        }

        var apiKeyHeader = context.Request.Headers["x-api-key"].FirstOrDefault();
        if (string.IsNullOrEmpty(apiKeyHeader))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        // Implement validate x-api-key to authenticate the user here
        //throw new NotImplementedException();
        var storedHash = _config["ApiKey:Hash"];

        using var sha = SHA512.Create();
        var hash = Convert.ToHexString(
            sha.ComputeHash(Encoding.UTF8.GetBytes(apiKeyHeader))
        ).ToLower();

        if (hash != storedHash)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        await next(context);
    }
}