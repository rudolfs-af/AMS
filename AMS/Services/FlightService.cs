using System;
using System.Collections.Generic;
using System.Linq;

using AMS.Data;
using AMS.Models.Operations;
using AMS.Models.HumanResources;
using AMS.Services.Validation;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class FlightService
	{
		private readonly AMSDbContext _context;
		public FlightService(AMSDbContext context) 
		{
			_context = context;
		}

		public void RegisterFlight(Flight flight, List<(int PersonnelId, int CrewRoleEntityId)> crewMembers)
		{
			// Validate crew members - temporary, will be replaced with proper validation logic
			FlightValidator.ValidateCrew(_context, crewMembers);

			// Validation of ATD and ATA
			if (flight.ATD >= flight.ATA)
				throw new ArgumentException("ATA must be later than ATD!");

			// FlightTime calculation
			flight.FlightTimeMinutes = (int)(flight.ATA - flight.ATD).TotalMinutes;

			if (flight.FlightTimeMinutes < 0)
				throw new ArgumentException("Flight time cannot be negative!");

			// Load Aircraft
			var aircraft = _context.Aircraft.FirstOrDefault(a => a.Id == flight.AircraftId) ?? 
				throw new ArgumentException("Aircraft not found!");

			// Update aircraft totals
			aircraft.TotalFlightMinutes += flight.FlightTimeMinutes;
			aircraft.TotalLandings += flight.Landings;

			// Add crew assignments
			foreach (var crew in crewMembers)
			{
				var crewAssignment = new FlightCrewAssignment
				{
					PersonnelId = crew.PersonnelId,
					CrewRoleEntityId = crew.CrewRoleEntityId
				};

				flight.CrewAssignments.Add(crewAssignment);
			}

			_context.Flights.Add(flight);
			_context.SaveChanges();
		}
	}
}
