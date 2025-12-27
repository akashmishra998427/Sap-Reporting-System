using Microsoft.Extensions.Configuration;
using System.Data;

namespace DBlayer.SAP_DB
{
    public class CrystalReportFilterDL
    {
        private readonly ConnectionClass _Con;
        private readonly IConfiguration _configuration;
        string Query = string.Empty;

        public CrystalReportFilterDL(ConnectionClass con, IConfiguration configuration)
        {
            _Con = con;
            _configuration = configuration;
        }

        public async Task<DataTable> BindCardCode()
        {
            Query = "SELECT distinct \"CardCode\" FROM **DB**.OCRD;";
            return _Con.SapExecuteQryDataTable(Query);
        }

        public async Task<DataTable> BindGstRnNO(string CardCode)
        {
            Query = $@"SELECT DISTINCT t1.""GSTRegnNo"" FROM **DB**.OCRD t0
                            LEFT JOIN **DB**.crd1 t1 on t0.""CardCode"" = t1.""CardCode"" WHERE t0.""CardCode"" = '{CardCode}'
            ";
            return _Con.SapExecuteQryDataTable(Query);
        }

    }
}
