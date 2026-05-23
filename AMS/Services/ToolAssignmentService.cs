using AMS.Data;
using AMS.Models.Maintenance;
using AMS.Models.Warehouse.Items;
using AMS.Models.HumanResources;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class ToolAssignmentService
	{
		private readonly AMSDbContext _context;

		public ToolAssignmentService(AMSDbContext context)
		{
			_context = context;
		}

		public void AssignTool(int taskId, int toolId, int personnelId)
		{
			var tool = _context.Tools.FirstOrDefault(t => t.Id == toolId);

			if (tool == null)
				throw new Exception("Tool not found");

			if (!tool.IsActive)
				throw new Exception("Tool is not active");

			if (!IsToolAvailable(toolId))
				throw new Exception("Tool is already assigned");

			var personnel = _context.Personnel.FirstOrDefault(p => p.Id == personnelId);

			if (personnel == null)
				throw new Exception("Personnel not found");

			var assignment = new MaintenanceToolAssignment
			{
				MaintenanceTaskId = taskId,
				ToolId = toolId,
				PersonnelId = personnelId,
				AssignedAt = DateTime.Now,
				ToolSerialNumber = tool.SerialNumber,
				PersonnelName = $"{personnel.FirstName} {personnel.LastName}"
			};

			_context.MaintenanceToolAssignments.Add(assignment);
			_context.SaveChanges();
		}

		public void ReturnTool(int assignmentId)
		{
			var assignment = _context.MaintenanceToolAssignments
				.FirstOrDefault(a => a.Id == assignmentId);

			if (assignment == null)
				throw new Exception("Assignment not found");

			if (assignment.ReturnedAt != null)
				throw new Exception("Tool already returned");

			assignment.ReturnedAt = DateTime.Now;

			_context.SaveChanges();
		}

		public List<MaintenanceToolAssignment> GetActiveAssignmentsForTask(int taskId)
		{
			return _context.MaintenanceToolAssignments
				.Include(a => a.Tool)
				.Include(a => a.Personnel)
				.Where(a => a.MaintenanceTaskId == taskId && a.ReturnedAt == null)
				.ToList();
		}

		public bool IsToolAvailable(int toolId)
		{
			return !_context.MaintenanceToolAssignments
				.Any(a => a.ToolId == toolId && a.ReturnedAt == null);
		}

		public void ReturnToolByToolId(int toolId)
		{
			var assignment = _context.MaintenanceToolAssignments
				.FirstOrDefault(a => a.ToolId == toolId && a.ReturnedAt == null);

			if (assignment == null)
				return;

			ReturnTool(assignment.Id);
		}
	}
}