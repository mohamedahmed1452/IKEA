using Microsoft.EntityFrameworkCore;
using Mohamed.IKEA.DAL.Entities.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mohamed.IKEA.DAL.Persistence.Data.Configurations.Departments
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
	{
		public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
		{
			builder.Property(d => d.Id).UseIdentityColumn(10,10);
			builder.Property(d => d.Name).HasColumnType("varchar(50)").IsRequired();
			builder.Property(d=>d.Code).HasColumnType("varchar(20)").IsRequired();
			builder.Property(e => e.CreatedOn).HasDefaultValueSql("GETUTCDATE()");
			//builder.Property(e => e.LastModifiedOn).HasComputedColumnSql("GETUTCDATE()");


		}
	}
}
