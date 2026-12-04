using Microsoft.Maui.Platform;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;
using Project26.Models;

namespace Project26.ModelsLogic
{
    internal class PushNotification(string title, string subtitle, string description,Color color, DateTimeOffset notifyTimeOffset, TimeSpan? notifyRepeatInterval) : PushNotificationModel(title, subtitle, description,color, notifyTimeOffset, notifyRepeatInterval)
    {
        protected override int Argb => _color.ToPlatform().ToArgb();

        public override void ShowNotification()
        {
            System.Diagnostics.Debug.WriteLine($"ARGB: #{this.Argb:X8}");
            NotificationRequest notificationRequest = new()
            {
                NotificationId = _id++,
                Title = _title,
                Subtitle = _subtitle,
                Description = _description,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = _notifyTimeOffset,
                    NotifyRepeatInterval = _notifyRepeatInterval
                },
                Android = new AndroidOptions
                {
                    Color = new AndroidColor { Argb = this.Argb },
                    Colorized = true,
                }
            };
            LocalNotificationCenter.Current.Show(notificationRequest);
        }
    }
}
