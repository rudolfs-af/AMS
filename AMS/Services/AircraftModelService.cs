using AMS.Data;
using AMS.Models.Aircraft;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class AircraftModelService
	{
		private readonly AMSDbContext _context;

		public AircraftModelService(AMSDbContext context)
		{
			_context = context;
		}

		public List<AircraftModel> GetAll()
		{
			return _context.AircraftModels.ToList();
		}

		public void Create(AircraftModel model)
		{
			_context.AircraftModels.Add(model);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var model = _context.AircraftModels.Find(id);
			if (model == null) return;

			_context.AircraftModels.Remove(model);
			_context.SaveChanges();
		}
	}
}