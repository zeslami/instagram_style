using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Linq.Expressions;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public IQueryable<TEntity> Query()
    {
        return _dbSet.AsQueryable();
    }


    public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null, string includeProperties = null)
    {
        // برای جلوگیری از Timeout در حالت بدون صفحه‌بندی
        _context.Database.SetCommandTimeout(120);

        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
        }

        return query.ToList();
    }

    // متد جداگانه برای صفحه‌بندی پست‌ها
    public IEnumerable<TEntity> GetAllPaged(
        Expression<Func<TEntity, bool>> filter = null,
        string includeProperties = null,
        int page = 1,
        int pageSize = 50)
    {
        _context.Database.SetCommandTimeout(120);

        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
        }

        var skip = (page - 1) * pageSize;
        return query
            .OrderByDescending(e => EF.Property<DateTime>(e, "CreatedAt")) // آخرین‌ها اول
            .Skip(skip)
            .Take(pageSize)
            .ToList();
    }







    TEntity IGenericRepository<TEntity>.Get(object id, string includeProperties) => _dbSet.Find(id);
   

    void IGenericRepository<TEntity>.Insert(TEntity entity) => _dbSet.Add(entity);
    

    void IGenericRepository<TEntity>.Update(TEntity entity) => _dbSet.Update(entity);


    void IGenericRepository<TEntity>.Delete(TEntity entity) => _dbSet.Remove(entity);
   

    void IGenericRepository<TEntity>.DeleteByID(object id)
    {
        var entity = _dbSet.Find(id);
        if (entity != null)
            _dbSet.Remove(entity);
    }
}
=======
//using MySocialApp.DataLayer.Interfaces;
using MySocialApp.DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null, string includeProperties = null)
        {
            IQueryable<TEntity> query = _dbSet;
            if (filter != null)
                query = query.Where(filter);

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return query.ToList();
        }

        public TEntity Get(object id, string includeProperties = null) => _dbSet.Find(id);

        public bool Insert(TEntity entity)
        {
            _dbSet.Add(entity);
            return _context.SaveChanges() > 0;
        }

        public bool Update(TEntity entity)
        {
            _dbSet.Update(entity);
            return _context.SaveChanges() > 0;
        }

        public bool Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
            return _context.SaveChanges() > 0;
        }

        public bool DeleteByID(object id)
        {
            var entity = _dbSet.Find(id);
            if (entity == null) return false;
            _dbSet.Remove(entity);
            return _context.SaveChanges() > 0;
        }
    }
}

>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
