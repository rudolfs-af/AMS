using AMS.Data;
using AMS.Models.Warehouse.Locations;
using System.Linq;

namespace AMS.Services
{
	public class WarehouseLocationService
	{
		private readonly AMSDbContext _context;

		public WarehouseLocationService(AMSDbContext context)
		{
			_context = context;
		}

		public List<WarehouseLocation> GetAll()
		{
			return _context.WarehouseLocations
				.OrderBy(l => l.Code)
				.ToList();
		}

		public void Create(WarehouseLocation location)
		{
			_context.WarehouseLocations.Add(location);
			_context.SaveChanges();
		}

		public void Update(WarehouseLocation location)
		{
			_context.WarehouseLocations.Update(location);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var loc = _context.WarehouseLocations.FirstOrDefault(l => l.Id == id);
			if (loc == null) return;

			_context.WarehouseLocations.Remove(loc);
			_context.SaveChanges();
		}
	}
}