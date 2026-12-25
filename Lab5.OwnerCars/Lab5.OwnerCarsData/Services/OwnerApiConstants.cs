using Microsoft.Maui.Devices;

namespace Lab5.OwnerCarsData.Services;

public static class OwnerApiConstants
{
    public static readonly string BaseAddress = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:64232"
        : "http://localhost:64232";

    public const string OwnersUrl = "api/owner";
    public const string CarsUrl = "cars";
}
