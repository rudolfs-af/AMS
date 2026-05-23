using AMS.Data;
using AMS.Models.Warehouse.Items;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AMS.Services
{
	public class ToolService
	{
		private readonly AMSDbContext _context;

		public ToolService(AMSDbContext context)
		{
			_context = context;
		}

		public List<Tool> GetAll(bool includeInactive)
		{
			var query = _context.Tools
				.Include(t => t.WarehouseLocation)
				.Include(t => t.ToolType)
				.Include(t => t.MaintenanceToolAssignments)
					.ThenInclude(a => a.MaintenanceTask)
				.AsQueryable();

			if (!includeInactive)
				query = query.Where(t => t.IsActive);

			return query.ToList();
		}

		public void Create(Tool tool)
		{
			if (tool.ToolTypeId <= 0)
				throw new Exception("Select Tool Type");

			_context.Tools.Add(tool);
			_context.SaveChanges();
		}

		public void Update(Tool tool)
		{
			_context.Tools.Update(tool);
			_context.SaveChanges();
		}

		public void SetActive(int id, bool isActive)
		{
			var t = _context.Tools.FirstOrDefault(x => x.Id == id);
			if (t == null) return;

			t.IsActive = isActive;
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var t = _context.Tools.FirstOrDefault(x => x.Id == id);
			if (t == null) return;

			_context.Tools.Remove(t);
			_context.SaveChanges();
		}

		public bool IsToolUsable(int toolId, bool isOverrideAllowed)
		{
			var tool = _context.Tools.FirstOrDefault(t => t.Id == toolId);

			if (tool == null)
				return false;

			if (!tool.IsActive)
				return false;

			// Overdue check
			if (tool.CalibrationDueDate != null &&
				tool.CalibrationDueDate < DateTime.Now)
			{
				return isOverrideAllowed;
			}

			return true;
		}

		public bool IsOverdue(int toolId)
		{
			var tool = _context.Tools.FirstOrDefault(t => t.Id == toolId);

			if (tool == null)
				return false;

			return tool.CalibrationDueDate != null &&
				   tool.CalibrationDueDate < DateTime.Now;
		}
	}
}