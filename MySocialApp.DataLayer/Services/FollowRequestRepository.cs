using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MySocialApp.DataLayer.Repositories;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class FollowRequestRepository : GenericRepository<FollowRequest>, IFollowRequestRepository
    {
        public FollowRequestRepository(AppDbContext context) : base(context) { }
    }
}

