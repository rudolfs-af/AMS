using System;
using System.Collections.Generic;
using System.Text;

using AircraftEntity = AMS.Models.Aircraft.Aircraft;

namespace AMS.Models.Maintenance
{
	public class MaintenanceTask
	{
		public int Id { get; set; }

		public string TaskCode { get; set; } = null!;
		public string Description { get; set; } = null!;
		public int? WorkPackageId { get; set; }
		public WorkPackage? WorkPackage { get; set; }
		public DateTime ScheduledDate { get; set; }
		public DateTime? DueDate { get; set; }
		public DateTime? CompletedDate { get; set; }

		public MaintenanceStatus Status { get; set; }

		public int AircraftId { get; set; }

		public AircraftEntity Aircraft { get; set; } = null!;

		public ICollection<MaintenanceAssignment> Assignments { get; set; }
			= new List<MaintenanceAssignment>();

		public ICollection<MaintenanceTaskWorkTask> WorkTasks { get; set; }
			= new List<MaintenanceTaskWorkTask>();

		public ICollection<MaintenanceTaskToolType> MaintenanceTaskToolTypes { get; set; }
			= new List<MaintenanceTaskToolType>();

		public ICollection<AMS.Models.Warehouse.SparePartAssignment> SparePartAssignments { get; set; }
			= new List<AMS.Models.Warehouse.SparePartAssignment>();

		public string WorkPackageDisplay =>
			WorkPackage != null ? WorkPackage.WorkPackageName : "Task";

		public bool IsStartLate =>
			Status == MaintenanceStatus.Planned &&
			ScheduledDate < DateTime.Today;

		public bool IsDueLate =>
			DueDate != null &&
			DueDate < DateTime.Today &&
			Status != MaintenanceStatus.Completed;
	}
}