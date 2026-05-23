using AMS.Models.Maintenance;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.SpareParts;

namespace AMS.Models.Warehouse
{
	public class SparePartAssignment
	{
		public int Id { get; set; }

		public int SparePartId { get; set; }
		public SparePart SparePart { get; set; }

		public int MaintenanceTaskId { get; set; }
		public MaintenanceTask MaintenanceTask { get; set; }

		public DateTime AssignedDate { get; set; }

		public int? AssignedByUserId { get; set; }
	}
}