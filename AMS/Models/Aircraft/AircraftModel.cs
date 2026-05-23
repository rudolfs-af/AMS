using System.Collections.Generic;

namespace AMS.Models.Aircraft
{
	public class AircraftModel
	{
		public int Id { get; set; }

		public string AircraftModelName { get; set; } = string.Empty;

		public ICollection<Aircraft> Aircraft { get; set; }
			= new List<Aircraft>();
	}
}