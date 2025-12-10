using Mohamed.IKEA.DAL.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.BLL.Models.Departments
{
	public class UpdateEmployeeDto
	{
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
		[StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
		public string Name { get; set; } = null!;

		[Range(22, 30, ErrorMessage = "Age must be between 18 and 60")]
		public int? Age { get; set; }

		[Range(1000, 50000, ErrorMessage = "Salary must be between 1000 and 50000")]
		public decimal Salary { get; set; }

		[Display(Name = "Is Active")]
		public bool IsActive { get; set; } = true;

		[StringLength(250)]
		[RegularExpression(@"^\d+-[\w\s]+-[\w\s]+-[\w\s]+$",
			ErrorMessage = "Address must be in format: 123-Street-City-Country")]
		public string? Address { get; set; }

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Invalid email format")]
		public string? Email { get; set; } = null!;

		[Required(ErrorMessage = "Phone Number is required")]
		[RegularExpression(@"^(01)[0-9]{9}$",
			ErrorMessage = "Phone must be a valid Egyptian number like 010xxxxxxxx")]
		[Display(Name = "Phone Number")]
		public string? PhoneNumber { get; set; } = null!;

		[Required(ErrorMessage = "Hiring date is required")]
		public DateOnly HiringDate { get; set; }

		[Required(ErrorMessage = "Gender is required")]
		public Gender Gender { get; set; }

		[Required(ErrorMessage = "Employee Type is required")]
		public EmployeeType EmployeeType { get; set; }
	}
}
