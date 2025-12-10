using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Models.Departments
{
	public class CreateDepartmentDto
	{
        public string Name { get; set; } = null!;
		public string Code { get; set; } = null!;
		public string Description { get; set; } = null!;
		[Display(Name ="Date Of Creation")]
		public DateOnly CreationData { get; set; }
	}
}
