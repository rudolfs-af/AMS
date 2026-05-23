using AMS.Data;
using AMS.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class WorkTaskService
	{
		private readonly AMSDbContext _context;

		public WorkTaskService(AMSDbContext context)
		{
			_context = context;
		}

		public List<WorkTask> GetAll()
		{
			return _context.WorkTasks
				.Include(w => w.AircraftModel)
				.ToList();
		}

		public void Create(WorkTask workTask)
		{
			_context.WorkTasks.Add(workTask);
			_context.SaveChanges();
		}
	}
}