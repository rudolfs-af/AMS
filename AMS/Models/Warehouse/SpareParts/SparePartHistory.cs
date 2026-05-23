using AMS.Models.Warehouse.SpareParts;

namespace AMS.Models.Warehouse
{
	public class SparePartHistory
	{
		public int Id { get; set; }

		public int SparePartId { get; set; }
		public SparePart SparePart { get; set; } = null!;

		public SparePartCondition? ConditionAfter { get; set; }
		public SparePartActionType ActionType { get; set; }

		public DateTime Date { get; set; }

		public int? AircraftId { get; set; }
		public int? MaintenanceTaskId { get; set; }

		public string Notes { get; set; } = string.Empty;
		public string ChangedByUsername { get; set; } = string.Empty;
	}
}