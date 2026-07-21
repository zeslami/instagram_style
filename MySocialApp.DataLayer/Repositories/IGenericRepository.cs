using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace MySocialApp.DataLayer
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null, string includeProperties = null);
        TEntity Get(object id, string includeProperties = null);
<<<<<<< HEAD

        void Insert(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        void DeleteByID(object id);
        IQueryable<TEntity> Query();
=======
        bool Insert(TEntity entity);
        bool Update(TEntity entity);
        bool Delete(TEntity entity);
        bool DeleteByID(object id);
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    }
}
