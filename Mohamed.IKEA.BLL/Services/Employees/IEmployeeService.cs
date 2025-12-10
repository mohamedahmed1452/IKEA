using Mohamed.IKEA.BLL.Models.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Services.Employees
{
	public interface IEmployeeService
	{
		IEnumerable<EmployeeToReturnDto> GetAllEmployee();
		EmployeeToReturnDetailDto GetEmployeeById(int id);
		int CreateEmployee(CreateEmployeeDto employeeDto);
		int UpdateEmployee(UpdateEmployeeDto employeeDto);
		bool DeleteEmployee(int id);

	}
}
