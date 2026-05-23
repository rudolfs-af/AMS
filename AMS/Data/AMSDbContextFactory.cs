using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AMS.Data
{
	public class AMSDbContextFactory : IDesignTimeDbContextFactory<AMSDbContext>
	{
		public AMSDbContext CreateDbContext(string[] args)
		{
			var optionsBuilder = new DbContextOptionsBuilder<AMSDbContext>();

			optionsBuilder.UseSqlServer(
				"Server=(localdb)\\MSSQLLocalDB;Database=AMS_DB;Trusted_Connection=True;");

			return new AMSDbContext(optionsBuilder.Options);
		}
	}
}
