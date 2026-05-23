using AMS.Models.Aircraft;
using AMS.Models.HumanResources;
using AMS.Models.Maintenance;
using AMS.Models.Operations;
using AMS.Models.Warehouse;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.Locations;
using AMS.Models.Warehouse.SpareParts;
using Microsoft.EntityFrameworkCore;

namespace AMS.Data
{
	public class AMSDbContext : DbContext
	{
		public AMSDbContext(DbContextOptions<AMSDbContext> options) : base(options) { }

		// DbSets
		public DbSet<Aircraft> Aircraft => Set<Aircraft>();
		public DbSet<AircraftModel> AircraftModels => Set<AircraftModel>();
		public DbSet<Flight> Flights => Set<Flight>();

		// Maintenance tasks and assignments
		public DbSet<MaintenanceTask> MaintenanceTasks => Set<MaintenanceTask>();
		public DbSet<MaintenanceAssignment> MaintenanceAssignments => Set<MaintenanceAssignment>();
		public DbSet<MaintenanceTaskWorkTask> MaintenanceTaskWorkTasks => Set<MaintenanceTaskWorkTask>();

		// Work packages and tasks
		public DbSet<WorkPackage> WorkPackages => Set<WorkPackage>();
		public DbSet<WorkTask> WorkTasks => Set<WorkTask>();
		
		// Tools for tasks
		public DbSet<WorkTaskTool> WorkTaskTools => Set<WorkTaskTool>();
		public DbSet<WorkTaskToolType> WorkTaskToolTypes => Set<WorkTaskToolType>();
		public DbSet<MaintenanceTaskTool> MaintenanceTaskTools => Set<MaintenanceTaskTool>();
		public DbSet<MaintenanceToolAssignment> MaintenanceToolAssignments => Set<MaintenanceToolAssignment>();
		public DbSet<MaintenanceTaskToolType> MaintenanceTaskToolTypes => Set<MaintenanceTaskToolType>();

		// Personnel and crew
		public DbSet<Personnel> Personnel => Set<Personnel>();
		public DbSet<CrewRoleEntity> CrewRoles => Set<CrewRoleEntity>();
		public DbSet<FlightCrewAssignment> FlightCrewAssignments => Set<FlightCrewAssignment>();
		public DbSet<Role> Roles => Set<Role>();
		public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

		// Inventory
		public DbSet<Tool> Tools => Set<Tool>();
		public DbSet<ToolType> ToolTypes => Set<ToolType>();
		public DbSet<ConsumableItem> Consumables => Set<ConsumableItem>();
		public DbSet<WarehouseLocation> WarehouseLocations => Set<WarehouseLocation>();

		// Spare parts
		public DbSet<SparePart> SpareParts { get; set; }
		public DbSet<SparePartType> SparePartTypes { get; set; }
		public DbSet<SparePartAssignment> SparePartAssignments { get; set; }
		public DbSet<SparePartHistory> SparePartHistories { get; set; }


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Tables
			modelBuilder.Entity<Aircraft>().ToTable("Aircraft");
			modelBuilder.Entity<AircraftModel>().ToTable("AircraftModel");
			modelBuilder.Entity<Flight>().ToTable("Flight");

			modelBuilder.Entity<MaintenanceTask>().ToTable("MaintenanceTask");
			modelBuilder.Entity<MaintenanceAssignment>().ToTable("MaintenanceAssignment");
			modelBuilder.Entity<WorkPackage>().ToTable("WorkPackage");
			modelBuilder.Entity<WorkTask>().ToTable("WorkTask");

			modelBuilder.Entity<WorkTaskTool>()
				.HasKey(x => new { x.WorkTaskId, x.ToolId });
			modelBuilder.Entity<MaintenanceTaskTool>()
				.HasOne(x => x.ToolType)
				.WithMany()
				.HasForeignKey(x => x.ToolTypeId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Personnel>().ToTable("Personnel");
			modelBuilder.Entity<CrewRoleEntity>().ToTable("CrewRole");
			modelBuilder.Entity<Role>().ToTable("Role");
			modelBuilder.Entity<UserAccount>().ToTable("UserAccount");

			modelBuilder.Entity<WarehouseLocation>().ToTable("WarehouseLocation");
			modelBuilder.Entity<InventoryItem>().ToTable("InventoryItem");
			modelBuilder.Entity<InventoryItem>()
				.HasDiscriminator<string>("ItemType")
				.HasValue<ConsumableItem>("Consumable")
				.HasValue<Tool>("Tool");

			modelBuilder.Entity<WorkTaskToolType>()
				.HasKey(x => new { x.WorkTaskId, x.ToolTypeId });

			modelBuilder.Entity<WorkTaskToolType>()
				.HasOne(x => x.WorkTask)
				.WithMany(x => x.WorkTaskToolTypes)
				.HasForeignKey(x => x.WorkTaskId);

			modelBuilder.Entity<WorkTaskToolType>()
				.HasOne(x => x.ToolType)
				.WithMany(x => x.WorkTaskToolTypes)
				.HasForeignKey(x => x.ToolTypeId);

			modelBuilder.Entity<MaintenanceTaskToolType>()
				.HasKey(x => new { x.MaintenanceTaskId, x.ToolTypeId });

			modelBuilder.Entity<MaintenanceTaskToolType>()
				.HasOne(x => x.MaintenanceTask)
				.WithMany(x => x.MaintenanceTaskToolTypes)
				.HasForeignKey(x => x.MaintenanceTaskId);

			modelBuilder.Entity<MaintenanceTaskToolType>()
				.HasOne(x => x.ToolType)
				.WithMany(x => x.MaintenanceTaskToolTypes)
				.HasForeignKey(x => x.ToolTypeId);

			// Keys
			modelBuilder.Entity<MaintenanceAssignment>()
				.HasKey(ma => new { ma.MaintenanceTaskId, ma.PersonnelId });

			modelBuilder.Entity<MaintenanceTaskWorkTask>()
				.HasKey(x => new { x.MaintenanceTaskId, x.WorkTaskId });

			modelBuilder.Entity<FlightCrewAssignment>()
				.HasKey(fc => new { fc.FlightId, fc.PersonnelId });

			// Indexes
			modelBuilder.Entity<MaintenanceTask>()
				.HasIndex(t => t.TaskCode)
				.IsUnique();

			modelBuilder.Entity<WorkPackage>()
				.HasMany(wp => wp.WorkTasks)
				.WithMany(wt => wt.WorkPackages);

			// Relationships
			modelBuilder.Entity<Aircraft>()
				.HasOne(a => a.AircraftModel)
				.WithMany(m => m.Aircraft)
				.HasForeignKey(a => a.AircraftModelId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<WorkTask>()
				.HasOne(wt => wt.AircraftModel)
				.WithMany()
				.HasForeignKey(wt => wt.AircraftModelId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<WorkPackage>()
				.HasOne(wp => wp.AircraftModel)
				.WithMany()
				.HasForeignKey(wp => wp.AircraftModelId)
				.OnDelete(DeleteBehavior.Restrict);

			// SparePart -> SparePartType
			modelBuilder.Entity<SparePart>()
				.HasOne(sp => sp.SparePartType)
				.WithMany(t => t.SpareParts)
				.HasForeignKey(sp => sp.SparePartTypeId)
				.OnDelete(DeleteBehavior.Restrict);

			// SparePartAssignment -> SparePart
			modelBuilder.Entity<SparePartAssignment>()
				.HasOne(a => a.SparePart)
				.WithMany(p => p.Assignments)
				.HasForeignKey(a => a.SparePartId)
				.OnDelete(DeleteBehavior.Cascade);

			// SparePartAssignment -> MaintenanceTask
			modelBuilder.Entity<SparePartAssignment>()
				.HasOne(a => a.MaintenanceTask)
				.WithMany(mt => mt.SparePartAssignments)
				.HasForeignKey(a => a.MaintenanceTaskId)
				.OnDelete(DeleteBehavior.Cascade);

			// SparePartHistory -> SparePart
			modelBuilder.Entity<SparePartHistory>()
				.HasOne(h => h.SparePart)
				.WithMany(p => p.History)
				.HasForeignKey(h => h.SparePartId)
				.OnDelete(DeleteBehavior.Cascade);

			// Roles and accounts
			modelBuilder.Entity<Role>()
				.HasIndex(r => r.RoleName)
				.IsUnique();

			modelBuilder.Entity<UserAccount>()
				.HasIndex(u => u.Username)
				.IsUnique();

			modelBuilder.Entity<Personnel>()
				.HasOne(p => p.UserAccount)
				.WithOne(u => u.Personnel)
				.HasForeignKey<UserAccount>(u => u.PersonnelId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<UserAccount>()
				.HasOne(u => u.Role)
				.WithMany(r => r.UserAccounts)
				.HasForeignKey(u => u.RoleId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<SparePart>()
				.HasOne(sp => sp.WarehouseLocation)
				.WithMany()
				.HasForeignKey(sp => sp.WarehouseLocationId)
				.OnDelete(DeleteBehavior.Restrict);

			base.OnModelCreating(modelBuilder);
		}
	}
}