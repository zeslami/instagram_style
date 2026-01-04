using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
//using MySocialApp.DataLayer.Repositories;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId)
        {
            return await _dbSet.Where(c => c.PostId == postId).ToListAsync();
        }

        public async Task<int> CountCommentsByPostIdAsync(int postId)
        {
            return await _dbSet.CountAsync(c => c.PostId == postId);
        }
    }
}
