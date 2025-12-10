using Mohamed.IKEA.DAL.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Entities.Employees
{
	public class Employee : ModelBase
	{


		public string Name { get; set; } = null!;

		public int? Age { get; set; }




		public decimal Salary { get; set; }


		public bool IsActive { get; set; } = true;

		public string? Address { get; set; }


		public string? Email { get; set; } = null!;


		public string? PhoneNumber { get; set; } = null!;


		public DateOnly HiringDate { get; set; }

		public Gender Gender { get; set; }
		public EmployeeType EmployeeType { get; set; }








	}


}
