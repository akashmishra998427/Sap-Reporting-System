using System.Data;
using ClosedXML.Excel;
using DBlayer;

namespace BusinessLogic
{
    public class PostData_BL
    {
        private readonly PostData_DL dataPost_DL;
        private readonly ConnectionClass connection;
        public PostData_BL(PostData_DL DataPost_DL, ConnectionClass connection)
        {
            dataPost_DL = DataPost_DL;
            this.connection = connection;
        }

        public DataTable ReadExcelWithClosedXml(string filePath)
        {
            DataTable dt = new DataTable();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheets.First();
                bool firstRow = true;

                foreach (var row in worksheet.RowsUsed())
                {
                    if (firstRow)
                    {
                        foreach (var cell in row.CellsUsed())
                        {
                            dt.Columns.Add(cell.Value.ToString());
                        }

                        firstRow = false;
                    }
                    else
                    {
                        var dataRow = dt.NewRow();
                        int i = 0;
                        foreach (var cell in row.CellsUsed())
                        {
                            dataRow[i] = cell.Value.ToString();
                            i++;
                        }
                        dt.Rows.Add(dataRow);
                    }
                }
            }
            return dt;
        }

        public async Task<int> ProcessDataByReportName(DataTable dataTable, string reportName)
        {
            try
            {
                switch (reportName)
                {
                    case "Incoming Payments":
                        return await dataPost_DL.PostDataIncomingPayment(dataTable);
                    case "DBK":
                        return await dataPost_DL.PostDataDBK(dataTable);
                    case "ROSCTL":
                        return await dataPost_DL.PostDataROSCTL(dataTable);
                    case "IGST":
                        return await dataPost_DL.PostDataIGST(dataTable);
                    default:
                        throw new Exception($"Unknown report name: {reportName}");
                }
            }
            catch (Exception ex)
            {
                connection.ExceptionLogs($"Error processing {reportName} data: {ex.Message}");
                throw ex;
            }
        }
    }
}
