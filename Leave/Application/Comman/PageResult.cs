using System.Diagnostics.Eventing.Reader;

namespace Leave.Application.Comman
{
    public class PageResult<T> where T : class
    {
        public IReadOnlyList<T> data { get;  set; } = new List<T>();
        public int CurrentPage { get;  set; }
        public int TotalPage { get;  set; }
        public int PageSize { get;  set; }
        public int TotalCount { get;  set; }
    }
}
