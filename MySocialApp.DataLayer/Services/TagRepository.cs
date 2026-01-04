using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MySocialApp.DataLayer.Repositories;
using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context) { }
    }
}

