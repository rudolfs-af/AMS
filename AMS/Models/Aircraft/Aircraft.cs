using System;
using System.Collections.Generic;
using System.Text;

using AMS.Models.Maintenance;

namespace AMS.Models.Aircraft
{
	public class Aircraft
	{
		public int Id { get; set; }

		public string Registration { get; set; } = null!;
		public string SerialNumber { get; set; } = null!;
		public int YearOfManufacture { get; set; }
		public bool IsActive { get; set; } = true;
		public int TotalFlightMinutes { get; set; } = 0;
		public int TotalLandings { get; set; } = 0;


		public int? AircraftModelId { get; set; }
		public AircraftModel? AircraftModel { get; set; }

		public ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
			= new List<MaintenanceTask>();

		public override string ToString()
		{
			return Registration;
		}
	}
}
