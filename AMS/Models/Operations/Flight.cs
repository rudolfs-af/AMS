using System;
using System.Collections.Generic;
using System.Text;

using AircraftEntity = AMS.Models.Aircraft.Aircraft;

namespace AMS.Models.Operations
{
	public class Flight
	{
		public int Id { get; set; }

		// Foreign KEY to Aircraft
		public int AircraftId { get; set; }
		public AircraftEntity Aircraft { get; set; } = null;

		public string DepartureAirport { get; set; } = null;
		public string ArrivalAirport { get; set; } = null;

		public DateTime ATD { get; set; }
		public DateTime ATA { get; set; }

		public int Landings { get; set; }

		// Stored duration in minutes
		public int FlightTimeMinutes { get; set; }
		public int GroundTimeMinutes { get; set; }

		public DateTime CreatedAt { get; set; }

		public ICollection<FlightCrewAssignment> CrewAssignments { get; set; }
			= new List<FlightCrewAssignment>();
	}
}
