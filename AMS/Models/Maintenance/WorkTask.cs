using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Maintenance
{
	public class WorkTask
	{
		public int Id { get; set; }
		public string WorkTaskName { get; set; } = string.Empty;
		public string? Description { get; set; }
		public double? Duration { get; set;	}

		public int AircraftModelId { get; set; }
		public AMS.Models.Aircraft.AircraftModel AircraftModel { get; set; } = null!;

		public ICollection<WorkPackage> WorkPackages { get; set; }
			 = new List<WorkPackage>();

		public ICollection<MaintenanceTaskWorkTask> MaintenanceTasks { get; set; }
			 = new List<MaintenanceTaskWorkTask>();

		public ICollection<WorkTaskToolType> WorkTaskToolTypes { get; set; }
			= new List<WorkTaskToolType>();
	}
}
