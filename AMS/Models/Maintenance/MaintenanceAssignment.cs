using System;
using System.Collections.Generic;
using System.Text;

using AMS.Models.HumanResources;

namespace AMS.Models.Maintenance
{
	public class MaintenanceAssignment
	{
		public int MaintenanceTaskId { get; set; }
		public MaintenanceTask MaintenanceTask { get; set; } = null!;

		public int PersonnelId { get; set; }
		public Personnel Personnel { get; set; } = null!;
	}
}