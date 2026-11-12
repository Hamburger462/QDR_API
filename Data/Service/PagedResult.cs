namespace QDR_Server.Data.Service
{
    public record PagedResult<T>(List<T> items, int page, int? size = 10);
}
