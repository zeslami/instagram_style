using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public interface IUserRepository : IGenericRepository<User>
    {
        // متدهای خاص User در آینده اینجا اضافه می‌شوند
    }
}

