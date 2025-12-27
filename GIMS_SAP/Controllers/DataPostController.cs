using BusinessLogic;
using EntityClass;
using Microsoft.AspNetCore.Mvc;

namespace GIMS_SAP.Controllers
{
    public class DataPostController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly PostData_BL postData_BL;

        public DataPostController(IConfiguration configuration, PostData_BL Databl)
        {
            _configuration = configuration;
            postData_BL = Databl;
        }

        public IActionResult ImportExcal(string? reportName)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessExcelFile(IFormFile excelFile, string reportName)
        {
            try
            {
                if (excelFile == null || excelFile.Length == 0)
                {
                    return Json(new { success = false, message = "No file uploaded" });
                }

                var maxFileSizeMB = _configuration.GetValue<int>("ExcelProcessing:MaxFileSizeMB", 10);
                var allowedExtensions = _configuration.GetSection("ExcelProcessing:AllowedExtensions").Get<string[]>() ?? new[] { ".xls", ".xlsx" };
                var uploadPath = _configuration.GetValue<string>("ExcelProcessing:UploadPath", "wwwroot/uploads");

                var maxFileSizeBytes = maxFileSizeMB * 1024 * 1024;
                if (excelFile.Length > maxFileSizeBytes)
                {
                    return Json(new { success = false, message = $"File size exceeds {maxFileSizeMB}MB limit" });
                }

                var fileExtension = Path.GetExtension(excelFile.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new { success = false, message = $"Invalid file format. Allowed formats: {string.Join(", ", allowedExtensions)}" });
                }

                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), uploadPath);
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var fileName = $"{Guid.NewGuid()}_{excelFile.FileName}";
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await excelFile.CopyToAsync(stream);
                }

                var dataTable = postData_BL.ReadExcelWithClosedXml(filePath);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    int result = await postData_BL.ProcessDataByReportName(dataTable, reportName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }

                    if (result > 0)
                    {
                        return Ok(new
                        {
                            success = true,
                            message = $"Excel data processed successfully for {reportName}",
                            recordCount = dataTable.Rows.Count
                        }
                        );
                    }

                    else
                    {
                        return StatusCode(500,
                            new { success = false, message = "Error processing data to database" }
                        );
                    }
                }
                else
                {
                    return StatusCode(500,
                        new { success = false, message = "No data found in Excel file" }
                    );
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    new { success = false, message = $"Error processing file: {ex.Message}" }
                );
            }
        }

        [HttpPost]
        public async Task<IActionResult> DownloadExcelData([FromBody] PostDataEntity Entity)
        {
            try
            {
                switch (Entity.ReportName)
                {
                    case "DBK":
                        if (Entity.FileName == "Blank Sheet")
                        {
                            Entity.FileName = "DBK_Blank";
                        }
                        else
                        {
                            Entity.FileName = "DBK_Example";
                        }
                        break;

                    case "ROSCTL":
                        if (Entity.FileName == "Blank Sheet")
                        {
                            Entity.FileName = "ROSCTL_Blank";
                        }
                        else
                        {
                            Entity.FileName = "ROSCTL_Example";
                        }
                        break;

                    case "IGST":
                        if (Entity.FileName == "Blank Sheet")
                        {
                            Entity.FileName = "IGST_Blank";
                        }
                        else
                        {
                            Entity.FileName = "IGST_Example";
                        }
                        break;

                    case "Incoming Payments":
                        if (Entity.FileName == "Blank Sheet")
                        {
                            Entity.FileName = "Payment_Blank";
                        }
                        else
                        {
                            Entity.FileName = "Payment_Example";
                        }
                        break;
                    default:
                        break;
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "DowenlodExelTamplets", Entity.FileName + ".xlsx");

                if (!System.IO.File.Exists(filePath))
                {
                    return Json(new { success = false, message = "Template file not found." });
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Entity.FileName
                );
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while downloading template." });
            }
        }
    }
}
