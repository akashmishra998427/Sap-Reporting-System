using EntityClass;
using System.Data;

namespace DBlayer.Custom_DB
{
    public class Transaction_StatusData
    {
        private readonly ConnectionClass Conn;
        public Transaction_StatusData(ConnectionClass conn)
        {
            Conn = conn;
        }

        public async Task<DataTable> GetTrancationDetail(Transaction_StatusEntity Entity)
        {
            var Param = new Dictionary<string, object>
            {
                {"@Type", Entity.Type },
                {"@Status", Entity.Status },
                {"@FromDate", Entity.FromDate },
                {"@ToDate", Entity.ToDate },
                {"@PageNumber", Entity.PageNumber },
                {"@PageSize", Entity.PageSize },
                {"@SortColumn", Entity.SortColumn },
                {"@SortDirection", Entity.SortDirection },
                {"@SearchValue", Entity.SearchValue },
                {"@Message", Entity.Message }
            };

            string Query = $@"EXEC Sp_TransactionStatus @Type='{Entity.Type}',@Status = '{Entity.Status}', @FromDate = '{Entity.FromDate}',@ToDate = '{Entity.ToDate}',
                            @PageNumber='{Entity.PageNumber}',@PageSize = '{Entity.PageSize}', @SortColumn = '{Entity.SortColumn}',@SortDirection = '{Entity.SortDirection}',
                            @SearchValue = '{Entity.SearchValue}', @Message = '{Entity.Message}'";

            return await Conn.ExecuteProcedureAsync("Sp_TransactionStatus", Param);
        }

        public async Task<DataTable> BindMessage(Transaction_StatusEntity Entity)
        {
            var Param = new Dictionary<string, object>
            {
                {"@TableName",Entity.TableName },
                {"@Type","DropDowen" },

            };
            return await Conn.ExecuteProcedureAsync("Sp_TransactionStatus", Param);
        }
    }
}