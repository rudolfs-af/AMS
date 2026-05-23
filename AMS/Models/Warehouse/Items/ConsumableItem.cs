using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Warehouse.Items
{
	public class ConsumableItem : InventoryItem
	{
		public int QuantityInStock { get; set; }
		public int MinimumStockLevel { get; set; }
	}
}