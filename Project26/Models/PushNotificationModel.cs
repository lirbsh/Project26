namespace Project26.Models
{
    internal abstract class PushNotificationModel(string title,string subtitle,string description, Color color, DateTimeOffset notifyTimeOffset,TimeSpan? notifyRepeatInterval)
    {
        protected static int _id = 1;
        protected string _title = title;
        protected string _subtitle = subtitle;
        protected string _description = description;
        protected Color _color = color;
        protected abstract int Argb { get; }
        protected DateTimeOffset _notifyTimeOffset = notifyTimeOffset;
        protected TimeSpan? _notifyRepeatInterval = notifyRepeatInterval;
        public abstract void ShowNotification();        
    }
}

