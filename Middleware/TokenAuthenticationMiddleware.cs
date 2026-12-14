using System.Security.Cryptography;
using System.Text;

namespace TechHive.UserManagementApi.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public TokenAuthenticationMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Allow the health check without authentication.
            if (context.Request.Path.Equals(
                "/api/health",
                StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var configuredToken =
                _configuration["Authentication:ApiToken"];

            // Fail closed if the server token is not configured.
            if (string.IsNullOrWhiteSpace(configuredToken))
            {
                context.Response.StatusCode = 503;

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Authentication service unavailable."
                });

                return;
            }

            var authorization =
                context.Request.Headers.Authorization.ToString();

            const string bearerPrefix = "Bearer ";

            if (!authorization.StartsWith(
                bearerPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                await Unauthorized(context);
                return;
            }

            var providedToken =
                authorization[bearerPrefix.Length..].Trim();

            var expectedBytes = Encoding.UTF8.GetBytes(configuredToken);
            var providedBytes = Encoding.UTF8.GetBytes(providedToken);

            bool validToken =
                expectedBytes.Length == providedBytes.Length &&
                CryptographicOperations.FixedTimeEquals(
                    expectedBytes,
                    providedBytes
                );

            if (!validToken)
            {
                await Unauthorized(context);
                return;
            }

            await _next(context);
        }

        private static async Task Unauthorized(HttpContext context)
        {
            context.Response.StatusCode = 401;
            context.Response.Headers.WWWAuthenticate = "Bearer";

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized. Invalid or missing token."
            });
        }
    }
}