using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Warehouse.Locations
{
	public class WarehouseLocation
	{
		public int Id { get; set; }

		public string Code { get; set; } = null!;
		public string Description { get; set; } = null!;
	}
}