using Mohamed.IKEA.BLL.Models.Departments;
using Mohamed.IKEA.DAL.Entities.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Services.Departments
{
	public interface IDepartmentService
	{
		IEnumerable<DepartmentToReturnDto> GetAllDepartment();
		DepartmentToReturnDetailDto GetDepartmentById(int id);
		int CreateDepartment(CreateDepartmentDto departmentDto);
		int UpdateDepartment(UpdateDepartmentDto departmentDto);
		bool DeleteDepartment(int id);
	}
}
