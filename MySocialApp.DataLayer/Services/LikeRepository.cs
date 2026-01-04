using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
//using MySocialApp.DataLayer.Interfaces;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class LikeRepository : GenericRepository<Like>, ILikeRepository
    {
        public LikeRepository(AppDbContext context) : base(context) { }

        public async Task<bool> HasUserLikedPostAsync(int userId, int postId)
        {
            return await _dbSet.AnyAsync(l => l.UserId == userId && l.PostId == postId);
        }

        public async Task<int> CountLikesByPostIdAsync(int postId)
        {
            return await _dbSet.CountAsync(l => l.PostId == postId);
        }
    }
}

