namespace EntityClass
{
    public class Transaction_StatusEntity
    {
        public string Type { get; set; } = "";
        public string Status { get; set; } = "";
        public string FromDate { get; set; } = "";
        public string ToDate { get; set; } = "";
        public string TableName { get; set; }
        public string Message { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 250;
        public string SortColumn { get; set; } = "";
        public string SortDirection { get; set; } = "ASC";
        public string SearchValue { get; set; } = "";
    }

    public class PaginatedResponse<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }
}