using AMS.Models.Warehouse.Items;

namespace AMS.Models.Maintenance
{
	public class WorkTaskToolType
	{
		public int WorkTaskId { get; set; }
		public WorkTask WorkTask { get; set; } = null!;

		public int ToolTypeId { get; set; }
		public ToolType ToolType { get; set; } = null!;
	}
}