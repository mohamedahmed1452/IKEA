using Mohamed.IKEA.DAL.Common.Enums;
using Mohamed.IKEA.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Models.Departments
{
	public class EmployeeToReturnDetailDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = null!;

		public int? Age { get; set; }

		public decimal Salary { get; set; }


		public string? Email { get; set; } = null!;
 
        public string Gender { get; set; } = null!;
		public string EmployeeType { get; set; } = null!;
		[Display(Name = "Is Active")]
		public bool IsActive { get; set; } = true;


		public string? Address { get; set; }

		
		[Display(Name = "Phone Number")]
		public string? PhoneNumber { get; set; } = null!;


		public DateOnly HiringDate { get; set; }



	}
}
