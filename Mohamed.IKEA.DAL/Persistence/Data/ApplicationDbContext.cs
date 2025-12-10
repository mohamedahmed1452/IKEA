using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Mohamed.IKEA.DAL.Entities.Departments;
using Mohamed.IKEA.DAL.Entities.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mohamed.IKEA.DAL.Persistence.Data
{
	public class ApplicationDbContext: DbContext
	{
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option):base(option)
        {
            
        }
		
		public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
