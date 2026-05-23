namespace AMS.Models.Maintenance
{
	public class WorkPackage
	{
		public int Id { get; set; }
		public string WorkPackageName { get; set; } = null!;
		public string Description { get; set; } = null!;

		// Manual override (by engineer)
		public double? Duration { get; set; }

		public int AircraftModelId { get; set; }
		public AMS.Models.Aircraft.AircraftModel AircraftModel { get; set; } = null!;

		public ICollection<WorkTask> WorkTasks { get; set; }
			= new List<WorkTask>();

		// Final value -used everywhere
		public double CalculatedDuration =>
			Duration ?? (WorkTasks?.Sum(t => t.Duration ?? 0) ?? 0);
	}
}