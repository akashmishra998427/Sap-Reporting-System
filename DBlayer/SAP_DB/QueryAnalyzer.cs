using System.Data;

namespace DBlayer.SAP_DB
{
    public class QueryAnalyzer
    {
        private readonly ConnectionClass _con;

        public QueryAnalyzer(ConnectionClass con)
        {
            _con = con;
        }

        /// <summary>
        /// Executes SAP query exactly as database would - no validation, no modification
        /// Returns raw results or throws exact database exceptions
        /// </summary>
        /// <param name="query">Raw SQL query to execute</param>
        /// <returns>DataTable with exact database results</returns>
        public DataTable AnalyzeQuery(string query)
        {
            return _con.AnalyzerQuery(query);
        }
    }
}
