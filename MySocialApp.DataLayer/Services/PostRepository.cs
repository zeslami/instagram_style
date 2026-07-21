using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MySocialApp.DataLayer.Repositories;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(AppDbContext context) : base(context) { }
<<<<<<< HEAD


=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    }
}

