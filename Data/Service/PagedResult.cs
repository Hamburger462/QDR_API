namespace QDR_Server.Data.Service
{
    public record PagedResult<T>(List<T> items, Guid cursorId, bool hasMore);
}
