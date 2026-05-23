namespace AMS.Models.HumanResources
{
	public class UserAccount
	{
		public int Id { get; set; }

		public string Username { get; set; } = null!;
		public string PasswordHash { get; set; } = null!;

		public bool IsActive { get; set; } = true;

		public int PersonnelId { get; set; }
		public Personnel Personnel { get; set; } = null!;

		public int RoleId { get; set; }
		public Role Role { get; set; } = null!;
	}
}