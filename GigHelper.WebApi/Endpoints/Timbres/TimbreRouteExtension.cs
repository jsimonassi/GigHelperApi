namespace GigHelper.Endpoints.Timbres;

public static class TimbreRouteExtension
{
    public static void MapTimbreEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCreateTimbre();
    }
}