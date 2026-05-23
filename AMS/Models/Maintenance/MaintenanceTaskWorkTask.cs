namespace AMS.Models.Maintenance
{
	public class MaintenanceTaskWorkTask
	{
		public int MaintenanceTaskId { get; set; }
		public MaintenanceTask MaintenanceTask { get; set; } = null!;

		public int WorkTaskId { get; set; }
		public WorkTask WorkTask { get; set; } = null!;

	}
}