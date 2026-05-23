using AMS.Data;
using AMS.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class WorkPackageService
	{
		private readonly AMSDbContext _context;

		public WorkPackageService(AMSDbContext context)
		{
			_context = context;
		}

		public List<WorkPackage> GetAll()
		{
			return _context.WorkPackages
				.Include(wp => wp.AircraftModel)
				.Include(wp => wp.WorkTasks)
				.ToList();
		}

		public void Create(WorkPackage wp)
		{
			_context.WorkPackages.Add(wp);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var wp = _context.WorkPackages.Find(id);
			if (wp == null) return;

			_context.WorkPackages.Remove(wp);
			_context.SaveChanges();
		}
	}
}