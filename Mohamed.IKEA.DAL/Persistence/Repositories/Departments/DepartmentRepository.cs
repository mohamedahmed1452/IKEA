using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.DAL.Entities.Departments;
using Mohamed.IKEA.DAL.Persistence.Data;
using Mohamed.IKEA.DAL.Persistence.Repositories._Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Persistence.Repositories.Departments
{
	public class DepartmentRepository :GenericRepository<Department> ,IDepartmentRepository
	{

		public DepartmentRepository(ApplicationDbContext dbContext):base(dbContext)
        {

		
		}

		public int DeleteEnforce(Department entity)
		{
			dbContext.Departments.Update(entity);
			return dbContext.SaveChanges();
		}
	}
}
