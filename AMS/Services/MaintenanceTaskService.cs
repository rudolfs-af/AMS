using AMS.Data;
using AMS.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class MaintenanceTaskService
	{
		private readonly AMSDbContext _context;

		public MaintenanceTaskService(AMSDbContext context)
		{
			_context = context;
		}

		public string GenerateTaskCode(int aircraftId, DateTime scheduledDate)
		{
			var aircraft = _context.Aircraft.First(a => a.Id == aircraftId);

			var dateString = scheduledDate.ToString("yyyyMMdd");

			var lastSequence = _context.MaintenanceTasks
				.Where(t => t.AircraftId == aircraftId &&
							t.ScheduledDate.Date == scheduledDate.Date &&
							t.TaskCode != null)
				.Select(t => t.TaskCode)
				.AsEnumerable()
				.Select(code =>
				{
					var parts = code.Split('-');
					return parts.Length > 0 && int.TryParse(parts[^1], out int seq) ? seq : 0;
				})
				.DefaultIfEmpty(0)
				.Max();

			var nextSequence = (lastSequence + 1).ToString("D3");

			return $"{aircraft.Registration}-{dateString}-{nextSequence}";
		}

		public void CreateTask(MaintenanceTask task, List<int> personnelIds, List<int> workTaskIds, List<int> toolTypeIds)
		{
			ValidateTask(task, workTaskIds);

			task.TaskCode = GenerateTaskCode(task.AircraftId, task.ScheduledDate);

			_context.MaintenanceTasks.Add(task);
			_context.SaveChanges();

			if (toolTypeIds != null && toolTypeIds.Any())
			{
				foreach (var id in toolTypeIds.Distinct())
				{
					_context.MaintenanceTaskToolTypes.Add(new MaintenanceTaskToolType
					{
						MaintenanceTaskId = task.Id,
						ToolTypeId = id
					});
				}
			}

			_context.SaveChanges();

			UpdateAssignments(task.Id, personnelIds);
			UpdateWorkTasks(task.Id, workTaskIds);
		}

		public void UpdateTask(MaintenanceTask task, List<int> personnelIds, List<int> workTaskIds, List<int> toolTypeIds)
		{
			ValidateTask(task, workTaskIds);

			if (task.Status == MaintenanceStatus.Completed)
			{
				if (task.CompletedDate == null)
					task.CompletedDate = DateTime.Now;
			}
			else
			{
				task.CompletedDate = null;
			}

			_context.MaintenanceTasks.Update(task);
			_context.SaveChanges();

			var existing = _context.MaintenanceTaskToolTypes
				.Where(x => x.MaintenanceTaskId == task.Id)
				.ToList();

			_context.MaintenanceTaskToolTypes.RemoveRange(existing);

			if (toolTypeIds != null && toolTypeIds.Any())
			{
				foreach (var id in toolTypeIds.Distinct())
				{
					_context.MaintenanceTaskToolTypes.Add(new MaintenanceTaskToolType
					{
						MaintenanceTaskId = task.Id,
						ToolTypeId = id
					});
				}
			}

			_context.SaveChanges();

			UpdateAssignments(task.Id, personnelIds);
			UpdateWorkTasks(task.Id, workTaskIds);
		}

		public DateTime? CalculateDueDate(DateTime scheduledDate, List<int> workTaskIds, int? workPackageId = null)
		{
			if (workPackageId != null)
			{
				var wp = _context.WorkPackages.Find(workPackageId);

				if (wp != null && wp.Duration.HasValue)
				{
					return scheduledDate.AddHours(wp.Duration.Value);
				}
			}

			var durations = _context.WorkTasks
				.Where(wt => workTaskIds.Contains(wt.Id) && wt.Duration != null)
				.Select(wt => wt.Duration.Value)
				.ToList();

			if (!durations.Any())
				return null;

			var totalHours = durations.Sum();

			return scheduledDate.AddHours(totalHours);
		}

		public List<int> GetToolTypesFromWorkTasks(List<int> workTaskIds)
		{
			return _context.WorkTaskToolTypes
				.Where(x => workTaskIds.Contains(x.WorkTaskId))
				.Select(x => x.ToolTypeId)
				.Distinct()
				.ToList();
		}

		public void UpdateAssignments(int taskId, List<int> personnelIds)
		{
			var existing = _context.MaintenanceAssignments
				.Where(a => a.MaintenanceTaskId == taskId)
				.ToList();

			_context.MaintenanceAssignments.RemoveRange(existing);

			foreach (var id in personnelIds)
			{
				_context.MaintenanceAssignments.Add(new MaintenanceAssignment
				{
					MaintenanceTaskId = taskId,
					PersonnelId = id
				});
			}

			_context.SaveChanges();
		}

		public void UpdateWorkTasks(int taskId, List<int> workTaskIds)
		{
			var existing = _context.MaintenanceTaskWorkTasks
				.Where(x => x.MaintenanceTaskId == taskId)
				.ToList();

			var existingIds = existing.Select(x => x.WorkTaskId).ToList();

			var toRemove = existing
				.Where(x => !workTaskIds.Contains(x.WorkTaskId))
				.ToList();

			_context.MaintenanceTaskWorkTasks.RemoveRange(toRemove);

			var toAdd = workTaskIds
				.Where(id => !existingIds.Contains(id))
				.ToList();

			foreach (var id in toAdd)
			{
				_context.MaintenanceTaskWorkTasks.Add(new MaintenanceTaskWorkTask
				{
					MaintenanceTaskId = taskId,
					WorkTaskId = id
				});
			}

			_context.SaveChanges();
		}

		public WorkPackage? GetWorkPackageWithTasks(int id)
		{
			return _context.WorkPackages
				.Include(wp => wp.WorkTasks)
				.FirstOrDefault(wp => wp.Id == id);
		}

		public void ValidateTask(MaintenanceTask task, List<int> workTaskIds)
		{
			if (task.AircraftId <= 0)
				throw new Exception("Select Aircraft");

			if (workTaskIds == null || workTaskIds.Count == 0)
				throw new Exception("At least one Work Task must be selected");

			if (task.DueDate != null && task.DueDate < task.ScheduledDate)
				throw new Exception("Due Date cannot be earlier than Scheduled Date");
		}
	}
}