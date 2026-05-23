using AMS.Models.Warehouse.Items;

namespace AMS.Models.Maintenance
{
	public class MaintenanceTaskTool
	{
		public int Id { get; set; }

		public int MaintenanceTaskId { get; set; }
		public MaintenanceTask MaintenanceTask { get; set; } = null!;

		public int ToolTypeId { get; set; }
		public ToolType ToolType { get; set; } = null!;
	}
}