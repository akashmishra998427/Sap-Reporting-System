using EntityClass.ActivityLog;

namespace DBlayer.ActivityLog
{
    public class LogDataAccess
    {
        private readonly ConnectionClass _Conn;

        public LogDataAccess(ConnectionClass conn)
        {
            _Conn = conn;
        }

        public async Task<bool> InsertLogAsync(UserActivityLogEntity Entity)
        {
            if (Entity.PageUrl == "/") { return true; }

            else if (Entity.PageUrl == "/Admin/DashBoard") { return true; }

            else if (Entity.PageUrl == "/Admin/GetDashboardMenue") { return true; }

            else if (Entity.PageUrl == "/Admin/BindSAPMenu") { return true; }

            else if (Entity.ControllerName == "CompanyMasters") { return true; }

            else if (Entity.Parameters == "{}") { return true; }

            if (Entity.EmployeeCode == "Anonymous")
            {
                Entity.Remarks = "User Login";
            }

            string Query = $@"INSERT INTO UserActivityLog 
                                                (
                                                   EmployeeCode,UserName,UserRola,IpAddress,PageURL,ControllerName,ActioName,HttpMethod,Parameters,Remarks,MenueName
                                                )
	                          VALUES(
                                       '{Entity.EmployeeCode}', '{Entity.UserName}', '{Entity.UserRoal}' , '{Entity.IPAddress}','{Entity.PageUrl}',
                                       '{Entity.ControllerName}','{Entity.ActionName}', '{Entity.HttpMethod}', '{Entity.Parameters}','{Entity.Remarks}', 
                                       '{Entity.ControllerName}'
                                    )
            ";
            return await _Conn.ExecuteInsertUpdateDeleteQuery(Query);
        }
    }
}
