using AMS.Data;
using AMS.Models.HumanResources;
using Microsoft.EntityFrameworkCore;

namespace AMS.Services
{
	public class PersonnelService
	{
		private readonly AMSDbContext _context;

		public PersonnelService(AMSDbContext context)
		{
			_context = context;
		}

		public List<Personnel> GetAll(bool includeInactive)
		{
			var query = _context.Personnel.AsQueryable();

			if (!includeInactive)
				query = query.Where(p => p.IsActive);

			return query
				.OrderBy(p => p.LastName)
				.ThenBy(p => p.FirstName)
				.ToList();
		}

		public void Create(Personnel person)
		{
			_context.Personnel.Add(person);
			_context.SaveChanges();
		}

		public void Update(Personnel person)
		{
			_context.Personnel.Update(person);
			_context.SaveChanges();
		}

		public void SetActive(int id, bool isActive)
		{
			var person = _context.Personnel.FirstOrDefault(p => p.Id == id);

			if (person == null)
				return;

			person.IsActive = isActive;
			_context.SaveChanges();
		}

		public bool ExistsPersonnelNumber(string number, int? excludeId = null)
		{
			return _context.Personnel.Any(p =>
				p.PersonnelNumber == number &&
				(excludeId == null || p.Id != excludeId));
		}
	}
}