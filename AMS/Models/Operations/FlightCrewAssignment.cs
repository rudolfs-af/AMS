using System;
using System.Collections.Generic;
using System.Text;

using AMS.Models.HumanResources;

namespace AMS.Models.Operations
{
	public class FlightCrewAssignment
	{
		public int FlightId { get; set; }
		public Flight Flight { get; set; } = null;

		public int PersonnelId { get; set; }
		public Personnel Personnel { get; set; } = null;

		public CrewRole Role { get; set; }

		public int? CrewRoleEntityId { get; set; }
		public CrewRoleEntity? CrewRoleEntity { get; set; }
	}
}
