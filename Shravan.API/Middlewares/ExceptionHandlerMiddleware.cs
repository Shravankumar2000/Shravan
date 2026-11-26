using System.Net;

namespace Shravan.API.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger, RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var errorid = Guid.NewGuid();

                //log the exception details with a unique error ID

                logger.LogError(ex, $"{errorid} : {ex.Message}");

                //Return a custom error response to the client
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";


                var errorResponse = new
                {
                    id = errorid,
                    ErrorMessage = "An unexpected error occurred. Please try again later." 
                };

                await httpContext.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
