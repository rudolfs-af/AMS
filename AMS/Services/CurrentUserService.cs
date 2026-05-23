using AMS.Data;
using AMS.Models.HumanResources;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class CurrentUserService
	{
		public UserAccount? CurrentUser { get; private set; }

		public Role? CurrentRole => CurrentUser?.Role;

		public bool CanManageMaintenance => CurrentRole?.CanManageMaintenance == true;
		public bool CanManageWarehouse => CurrentRole?.CanManageWarehouse == true;
		public bool CanManageAircraft => CurrentRole?.CanManageAircraft == true;
		public bool CanManagePersonnel => CurrentRole?.CanManagePersonnel == true;
		public bool CanManageRoles => CurrentRole?.CanManageRoles == true;

		public void SetCurrentUser(UserAccount? user)
		{
			CurrentUser = user;
		}

		public void Clear()
		{
			CurrentUser = null;
		}

		public void Reload(AMSDbContext context)
		{
			if (CurrentUser == null)
				return;

			CurrentUser = context.UserAccounts
				.Include(u => u.Role)
				.Include(u => u.Personnel)
				.FirstOrDefault(u => u.Id == CurrentUser.Id);
		}
	}
}