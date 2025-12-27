using System.Data;
using DBlayer.SAP_DB;
using Microsoft.AspNetCore.Mvc;

namespace GIMS_SAP.Controllers
{
    public class QueryAnalyzerController : Controller
    {
        private readonly QueryAnalyzer _analyse;

        public QueryAnalyzerController(QueryAnalyzer analyse)
        {
            _analyse = analyse;
        }

        public IActionResult ExecuteSapQuery()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ExecuteSap_Query([FromBody] QueryRequest request)
        {
            try
            {
                string query = request?.Query;
                if (string.IsNullOrEmpty(query))
                {
                    throw new ArgumentException("Query cannot be empty");
                }
                var dt = _analyse.AnalyzeQuery(query);
                var jsonData = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var rowDict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        rowDict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                    }
                    jsonData.Add(rowDict);
                }
                return Ok(new { success = true, data = jsonData, rowCount = dt.Rows.Count });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, error = ex.Message });
            }
        }
    }
    public class QueryRequest
    {
        public string Query { get; set; }
    }
}
