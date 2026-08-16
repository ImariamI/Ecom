namespace Ecom.API.Helper
{
    public class Pagination<T>where T : class
    {
        public Pagination(int pageNumber, int pageSize, int totalCount, IReadOnlyList<T> items)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
            Items = items;
        }

        public int PageNumber  { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public IReadOnlyList<T> Items { get; set; } = new List<T>();
    }
}
