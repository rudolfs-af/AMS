using AMS.Models.Maintenance;
using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Warehouse.Items
{
	public class ToolType
	{
		public int Id { get; set; }
		public string Name { get; set; } = null!;
		public ICollection<Tool> Tools { get; set; } = new List<Tool>();

		public ICollection<WorkTaskToolType> WorkTaskToolTypes { get; set; }
			= new List<WorkTaskToolType>();

		public ICollection<MaintenanceTaskToolType> MaintenanceTaskToolTypes { get; set; }
			= new List<MaintenanceTaskToolType>();
	}
}