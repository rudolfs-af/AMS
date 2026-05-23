using System;
using System.Collections.Generic;
using System.Text;

namespace AMS.Models.Operations
{
	public class CrewRoleEntity
	{
		public int Id { get; set; }
		public string Name { get; set; } = null!;
		public bool IsUnique { get; set; } = false;
	}
}
