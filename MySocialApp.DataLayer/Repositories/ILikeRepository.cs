using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public interface ILikeRepository : IGenericRepository<Like>
    {
        Task<bool> HasUserLikedPostAsync(int userId, int postId);
        Task<int> CountLikesByPostIdAsync(int postId);
    }
}

