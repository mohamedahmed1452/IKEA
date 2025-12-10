using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mohamed.IKEA.DAL.Common.Enums;
using Mohamed.IKEA.DAL.Entities.Employees;

namespace Mohamed.IKEA.DAL.Persistence.Data.Configurations.Employees
{
	internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
	{
		public void Configure(EntityTypeBuilder<Employee> builder)
		{


			// Primary Key inherited from ModelBase (Id)

			// Name – Required, max length
			builder.Property(e => e.Name).HasColumnType("varchar(50)")
				   .IsRequired();

			// Salary with precision
			builder.Property(e => e.Salary)
				   .HasColumnType("decimal(18,2)");


			// Address – optional with length
			builder.Property(e => e.Address)
				   .HasColumnType("varchar(100)");



			builder.Property(e => e.CreatedOn).HasDefaultValueSql("GETUTCDATE()");
			//builder.Property(e => e.LastModifiedOn).HasComputedColumnSql("GETUTCDATE()");



			// Enums stored as integers
			builder.Property(e => e.Gender)
				   .HasConversion(
				(g => g.ToString()),
				(g => (Gender)Enum.Parse(typeof(Gender), g))
				);

			builder.Property(e => e.EmployeeType)
						.HasConversion(
				(e => e.ToString()),
				(e => (EmployeeType)Enum.Parse(typeof(EmployeeType), e))
				);

		}
	}
}
