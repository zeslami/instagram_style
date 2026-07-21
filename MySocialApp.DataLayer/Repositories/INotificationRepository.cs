using System;
using System.Collections.Generic;
using System.Linq;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        // در صورت نیاز می‌توان متدهای اختصاصی Notification اینجا اضافه کرد
        // مثال:
        // IEnumerable<Notification> GetUnreadNotifications(int userId);
    }
}




