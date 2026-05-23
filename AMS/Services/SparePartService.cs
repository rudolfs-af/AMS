using AMS.Data;
using AMS.Models.Warehouse;
using AMS.Models.Warehouse.SpareParts;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class SparePartService
	{
		private readonly AMSDbContext _context;
		private readonly CurrentUserService _currentUserService;

		public SparePartService(AMSDbContext context, CurrentUserService currentUserService)
		{
			_context = context;
			_currentUserService = currentUserService;
		}

		private string CurrentUsername =>
			_currentUserService.CurrentUser?.Username ?? "Unknown";

		public List<SparePart> GetAll()
		{
			return _context.SpareParts
				.Include(p => p.SparePartType)
				.Include(p => p.WarehouseLocation)
				.ToList();
		}

		public void Create(SparePart part)
		{
			_context.SpareParts.Add(part);
			_context.SaveChanges();
		}

		public void Update(SparePart part)
		{
			_context.SpareParts.Update(part);
			_context.SaveChanges();
		}

		public void Receive(SparePart part)
		{
			part.Status = SparePartStatus.InStock;

			_context.SpareParts.Add(part);
			_context.SaveChanges();

			var history = new SparePartHistory
			{
				SparePartId = part.Id,
				ActionType = SparePartActionType.Received,
				Date = DateTime.Now,
				ConditionAfter = part.Condition,
				Notes = string.Empty,
				ChangedByUsername = CurrentUsername
			};

			_context.SparePartHistories.Add(history);
			_context.SaveChanges();
		}

		public void ChangeCondition(int sparePartId, SparePartCondition newCondition, int? maintenanceTaskId = null, string notes = null)
		{
			var part = _context.SpareParts.FirstOrDefault(p => p.Id == sparePartId);

			if (part == null)
				throw new Exception("Spare part not found");

			part.Condition = newCondition;

			var history = new SparePartHistory
			{
				SparePartId = sparePartId,
				ActionType = SparePartActionType.ConditionChanged,
				Date = DateTime.Now,
				MaintenanceTaskId = maintenanceTaskId,
				Notes = notes ?? string.Empty,
				ChangedByUsername = CurrentUsername,
				ConditionAfter = newCondition
			};

			_context.SparePartHistories.Add(history);
			_context.SaveChanges();
		}

		public void ChangeStatus(int sparePartId, SparePartStatus newStatus, int? maintenanceTaskId = null, string notes = null)
		{
			var part = _context.SpareParts.FirstOrDefault(p => p.Id == sparePartId);

			if (part == null)
				throw new Exception("Spare part not found");

			part.Status = newStatus;

			var actionType = newStatus switch
			{
				SparePartStatus.InStock => SparePartActionType.Received,
				SparePartStatus.Reserved => SparePartActionType.Assigned,
				SparePartStatus.Installed => SparePartActionType.Installed,
				SparePartStatus.Removed => SparePartActionType.Removed,
				_ => SparePartActionType.Assigned
			};

			var history = new SparePartHistory
			{
				SparePartId = sparePartId,
				ActionType = actionType,
				Date = DateTime.Now,
				MaintenanceTaskId = maintenanceTaskId,
				Notes = notes ?? string.Empty,
				ChangedByUsername = CurrentUsername,
				ConditionAfter = part.Condition
			};

			_context.SparePartHistories.Add(history);
			_context.SaveChanges();
		}

		public bool CanAssign(int sparePartId)
		{
			var part = _context.SpareParts
				.AsNoTracking()
				.FirstOrDefault(p => p.Id == sparePartId);

			if (part == null)
				return false;

			return part.Condition != SparePartCondition.Red
				   && part.Status == SparePartStatus.InStock;
		}

		public void AssignToMaintenanceTask(int sparePartId, int maintenanceTaskId)
		{
			if (!CanAssign(sparePartId))
				throw new Exception("Part is not assignable");

			var alreadyAssigned = _context.SparePartAssignments
				.Any(a => a.SparePartId == sparePartId && a.MaintenanceTaskId == maintenanceTaskId);

			if (alreadyAssigned)
				throw new Exception("Spare part already assigned to this task");

			var assignment = new SparePartAssignment
			{
				SparePartId = sparePartId,
				MaintenanceTaskId = maintenanceTaskId,
				AssignedDate = DateTime.Now
			};

			var part = _context.SpareParts.First(p => p.Id == sparePartId);
			part.Status = SparePartStatus.Reserved;

			var history = new SparePartHistory
			{
				SparePartId = sparePartId,
				ActionType = SparePartActionType.Assigned,
				Date = DateTime.Now,
				MaintenanceTaskId = maintenanceTaskId,
				ConditionAfter = part.Condition,
				Notes = string.Empty,
				ChangedByUsername = CurrentUsername
			};

			_context.SparePartAssignments.Add(assignment);
			_context.SparePartHistories.Add(history);
			_context.SaveChanges();
		}
	}
}