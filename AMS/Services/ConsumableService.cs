using AMS.Data;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.Locations;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AMS.Services
{
	public class ConsumableService
	{
		private readonly AMSDbContext _context;

		public ConsumableService(AMSDbContext context)
		{
			_context = context;
		}

		public List<ConsumableItem> GetAll(bool includeInactive)
		{
			var query = _context.Consumables
				.Include(c => c.WarehouseLocation)
				.AsQueryable();

			if (!includeInactive)
				query = query.Where(c => c.IsActive);

			return query.ToList();
		}

		public List<WarehouseLocation> GetLocations()
		{
			return _context.WarehouseLocations.ToList();
		}

		public void Create(ConsumableItem item)
		{
			_context.Consumables.Add(item);
			_context.SaveChanges();
		}

		public void Update(ConsumableItem item)
		{
			_context.Consumables.Update(item);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var item = _context.Consumables.FirstOrDefault(c => c.Id == id);

			if (item == null)
				return;

			_context.Consumables.Remove(item);
			_context.SaveChanges();
		}

		public void SetActive(int id, bool isActive)
		{
			var item = _context.Consumables.FirstOrDefault(c => c.Id == id);

			if (item == null)
				return;

			item.IsActive = isActive;
			_context.SaveChanges();
		}
	}
}