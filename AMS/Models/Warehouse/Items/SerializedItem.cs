using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Warehouse.Items
{
	public abstract class SerializedItem : InventoryItem
	{
		public string SerialNumber { get; set; } = null!;

		public DateTime? LastCalibrationDate { get; set; }
		public DateTime? CalibrationDueDate { get; set; }
	}
}