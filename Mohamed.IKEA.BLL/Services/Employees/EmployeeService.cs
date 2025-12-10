using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.BLL.Models.Departments;
using Mohamed.IKEA.DAL.Entities.Employees;
using Mohamed.IKEA.DAL.Persistence.Repositories._Generic;
using Mohamed.IKEA.DAL.Persistence.Repositories.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Services.Employees
{
	public class EmployeeService : IEmployeeService
	{
		private readonly IGenericRepository<Employee> employeeRepository;

		public EmployeeService(IGenericRepository<Employee> employeeRepository)
        {
			this.employeeRepository = employeeRepository;
		}
       

		public int CreateEmployee(CreateEmployeeDto employeeDto)
		{
			var emp = new Employee()
			{
				Name = employeeDto.Name,
				Email = employeeDto.Email,
				PhoneNumber = employeeDto.PhoneNumber,
				Salary = employeeDto.Salary,
				CreatedBy = 1,
				LastModifiedBy = 1,
				LastModifiedOn = DateTime.UtcNow,
				Age = employeeDto.Age,
				Address = employeeDto.Address,
				CreatedOn = DateTime.UtcNow,
				EmployeeType = employeeDto.EmployeeType,
				Gender = employeeDto.Gender,
				HiringDate = employeeDto.HiringDate,
				IsActive = employeeDto.IsActive,

			};
			return employeeRepository.Add(emp);
		}


		public bool DeleteEmployee(int id)
		{
			return employeeRepository.Get(id) is Employee employee &&
				   employeeRepository.Delete(employee) > 0;
		}


		public IEnumerable<EmployeeToReturnDto> GetAllEmployee()
		{
			return employeeRepository.GetAllAsQueryable().Select(
				e => new EmployeeToReturnDto
				{
					Id = e.Id,
					Name = e.Name,
					Email = e.Email,
					Salary = e.Salary,
					Age = e.Age,
					IsActive = e.IsActive,
					EmployeeType = e.EmployeeType.ToString(),
					Gender = e.Gender.ToString(),
				}
				).AsNoTracking().ToList();

		}

		

		public EmployeeToReturnDetailDto GetEmployeeById(int id)
		{
			var emp = employeeRepository.Get(id);

			return emp is not null?  new EmployeeToReturnDetailDto
			{
				Age= emp.Age,
				Address = emp.Address,
				Email = emp.Email,
				Salary = emp.Salary,
				Gender=emp.Gender.ToString(),
				EmployeeType = emp.EmployeeType.ToString(),
				HiringDate = emp.HiringDate,
				Id = emp.Id,
				IsActive = emp.IsActive,
				Name = emp.Name,
				PhoneNumber = emp.PhoneNumber,
			}:null!;
		}

	

		public int UpdateEmployee(UpdateEmployeeDto employeeDto)
		{
			var emp=new Employee()
			{
				Id = employeeDto.Id,
				Name = employeeDto.Name,
				Email = employeeDto.Email,
				PhoneNumber = employeeDto.PhoneNumber,
				Salary = employeeDto.Salary,
				Age = employeeDto.Age,
				Address = employeeDto.Address,
				Gender=employeeDto.Gender,
				EmployeeType = employeeDto.EmployeeType,
				HiringDate = employeeDto.HiringDate,
				IsActive = employeeDto.IsActive,
				CreatedBy = 1,
				LastModifiedBy = 1,
				LastModifiedOn = DateTime.UtcNow,
				CreatedOn = DateTime.UtcNow,
			};
			return employeeRepository.Update(emp);
		}
	}
}
