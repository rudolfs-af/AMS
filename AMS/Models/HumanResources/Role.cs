using System.Collections.Generic;

namespace AMS.Models.HumanResources
{
	public class Role
	{
		public int Id { get; set; }

		public string RoleName { get; set; } = null!;

		public bool CanManageMaintenance { get; set; }
		public bool CanManageWarehouse { get; set; }
		public bool CanManageAircraft { get; set; }
		public bool CanManagePersonnel { get; set; }
		public bool CanManageRoles { get; set; }

		public ICollection<UserAccount> UserAccounts { get; set; }
			= new List<UserAccount>();
	}
}