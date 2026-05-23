using AMS.Models.Maintenance;
using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Warehouse.Items
{
	public class Tool : SerializedItem
	{
		public int ToolTypeId { get; set; }
		public ToolType ToolType { get; set; } = null!;
		public string? Model { get; set; }
		public string? InventoryNumber { get; set; }
		public string? Remarks { get; set; }
		public string? CalibrationLocation { get; set; }
		public DateTime? CalibrationDate { get; set; }
		public bool IsCalibrated { get; set; }

		public string CalibrationStatus
		{
			get
			{
				if (CalibrationDueDate == null)
					return "OK";

				var days = (CalibrationDueDate.Value - DateTime.Now).TotalDays;

				if (days < 0)
					return "Overdue";

				if (days <= 7)
					return "Due Soon";

				return "OK";
			}
		}

		public string? AssignedTaskDisplay
		{
			get
			{
				var active = MaintenanceToolAssignments?
					.FirstOrDefault(a => a.ReturnedAt == null);

				return active?.MaintenanceTask?.TaskCode ?? "-";
			}
		}

		public ICollection<MaintenanceToolAssignment> MaintenanceToolAssignments { get; set; }
			= new List<MaintenanceToolAssignment>();
	}


}