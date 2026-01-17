using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Helpers
{
    public static class LoggerHelper
    {
        public static void Log(SchoolDbContext context, string userName, string action, string result)
        {
            var logEntry = new LogEntry
            {
                UserName = userName,
                Action = action,
                Result = result,
                Timestamp = DateTime.Now
            };

            context.Logs.Add(logEntry);
            context.SaveChanges();
        }

        public static void LogError(SchoolDbContext context, string? userName, Exception ex)
        {
            var errorLog = new ErrorLog
            {
                UserName = userName,
                Message = ex.Message,
                StackTrace = ex.StackTrace ?? "",
                Timestamp = DateTime.Now
            };

            context.ErrorLogs.Add(errorLog);
            context.SaveChanges();
        }
    }
}
