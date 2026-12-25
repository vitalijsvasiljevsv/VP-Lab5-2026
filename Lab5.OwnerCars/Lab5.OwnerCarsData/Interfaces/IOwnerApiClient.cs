namespace Lab5.OwnerCarsData.Interfaces;

public interface IOwnerApiClient
{
    Task<T[]> GetItemsAsync<T>(string url) where T : class;
}
