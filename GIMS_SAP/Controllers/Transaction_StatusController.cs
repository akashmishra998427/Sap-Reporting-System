using System.Data;
using BusinessLogic.Transfer_Status;
using ClosedXML.Excel;
using EntityClass;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GIMS_SAP.Controllers
{
    public class Transaction_StatusController : Controller
    {
        private readonly Transaction_Status Trans;

        public Transaction_StatusController(Transaction_Status trans)
        {
            Trans = trans;
        }

        public IActionResult Transaction_Status()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetTranscationDetails([FromBody] Transaction_StatusEntity Entity)
        {
            try
            {
                Entity.PageNumber = Entity.PageNumber <= 0 ? 1 : Entity.PageNumber;
                Entity.PageSize = Entity.PageSize <= 0 ? 250 : Entity.PageSize;
                Entity.SortDirection = string.IsNullOrEmpty(Entity.SortDirection) ? "ASC" : Entity.SortDirection;
                DataTable result = await Trans.GetTrancationDetail(Entity);
                if (result.Rows.Count > 0)
                {
                    int totalRecords = result.Rows.Count > 0 ? Convert.ToInt32(result.Rows[0]["TotalCount"]) : 0;
                    var dataList = new List<Dictionary<string, object>>();
                    foreach (DataRow row in result.Rows)
                    {
                        var rowDict = new Dictionary<string, object>();
                        foreach (DataColumn column in result.Columns)
                        {
                            if (column.ColumnName != "RowNum" && column.ColumnName != "TotalCount")
                            {
                                rowDict[column.ColumnName] = row[column] == DBNull.Value ? null : row[column];
                            }
                        }
                        dataList.Add(rowDict);
                    }

                    var response = new
                    {
                        data = dataList,
                        totalRecords = totalRecords,
                        totalPages = (int)Math.Ceiling((double)totalRecords / Entity.PageSize),
                        currentPage = Entity.PageNumber,
                        pageSize = Entity.PageSize,
                        hasNextPage = Entity.PageNumber * Entity.PageSize < totalRecords,
                        hasPreviousPage = Entity.PageNumber > 1
                    };

                    return Ok(JsonConvert.SerializeObject(response));
                }
                else
                {
                    var emptyResponse = new
                    {
                        data = new List<object>(),
                        totalRecords = 0,
                        totalPages = 0,
                        currentPage = 1,
                        pageSize = Entity.PageSize,
                        hasNextPage = false,
                        hasPreviousPage = false
                    };

                    return Ok(JsonConvert.SerializeObject(emptyResponse));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BindMessage([FromBody] Transaction_StatusEntity Entity)
        {
            DataTable Result = await Trans.BindMessage(Entity);
            if (Result.Rows.Count > 0)
            {
                var Response = JsonConvert.SerializeObject(Result);
                return Ok(Response);
            }
            else
            {
                return NotFound("Message Not Found");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DownloadToExcel([FromBody] Transaction_StatusEntity Entity)
        {
            DataTable Result = await Trans.GetTrancationDetail(Entity);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Asset Details");
                worksheet.Cell(1, 1).InsertTable(Result);
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(), $"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{Entity.Type}.xlsx");
                }
            }
        }

    }
}