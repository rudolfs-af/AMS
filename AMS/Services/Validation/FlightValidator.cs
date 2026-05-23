using AMS.Data;
using AMS.Models.Operations;

namespace AMS.Services.Validation
{
	public static class FlightValidator
	{
		public static void ValidateCrew(
			AMSDbContext context,
			List<(int PersonnelId, int CrewRoleEntityId)> crewMembers)
		{
			// Crew cannot be empty
			if (crewMembers == null || crewMembers.Count == 0)
				throw new ArgumentException("Crew cannot be empty.");

			// No duplicate personnel
			if (crewMembers.Select(c => c.PersonnelId).Distinct().Count() != crewMembers.Count)
				throw new ArgumentException("Duplicate personnel in crew.");

			// Load roles from DB
			var roleIds = crewMembers.Select(c => c.CrewRoleEntityId).Distinct().ToList();

			var roles = context.CrewRoles
				.Where(r => roleIds.Contains(r.Id))
				.ToList();

			// Validate unique roles (IsUnique = true)
			foreach (var role in roles.Where(r => r.IsUnique))
			{
				if (crewMembers.Count(c => c.CrewRoleEntityId == role.Id) > 1)
					throw new ArgumentException($"Role '{role.Name}' can only appear once.");
			}
		}
	}
}
