namespace Lab2.DataAccess.Interfaces
{
    public interface IOwnerRepository
    {
        IEnumerable<Owner> GetAll();
        Owner? GetById(int id);
        int Add(Owner owner);
        void Update(Owner owner);
        void Delete(int id);
        IEnumerable<Car> GetCarsByOwnerId(int ownerId);
        IEnumerable<Owner> Search(string? number, string? name, string? surname);
    }
}
