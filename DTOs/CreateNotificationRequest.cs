namespace WeatherNotificationApi.DTOs
{
    public class CreateNotificationRequest
    {
        public int UserId { get; set; }
        public bool? IsRainPreferred { get; set; }
        public int? TempGreaterThan { get; set; }
        public int? TempLessThan { get; set; }
        public bool DailyNotification { get; set; }
        public String? City { get; set; }
        public TimeSpan? NotificationTime { get; set; }
    }
}
