using Microsoft.AspNetCore.Diagnostics;
using RestApplication1.EFModel;
using System;

namespace RestApplication1
{
    
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IServiceProvider _serviceProvider;

        public GlobalExceptionHandler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception,CancellationToken cancellationToken)
        {
            var eventId = DateTime.UtcNow.Ticks;

            // Create a scope to get the Scoped DbContext
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<TreeDbContext>();

                var journalEntry = new JournalEntry
                {
                    EventId = eventId,
                    Text = $"Path: {httpContext.Request.Path}\nQuery: {httpContext.Request.QueryString}\nStack: {exception}",
                    CreatedAt = DateTime.UtcNow
                };

                dbContext.JournalEntry.Add(journalEntry);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            // Prepare the Response based on Exception Type
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            object responseBody;

            if (exception is SecureException secureEx)
            {
                responseBody = new
                {
                    type = "Secure",
                    id = eventId.ToString(),
                    data = new { message = secureEx.Message }
                };
            }
            else
            {
                responseBody = new
                {
                    type = "Exception",
                    id = eventId.ToString(),
                    data = new { message = $"Internal server error ID = {eventId}. For more information see Journal." }
                };
            }

            await httpContext.Response.WriteAsJsonAsync(responseBody, cancellationToken);

            return true;
        }
    }

}
