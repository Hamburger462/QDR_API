namespace QDR_Server.Services.Paging
{
    public static class Paginator
    {
        public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int page, int size)
        {
            page = Math.Max(page, 1);
            size = Math.Clamp(size, 1, 50);

            return query
                .Skip((page - 1) * size)
                .Take(size);
        }
    }
}
