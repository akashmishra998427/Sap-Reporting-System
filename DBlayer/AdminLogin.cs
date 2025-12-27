using System.Data;

namespace DBlayer
{
    public class AdminLogin
    {
        private readonly ConnectionClass connectionClass;
        string Query = @"";
        public AdminLogin(ConnectionClass connectionClass)
        {
            this.connectionClass = connectionClass;
        }
        public async Task<DataTable> BindSAPMenu(string EmployeeCode)
        {
            try
            {
                Query = $@" DECLARE @MenuID VARCHAR(MAX)
                    SELECT @MenuID = dbo.fn_DistinctWords(STRING_AGG(Show,',')) FROM ol_tblmainmenu 
                      WHERE type = 'SAP' AND ID in (Select MenuID FROM TBL_USER_Permissions_New T LEFT JOIN USER_RIGHT U on T.[LOGIN_NAME] = U.[LOGIN] 
                                      WHERE T.VIEW_PAGE = 1 and T.LOGIN_NAME = {EmployeeCode} Or U.[Paycode] = {EmployeeCode})
                     SELECT * from ol_tblmainmenu WHERE id IN (SELECT Item FROM dbo.Split(@MenuID,',')) AND type = 'SAP'"
                ;

                return await connectionClass.ExecuteQuerySelect(Query);
            }
            catch (Exception ex)
            {
                connectionClass.ExceptionLogs($"BindSAPMenu Data Access Error: {ex.Message} \n {ex.StackTrace}");
                throw;
            }
        }
        public async Task<DataTable> GetDashboardMenue()
        {
            try
            {
                Query = "SELECT * FROM ReportsMaster";

                return await connectionClass.ExecuteQuerySelect(Query);
            }
            catch (Exception ex)
            {
                connectionClass.ExceptionLogs($"GetDashboardMenue Data Access Error: {ex.Message} \n {ex.StackTrace}");
                throw;
            }
        }
    }
}
