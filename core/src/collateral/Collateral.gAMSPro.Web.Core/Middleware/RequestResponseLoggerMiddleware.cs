using Microsoft.AspNetCore.Http;
using Serilog;
using System.IO;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Middleware
{
    public class RequestResponseLoggerMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            // Backup the request body
            var requestBodyStream = new MemoryStream();
            await httpContext.Request.Body.CopyToAsync(requestBodyStream);
            requestBodyStream.Seek(0, SeekOrigin.Begin);

            // Read the request body
            string requestBody = new StreamReader(requestBodyStream).ReadToEnd();

            // Create a logger with the HttpMethod and Path properties
            var logger = Log.ForContext("HttpMethod", httpContext.Request.Method)
                            .ForContext("Path", httpContext.Request.Path);

            // Log the request information using the enriched logger
            logger.Information("HTTP Request: {@Info}", new
            {
                Method = httpContext.Request.Method,
                Path = httpContext.Request.Path,
                QueryString = httpContext.Request.QueryString,
                Body = requestBody
            });

            // Reset the request body stream position so the next middleware can read it
            requestBodyStream.Seek(0, SeekOrigin.Begin);
            httpContext.Request.Body = requestBodyStream;

            // Call the next middleware in the pipeline
            var originalBodyStream = httpContext.Response.Body;

            using (var responseBodyStream = new MemoryStream())
            {
                httpContext.Response.Body = responseBodyStream;

                await _next(httpContext);

                responseBodyStream.Seek(0, SeekOrigin.Begin);
                string responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
                responseBodyStream.Seek(0, SeekOrigin.Begin);

                // Copy the response back to the original stream
                await responseBodyStream.CopyToAsync(originalBodyStream);

                // Log the response information
                Log.Information("HTTP Response: {@Info}", new
                {
                    StatusCode = httpContext.Response.StatusCode,
                    Body = responseBody
                });
            }
        }
    }
}
