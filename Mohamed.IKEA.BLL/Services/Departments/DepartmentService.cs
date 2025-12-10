using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.BLL.Models.Departments;
using Mohamed.IKEA.DAL.Entities.Departments;
using Mohamed.IKEA.DAL.Persistence.Repositories._Generic;
using Mohamed.IKEA.DAL.Persistence.Repositories.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Services.Departments
{
	public class DepartmentService : IDepartmentService
	{
		private readonly IGenericRepository<Department> departmentRepository;


		public DepartmentService(IGenericRepository<Department> departmentRepository)
        {
			this.departmentRepository = departmentRepository;
		}
        public int CreateDepartment(CreateDepartmentDto departmentDto)
		{
			var dept = new Department()
			{
				Name = departmentDto.Name,
				Description = departmentDto.Description,
				CreationData = departmentDto.CreationData,
				Code = departmentDto.Code,
				CreatedBy =1,
				//CreatedOn
				LastModifiedBy = 1,
				LastModifiedOn = DateTime.UtcNow
			};
			return departmentRepository.Add(dept);
		}
		public int UpdateDepartment(UpdateDepartmentDto departmentDto)
		{
			var dept = new Department()
			{
				Id=departmentDto.Id,
				Name = departmentDto.Name,
				Description = departmentDto.Description,
				CreationData = departmentDto.CreationData,
				Code = departmentDto.Code,
				CreatedBy = 1,
				//CreatedOn
				LastModifiedBy = 1,
				LastModifiedOn = DateTime.UtcNow
			};
			return departmentRepository.Update(dept);
		}


		public bool DeleteDepartment(int id)
		{
			return departmentRepository.Get(id) is Department department &&
				   departmentRepository.Delete(department) > 0;

		}

		public IEnumerable<DepartmentToReturnDto> GetAllDepartment()
		{
			return departmentRepository.GetAllAsQueryable().Select(d =>
				new DepartmentToReturnDto()
				{
					Id = d.Id,
					Code = d.Code,
					Name = d.Name,
					Description = d.Description,
					CreationData = d.CreationData,

				}).AsNoTracking().ToList();


		}

		public DepartmentToReturnDetailDto GetDepartmentById(int id)
		{
			var dept = departmentRepository.Get(id);
			return dept is not null ? new DepartmentToReturnDetailDto()
			{
				Id = dept.Id,
				Code = dept.Code,
				Name = dept.Name,
				Description = dept.Description,
				CreationData = dept.CreationData,
				CreatedBy = dept.CreatedBy,
				CreatedOn = dept.CreatedOn,
				LastModifiedBy = dept.LastModifiedBy,
				LastModifiedOn = dept.LastModifiedOn,
			} :null!;
		}

	}
}
