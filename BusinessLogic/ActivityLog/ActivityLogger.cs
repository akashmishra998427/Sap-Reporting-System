using DBlayer.ActivityLog;
using EntityClass.ActivityLog;

namespace BusinessLogic.ActivityLog
{
    public class ActivityLogger
    {
        private readonly LogDataAccess _logDataAccess;

        public ActivityLogger(LogDataAccess logDataAccess)
        {
            _logDataAccess = logDataAccess;
        }

        public async Task LogActivityAsync(UserActivityLogEntity log)
        {
            await _logDataAccess.InsertLogAsync(log);
        }
    }
}
