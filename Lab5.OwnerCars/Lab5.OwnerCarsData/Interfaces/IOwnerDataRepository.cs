using Lab5.OwnerCarsData.Models;

namespace Lab5.OwnerCarsData.Interfaces;

public interface IOwnerDataRepository
{
    Task<Owner[]> GetListAsync();
    Task<Owner[]> SearchAsync(string? number, string? name, string? surname);
    Task<Car[]> GetCarsAsync(int ownerId);
}
