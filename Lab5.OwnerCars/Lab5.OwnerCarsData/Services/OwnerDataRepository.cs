using Lab5.OwnerCarsData.Interfaces;
using Lab5.OwnerCarsData.Models;

namespace Lab5.OwnerCarsData.Services;

public class OwnerDataRepository(IOwnerApiClient apiClient) : IOwnerDataRepository
{
    public Task<Owner[]> GetListAsync()
    {
        return apiClient.GetItemsAsync<Owner>(OwnerApiConstants.OwnersUrl);
    }

    public Task<Owner[]> SearchAsync(string? number, string? name, string? surname)
    {
        var url = $"{OwnerApiConstants.OwnersUrl}/search" +
                  $"?number={Uri.EscapeDataString(number ?? string.Empty)}" +
                  $"&name={Uri.EscapeDataString(name ?? string.Empty)}" +
                  $"&surname={Uri.EscapeDataString(surname ?? string.Empty)}";
        return apiClient.GetItemsAsync<Owner>(url);
    }

    public Task<Car[]> GetCarsAsync(int ownerId)
    {
        return apiClient.GetItemsAsync<Car>($"{OwnerApiConstants.OwnersUrl}/{ownerId}/{OwnerApiConstants.CarsUrl}");
    }
}
