using AMS.Models.Warehouse.Locations;

namespace AMS.Models.Warehouse.SpareParts
{
	public class SparePart
	{
		public int Id { get; set; }

		public int SparePartTypeId { get; set; }
		public SparePartType SparePartType { get; set; } = null!;

		public string SerialNumber { get; set; } = null!;

		public SparePartStatus Status { get; set; }
		public SparePartCondition Condition { get; set; } = SparePartCondition.Green;

		public int? CurrentAircraftId { get; set; }

		public int? WarehouseLocationId { get; set; }
		public WarehouseLocation? WarehouseLocation { get; set; }

		public ICollection<SparePartAssignment> Assignments { get; set; }
			= new List<SparePartAssignment>();

		public ICollection<SparePartHistory> History { get; set; }
			= new List<SparePartHistory>();
	}
}