using System;
using System.Collections.Generic;
using System.Linq;

namespace UncleAuto.Helpers
{
    public class TimeHelper
    {
        public static string FormatTimeAgo(DateTime addedTime)
        {
            var timeSpan = DateTime.Now - addedTime;

            // Under a minute (or slightly in the future when server and database clocks differ)
            if (timeSpan.TotalMinutes < 1)
            {
                return "just now";
            }
            else if (timeSpan.TotalMinutes < 60)
            {
                return $"{timeSpan.Minutes} minute{(timeSpan.Minutes == 1 ? "" : "s")} ago";
            }
            else if (timeSpan.TotalHours < 24)
            {
                return $"{timeSpan.Hours} hour{(timeSpan.Hours == 1 ? "" : "s")} ago";
            }
            else if (timeSpan.TotalDays < 7)
            {
                return $"{timeSpan.Days} day{(timeSpan.Days == 1 ? "" : "s")} ago";
            }
            else
            {
                return addedTime.ToString("yyyy-MM-dd");
            }
        }
    }
}