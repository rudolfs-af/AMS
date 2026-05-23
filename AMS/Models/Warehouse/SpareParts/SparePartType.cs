namespace AMS.Models.Warehouse.SpareParts
{
	public class SparePartType
	{
		public int Id { get; set; }

		public string Name { get; set; }
		public string PartNumber { get; set; }
		public string Manufacturer { get; set; }
		public string Description { get; set; }

		public ICollection<SparePart> SpareParts { get; set; }
	}
}