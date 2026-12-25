using Lab2.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab2.DataAccess.Services
{
    public class OwnerRepositoryService : IOwnerRepository
    {
        private readonly CarDbContext _dbContext;

        public OwnerRepositoryService(CarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Owner> GetAll()
        {
            return _dbContext.Owners.AsNoTracking().ToList();
        }

        public Owner? GetById(int id)
        {
            return _dbContext.Owners
                .Include(owner => owner.Cars)
                .FirstOrDefault(owner => owner.Id == id);
        }

        public int Add(Owner owner)
        {
            _dbContext.Owners.Add(owner);
            _dbContext.SaveChanges();
            return owner.Id;
        }

        public void Update(Owner owner)
        {
            var existing = _dbContext.Owners.FirstOrDefault(item => item.Id == owner.Id);
            if (existing == null)
            {
                return;
            }

            existing.Name = owner.Name;
            existing.Surname = owner.Surname;
            existing.Number = owner.Number;
            _dbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var owner = GetById(id);
            if (owner == null)
            {
                return;
            }

            _dbContext.Owners.Remove(owner);
            _dbContext.SaveChanges();
        }

        public IEnumerable<Car> GetCarsByOwnerId(int ownerId)
        {
            return _dbContext.Cars.AsNoTracking().Where(car => car.OwnerId == ownerId).ToList();
        }

        public IEnumerable<Owner> Search(string? number, string? name, string? surname)
        {
            var query = _dbContext.Owners.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(number))
            {
                query = query.Where(owner => owner.Number == number);
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(owner => owner.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(surname))
            {
                query = query.Where(owner => owner.Surname.Contains(surname));
            }

            return query.ToList();
        }
    }
}
