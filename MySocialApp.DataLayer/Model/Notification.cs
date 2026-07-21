using System;

namespace MySocialApp.DataLayer.Model
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ActorId { get; set; }

        // اضافه کردن = string.Empty برای رفع هشدار
        public string Type { get; set; } = string.Empty;

        public int EntityId { get; set; }

        // اضافه کردن = string.Empty برای رفع هشدار
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        // علامت سوال (?) جلوی User یعنی این فیلد می‌تواند نال باشد (Optional)
        public virtual User? User { get; set; }
    }
}
