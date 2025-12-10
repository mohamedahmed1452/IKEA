using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.DAL.Entities.Departments;
using Mohamed.IKEA.DAL.Entities.Employees;
using Mohamed.IKEA.DAL.Persistence.Data;
using Mohamed.IKEA.DAL.Persistence.Repositories._Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Persistence.Repositories.Employees
{
	public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
	{
		public EmployeeRepository(ApplicationDbContext dbContext) : base(dbContext)
		{

		}

	}
}
