using Hangfire;

namespace Core.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// Cron 表达式与常用计划封装（可直接复用 Hangfire.Cron 也可扩展自定义）
    /// </summary>
    public static class CronHelper
    {
        public static string EveryMinute => Cron.Minutely();
        public static string Every5Minutes => "*/5 * * * *";
        public static string Hourly => Cron.Hourly();
        public static string DailyAt(int hour, int minute = 0)
        {
            return Cron.Daily(hour, minute);
        }

        public static string Weekly(DayOfWeek dow, int hour, int minute = 0)
        {
            return Cron.Weekly(dow, hour, minute);
        }
    }
}

