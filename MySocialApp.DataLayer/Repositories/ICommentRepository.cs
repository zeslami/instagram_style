using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public interface ICommentRepository : IGenericRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId);
        Task<int> CountCommentsByPostIdAsync(int postId);
    }
}

