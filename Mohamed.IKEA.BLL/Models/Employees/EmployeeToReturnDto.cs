using Mohamed.IKEA.DAL.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Models.Departments
{
	public class EmployeeToReturnDto
	{
        public int Id { get; set; }
        public string Name { get; set; } = null!;

		public int? Age { get; set; }

		public decimal Salary { get; set; }
		public bool IsActive { get; set; } = true;




		public string? Email { get; set; } = null!;


		public string Gender { get; set; } = null!;
		public string EmployeeType { get; set; } = null!;

	}
}
