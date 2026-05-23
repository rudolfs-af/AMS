using AMS.Models.Aircraft;
using AMS.Models.HumanResources;
using AMS.Models.Maintenance;
using AMS.Models.Operations;
using AMS.Models.Warehouse.Items;
using AMS.Models.Warehouse.Locations;
using AMS.Models.Warehouse.SpareParts;

using System.Windows;
using System.Security.Cryptography;
using System.Text;

namespace AMS.Data.Seed
{
	public static class DbSeeder
	{
		public static void Seed(AMSDbContext context)
		{
			SeedAircraftModels(context);
			SeedAircraft(context);
			SeedPersonnel(context);
			SeedRolesAndUsers(context);
			SeedCrewRoles(context);
			SeedWorkTasks(context);
			SeedWorkPackages(context);
			SeedAdvancedWarehouseAndMaintenance(context);
			SeedWarehouse(context);
			SeedSparePartTypes(context);
			SeedMaintenanceTasks(context);

		}

		private static void SeedAircraft(AMSDbContext context)
		{
			if (context.Aircraft.Any())
				return;

			var models = context.AircraftModels.ToList();
			var aircraftList = new List<Aircraft>();

			for (int i = 101; i <= 111; i++)
			{
				var model = models[i % models.Count];

				aircraftList.Add(new Aircraft
				{
					Registration = $"LAF-{i}",
					SerialNumber = $"SN-{i}",
					YearOfManufacture = 2010 + (i % 10),
					TotalFlightMinutes = (500 + i * 10) * 60,
					AircraftModelId = model.Id
				});
			}

			context.Aircraft.AddRange(aircraftList);
			context.SaveChanges();
		}
		private static void SeedAircraftModels(AMSDbContext context)
		{
			if (context.AircraftModels.Any())
				return;

			context.AircraftModels.AddRange(
				new AircraftModel { AircraftModelName = "UH-60" },
				new AircraftModel { AircraftModelName = "AN-2" }
			);

			context.SaveChanges();
		}
		private static void SeedPersonnel(AMSDbContext context)
		{
			if (context.Personnel.Any())
				return;

			context.Personnel.AddRange(
				new Personnel
				{
					PersonnelNumber = "P001",
					FirstName = "John",
					LastName = "Smith",
					LicenseNumber = "LIC-001",
					IsActive = true
				},
				new Personnel
				{
					PersonnelNumber = "P002",
					FirstName = "Alice",
					LastName = "Brown",
					LicenseNumber = "LIC-002",
					IsActive = true
				},
				new Personnel
				{
					PersonnelNumber = "P003",
					FirstName = "Mark",
					LastName = "Taylor",
					LicenseNumber = "LIC-003",
					IsActive = true
				}
			);

			context.SaveChanges();
		}
		private static void SeedRolesAndUsers(AMSDbContext context)
		{
			if (context.Roles.Any() || context.UserAccounts.Any())
				return;

			var adminRole = new Role
			{
				RoleName = "Admin",
				CanManageMaintenance = true,
				CanManageWarehouse = true,
				CanManageAircraft = true,
				CanManagePersonnel = true,
				CanManageRoles = true
			};

			context.Roles.Add(adminRole);
			context.SaveChanges();

			var adminPersonnel = context.Personnel.FirstOrDefault(p => p.PersonnelNumber == "P001");
			if (adminPersonnel == null)
				return;

			var adminUser = new UserAccount
			{
				Username = "admin",
				PasswordHash = HashPassword("Admin123!"),
				IsActive = true,
				PersonnelId = adminPersonnel.Id,
				RoleId = adminRole.Id
			};

			context.UserAccounts.Add(adminUser);
			context.SaveChanges();
		}
		private static string HashPassword(string password)
		{
			using var sha = SHA256.Create();
			var bytes = Encoding.UTF8.GetBytes(password);
			var hash = sha.ComputeHash(bytes);
			return Convert.ToBase64String(hash);
		}
		private static void SeedCrewRoles(AMSDbContext context)
		{
			if (context.CrewRoles.Any())
				return;

			var roles = new List<CrewRoleEntity>
			{
				new CrewRoleEntity { Name = "PIC", IsUnique = true },
				new CrewRoleEntity { Name = "Co-Pilot", IsUnique = true },
				new CrewRoleEntity { Name = "Flight Engineer", IsUnique = false },
				new CrewRoleEntity { Name = "Cabin Crew", IsUnique = false }
			};

			context.CrewRoles.AddRange(roles);
			context.SaveChanges();
		}
		private static void SeedWorkPackages(AMSDbContext context)
		{
			if (context.WorkPackages.Any())
				return;

			var models = context.AircraftModels.ToList();
			var allTasks = context.WorkTasks.ToList();

			foreach (var model in models)
			{
				var tasks = allTasks
					.Where(t => t.AircraftModelId == model.Id)
					.ToList();

				var wp1 = new WorkPackage
				{
					WorkPackageName = "100h Inspection",
					Description = "General inspection",
					AircraftModelId = model.Id,
					WorkTasks = tasks.Take(2).ToList()
				};

				var wp2 = new WorkPackage
				{
					WorkPackageName = "Engine Check",
					Description = "Engine maintenance",
					AircraftModelId = model.Id,
					WorkTasks = tasks.Skip(1).Take(2).ToList()
				};

				context.WorkPackages.AddRange(wp1, wp2);
			}

			context.SaveChanges();
		}
		private static void SeedWarehouse(AMSDbContext context)
		{
			if (context.WarehouseLocations.Any())
				return;

			var location = new WarehouseLocation
			{
				Code = "SHELF-A-01",
				Description = "Main Tool Shelf"
			};

			var tool = new Tool
			{
				PartNumber = "TW-001",
				Name = "Torque Wrench",
				Manufacturer = "SnapOn",
				SerialNumber = "SN-987654",
				IsCalibrated = true,
				WarehouseLocation = location
			};

			context.WarehouseLocations.Add(location);
			context.Tools.Add(tool);

			context.SaveChanges();
		}
		private static void SeedMaintenanceTasks(AMSDbContext context)
		{
			if (context.MaintenanceTasks.Any())
				return;

			MessageBox.Show("Seeding tasks...");

			var aircraftList = context.Aircraft.ToList();
			var personnelIds = context.Personnel.Select(p => p.Id).ToList();
			var workPackages = context.WorkPackages.ToList();

			var random = new Random();

			for (int i = 0; i < 100; i++)
			{
				var date = DateTime.Today.AddDays(-random.Next(0, 30));

				var status = (MaintenanceStatus)random.Next(0, 3);

				var task = new MaintenanceTask
				{
					TaskCode = $"TEST-{i:D3}",
					Description = $"Test task {i}",
					AircraftId = aircraftList.First().Id,
					WorkPackageId = workPackages[random.Next(workPackages.Count)].Id,
					ScheduledDate = date,
					Status = status,
					DueDate = null,
					CompletedDate = status == MaintenanceStatus.Completed
						? date.AddDays(random.Next(1, 5))
						: null
				};

				context.MaintenanceTasks.Add(task);
				context.SaveChanges();

				var assigned = personnelIds
					.OrderBy(x => random.Next())
					.Take(random.Next(1, personnelIds.Count));

				foreach (var pid in assigned)
				{
					context.MaintenanceAssignments.Add(new MaintenanceAssignment
					{
						MaintenanceTaskId = task.Id,
						PersonnelId = pid
					});
				}

				context.SaveChanges();
			}
		}
		private static void SeedWorkTasks(AMSDbContext context)
		{
			if (context.WorkTasks.Any())
				return;

			var models = context.AircraftModels.ToList();

			foreach (var model in models)
			{
				context.WorkTasks.AddRange(
					new WorkTask { WorkTaskName = "Oil Change", Duration = 2, AircraftModelId = model.Id },
					new WorkTask { WorkTaskName = "Hydraulic Check", Duration = 3, AircraftModelId = model.Id },
					new WorkTask { WorkTaskName = "Avionics Test", Duration = 4, AircraftModelId = model.Id }
				);
			}

			context.SaveChanges();
		}
		private static void SeedAdvancedWarehouseAndMaintenance(AMSDbContext context)
		{
			// TOOL TYPES
			if (!context.ToolTypes.Any())
			{
				var toolTypes = new List<ToolType>
		{
			new() { Name = "Wrench size 10" },
			new() { Name = "Wrench size 12" },
			new() { Name = "Wrench size 14" },
			new() { Name = "Socket set" },
			new() { Name = "Torque wrench" },
			new() { Name = "Screwdriver flat" },
			new() { Name = "Screwdriver Phillips" },
			new() { Name = "Hammer" },
			new() { Name = "Pliers" },
			new() { Name = "Allen key set" },
			new() { Name = "Cutting tool" },
			new() { Name = "Multimeter" },
			new() { Name = "Voltage tester" },
			new() { Name = "Wire stripper" },
			new() { Name = "Crimping tool" },
			new() { Name = "Hydraulic tester" },
			new() { Name = "Pressure gauge" },
			new() { Name = "Oil servicing unit" },
			new() { Name = "Inspection mirror" },
			new() { Name = "Flashlight" }
		};

				context.ToolTypes.AddRange(toolTypes);
				context.SaveChanges();
			}

			var toolTypesDb = context.ToolTypes.ToList();
			int GetTypeId(string name) => toolTypesDb.First(t => t.Name == name).Id;

			// LOCATIONS
			var locA = context.WarehouseLocations.FirstOrDefault(l => l.Code == "SHELF-A-01")
				?? new WarehouseLocation { Code = "SHELF-A-01", Description = "Main Shelf" };

			var locB = context.WarehouseLocations.FirstOrDefault(l => l.Code == "SHELF-B-02")
				?? new WarehouseLocation { Code = "SHELF-B-02", Description = "Secondary Shelf" };

			if (locA.Id == 0) context.WarehouseLocations.Add(locA);
			if (locB.Id == 0) context.WarehouseLocations.Add(locB);

			context.SaveChanges();

			// TOOLS
			if (!context.Tools.Any())
			{
				var tools = new List<Tool>();

				foreach (var type in toolTypesDb)
				{
					for (int i = 1; i <= 3; i++)
					{
						tools.Add(new Tool
						{
							Name = type.Name,
							PartNumber = $"PN-{type.Name.Substring(0, 3).ToUpper()}-{i:000}",
							SerialNumber = $"SN-{type.Name.Substring(0, 3).ToUpper()}-{i:000}",
							InventoryNumber = $"INV-{Guid.NewGuid().ToString()[..6]}",
							Manufacturer = "Generic",
							Model = "STD",
							WarehouseLocationId = i % 2 == 0 ? locA.Id : locB.Id,
							IsActive = true,
							ToolTypeId = type.Id
						});
					}
				}

				context.Tools.AddRange(tools);
				context.SaveChanges();
			}

			// WORK TASK ↔ TOOL TYPES
			if (!context.WorkTaskToolTypes.Any())
			{
				var wtOil = context.WorkTasks.FirstOrDefault(w => w.WorkTaskName == "Oil Change");
				var wtHydraulic = context.WorkTasks.FirstOrDefault(w => w.WorkTaskName == "Hydraulic Check");
				var wtAvionics = context.WorkTasks.FirstOrDefault(w => w.WorkTaskName == "Avionics Test");

				if (wtOil != null)
				{
					context.WorkTaskToolTypes.AddRange(
						new WorkTaskToolType { WorkTaskId = wtOil.Id, ToolTypeId = GetTypeId("Torque wrench") },
						new WorkTaskToolType { WorkTaskId = wtOil.Id, ToolTypeId = GetTypeId("Oil servicing unit") }
					);
				}

				if (wtHydraulic != null)
				{
					context.WorkTaskToolTypes.AddRange(
						new WorkTaskToolType { WorkTaskId = wtHydraulic.Id, ToolTypeId = GetTypeId("Pressure gauge") },
						new WorkTaskToolType { WorkTaskId = wtHydraulic.Id, ToolTypeId = GetTypeId("Hydraulic tester") }
					);
				}

				if (wtAvionics != null)
				{
					context.WorkTaskToolTypes.AddRange(
						new WorkTaskToolType { WorkTaskId = wtAvionics.Id, ToolTypeId = GetTypeId("Multimeter") },
						new WorkTaskToolType { WorkTaskId = wtAvionics.Id, ToolTypeId = GetTypeId("Voltage tester") }
					);
				}

				context.SaveChanges();
			}
		}
		private static void SeedSparePartTypes(AMSDbContext context)
		{
			if (context.SparePartTypes.Any())
				return;

			context.SparePartTypes.AddRange(
				new SparePartType
				{
					Name = "Hydraulic Pump",
					PartNumber = "SP-001",
					Manufacturer = "Generic",
					Description = "Hydraulic system spare part"
				},
				new SparePartType
				{
					Name = "Fuel Filter",
					PartNumber = "SP-002",
					Manufacturer = "Generic",
					Description = "Fuel system spare part"
				},
				new SparePartType
				{
					Name = "Oil Seal",
					PartNumber = "SP-003",
					Manufacturer = "Generic",
					Description = "Seal for engine/oil system"
				},
				new SparePartType
				{
					Name = "Bearing",
					PartNumber = "SP-004",
					Manufacturer = "Generic",
					Description = "Rotating assembly spare part"
				},
				new SparePartType
				{
					Name = "Sensor Unit",
					PartNumber = "SP-005",
					Manufacturer = "Generic",
					Description = "Avionics / monitoring component"
				}
			);

			context.SaveChanges();
		}
	}
}
