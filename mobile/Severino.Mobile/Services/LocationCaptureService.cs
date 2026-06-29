namespace Severino.Mobile.Services;

public interface ILocationCaptureService
{
    Task<(decimal? Latitude, decimal? Longitude, string? ErrorMessage)> CaptureCurrentLocationAsync(CancellationToken cancellationToken = default);
}

public sealed class LocationCaptureService : ILocationCaptureService
{
    public async Task<(decimal? Latitude, decimal? Longitude, string? ErrorMessage)> CaptureCurrentLocationAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                return (null, null, "Permissao de localizacao negada.");
            }

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request, cancellationToken);

            if (location is null)
            {
                return (null, null, "Nao foi possivel obter sua localizacao agora.");
            }

            return ((decimal)location.Latitude, (decimal)location.Longitude, null);
        }
        catch (FeatureNotSupportedException)
        {
            return (null, null, "Localizacao nao suportada neste dispositivo.");
        }
        catch (FeatureNotEnabledException)
        {
            return (null, null, "Ative o GPS para capturar sua localizacao.");
        }
        catch (PermissionException)
        {
            return (null, null, "Permissao de localizacao negada.");
        }
        catch (Exception ex)
        {
            return (null, null, $"Erro ao obter localizacao: {ex.Message}");
        }
    }
}