using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public interface IPostRepository : IGenericRepository<Post>
    {
        // متدهای خاص Post در آینده اینجا اضافه می‌شوند
    }
}
