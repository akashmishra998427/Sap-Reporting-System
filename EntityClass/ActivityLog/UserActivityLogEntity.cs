namespace EntityClass.ActivityLog
{
    public class UserActivityLogEntity
    {
        public long LogId { get; set; }
        public string EmployeeCode { get; set; }
        public string SessionId { get; set; }
        public string PageUrl { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string HttpMethod { get; set; }
        public string Parameters { get; set; }
        public string IPAddress { get; set; }
        public string Remarks { get; set; }
        public string MenueName { get; set; }
        public string UserName { get; set; }
        public string UserRoal { get; set; }
    }
}
