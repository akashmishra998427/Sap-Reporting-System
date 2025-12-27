using BusinessLogic.CrystalReportServices;
using EntityClass;
using Microsoft.AspNetCore.Mvc;

namespace GIMS_SAP.Controllers
{
    public class CrystalReport_ServicesController(IHttpClientFactory factory, IConfiguration configuration) : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory = factory;
        private readonly IConfiguration _configuration = configuration;

        [HttpPost]
        public async Task<IActionResult> Report(ReportName reportType, [FromQuery] Dictionary<string, string?> parameters)
        {
            try
            {
                var pdf = await GetReportAsync(reportType, parameters);
                return File(pdf, "application/pdf");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"Report type '{reportType}' not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        public async Task<byte[]> GetReportAsync(ReportName reportType, IDictionary<string, string?> parameters)
        {
            if (!ReportRegistry.Reports.TryGetValue(reportType, out var definition))
            {
                throw new KeyNotFoundException($"Report type '{reportType}' not found in registry");
            }

            var baseUrl = _configuration["Apisettings:CrystalReportService"];
            var client = _httpClientFactory.CreateClient();

            HttpResponseMessage response;

            if (definition.Method == HttpMethod.Get)
            {
                var query = string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value ?? "")}"));
                var url = $"{baseUrl}{definition.ApiEndpoint}?{query}";
                response = await client.GetAsync(url);
            }
            else
            {
                var url = $"{baseUrl}{definition.ApiEndpoint}";
                response = await client.PostAsJsonAsync(url, parameters);
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Report service failed with status {response.StatusCode}");
            }

            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}


