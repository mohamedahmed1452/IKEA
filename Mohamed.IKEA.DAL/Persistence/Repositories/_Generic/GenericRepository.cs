using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.DAL.Entities;
using Mohamed.IKEA.DAL.Entities.Departments;
using Mohamed.IKEA.DAL.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Persistence.Repositories._Generic
{
	public class GenericRepository<T> : IGenericRepository<T> where T : ModelBase
	{
		private protected readonly ApplicationDbContext dbContext;

		public GenericRepository(ApplicationDbContext dbContext)
        {
			this.dbContext = dbContext;
		}
        public int Add(T entity)
		{
			dbContext.Set<T>().Add(entity);
			return dbContext.SaveChanges();
		}

		public int Delete(T entity)
		{
			entity.IsDeleted = true;
			dbContext.Set<T>().Update(entity);
			return dbContext.SaveChanges();

		}

		public T Get(int id)
		{
			return  dbContext.Set<T>().Find(id)! ;
		}

		public IEnumerable<T> GetAll(bool withAsNoTracking = true)
		{
			if (withAsNoTracking) return dbContext.Set<T>().Where(t=>!t.IsDeleted).AsNoTracking().ToList();
			return dbContext.Set<T>().Where(t => !t.IsDeleted).ToList();
		}

		public IQueryable<T> GetAllAsQueryable()
		{
			return dbContext.Set<T>().Where(t=>!t.IsDeleted);

		}

		public int Update(T entity)
		{
			
			dbContext.Set<T>().Update(entity);
			return dbContext.SaveChanges();
		}
	}
}
