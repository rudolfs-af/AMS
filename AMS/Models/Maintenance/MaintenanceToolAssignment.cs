using AMS.Models.HumanResources;
using AMS.Models.Warehouse.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Maintenance
{
	public class MaintenanceToolAssignment
	{
		public int Id { get; set; }

		public int MaintenanceTaskId { get; set; }
		public MaintenanceTask MaintenanceTask { get; set; } = null!;

		public int ToolId { get; set; }
		public Tool Tool { get; set; } = null!;

		public int PersonnelId { get; set; }
		public Personnel Personnel { get; set; } = null!;

		public DateTime AssignedAt { get; set; }
		public DateTime? ReturnedAt { get; set; }

		
		public string? Notes { get; set; }

		
		public string ToolSerialNumber { get; set; } = null!;
		public string PersonnelName { get; set; } = null!;
	}
}

namespace AMS.Models.Warehouse
{
	public class ToolAssignment : AMS.Models.Maintenance.MaintenanceToolAssignment
	{
	}
}