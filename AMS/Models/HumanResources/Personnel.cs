using AMS.Models.Maintenance;
using AMS.Models.HumanResources;
using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.HumanResources
{
	public class Personnel
	{
		public int Id { get; set; }

		public string PersonnelNumber { get; set; } = null!;
		public string FirstName { get; set; } = null!;
		public string LastName { get; set; } = null!;

		public string LicenseNumber { get; set; } = null!;
		public bool IsActive { get; set; } = true;

		public UserAccount? UserAccount { get; set; }

		public ICollection<MaintenanceAssignment> Assignments { get; set; }
			= new List<MaintenanceAssignment>();

		public string FullName => $"{LastName}, {FirstName}";
	}
}
