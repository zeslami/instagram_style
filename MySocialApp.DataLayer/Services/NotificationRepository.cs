using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class NotificationRepository
        : GenericRepository<Notification>, INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        // اگر بعداً بخواهی متد اختصاصی اضافه کنی اینجا اضافه می‌شود
    }
}
