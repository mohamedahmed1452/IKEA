using Mohamed.IKEA.DAL.Entities;
using Mohamed.IKEA.DAL.Entities.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Persistence.Repositories._Generic
{
	public interface IGenericRepository<T>  where T : ModelBase
	{
		//	//contains on 5 behaviours
		IEnumerable<T> GetAll(bool withAsNoTracking = true);
		IQueryable<T> GetAllAsQueryable();
		T Get(int id);
		int Add(T entity);
		int Update(T entity);
		int Delete(T entity);



	}
}
