using System;
using System.Collections.Generic;
using System.Text;

using AMS.Models.Warehouse.Locations;

namespace AMS.Models.Warehouse.Items
{
	public abstract class InventoryItem
	{
		public int Id { get; set; }

		public string PartNumber { get; set; } = null!;
		public string Name { get; set; } = null!;
		public string Manufacturer { get; set; } = null!;

		public bool IsActive { get; set; } = true;

		public int WarehouseLocationId { get; set; }
		public WarehouseLocation WarehouseLocation { get; set; } = null!;
	}
}