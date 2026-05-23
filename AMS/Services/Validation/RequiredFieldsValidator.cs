using System.Collections.Generic;
using System.Linq;

namespace AMS.Services.Validation
{
	public static class RequiredFieldsValidator
	{
		public static string? GetMessage(Dictionary<string, bool> fields)
		{
			var missing = fields
				.Where(f => !f.Value)
				.Select(f => f.Key)
				.ToList();

			if (!missing.Any())
				return null;

			return "Missing required fields:\n- " + string.Join("\n- ", missing);
		}
	}
}