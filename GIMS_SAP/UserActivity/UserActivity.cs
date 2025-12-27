using BusinessLogic.ActivityLog;
using EntityClass.ActivityLog;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace GIMS_SAP.UserActivity
{
    public class UserActivity : IAsyncActionFilter
    {
        private readonly ActivityLogger _logger;

        public UserActivity(ActivityLogger logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;

            var ipAddress = GetClientIpAddress(httpContext);

            var log = new UserActivityLogEntity
            {
                EmployeeCode = GetSessionValue(httpContext, "EmployeeCode"),
                PageUrl = httpContext.Request.Path,
                ControllerName = context.RouteData.Values["controller"]?.ToString(),
                ActionName = context.RouteData.Values["action"]?.ToString(),
                HttpMethod = httpContext.Request.Method,
                Parameters = JsonConvert.SerializeObject(context.ActionArguments),
                IPAddress = ipAddress,
                UserRoal = GetSessionValue(httpContext, "UserRole"),
                UserName = GetSessionValue(httpContext, "UserName")
            };

            _ = Task.Run(async () =>
            {
                try
                {
                    await _logger.LogActivityAsync(log);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Logging failed: {ex.Message}");
                }
            });

            await next();
        }

        private string GetClientIpAddress(HttpContext httpContext)
        {
            string ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrEmpty(ip))
            {
                ip = ip.Split(',').FirstOrDefault()?.Trim();
            }

            if (string.IsNullOrEmpty(ip))
            {
                ip = httpContext.Connection.RemoteIpAddress?.ToString();
            }

            return ip ?? "Unknown";
        }

        private string GetSessionValue(HttpContext httpContext, string SessionProperty)
        {
            var employeeCode = httpContext.Session.GetString(SessionProperty);

            if (string.IsNullOrEmpty(employeeCode))
            {
                return "Anonymous";
            }

            return employeeCode;
        }
    }
}