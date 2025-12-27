using BusinessLogic.SAP;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace GIMS_SAP.Controllers
{
    public class CrystalReportFilterController : Controller
    {
        private readonly CrystalReportFilterBL _BL;
        private readonly IConfiguration _configuration;

        public CrystalReportFilterController(CrystalReportFilterBL BL, IConfiguration configuration)
        {
            _BL = BL;
            _configuration = configuration;
        }


        public ActionResult Index()
        {
            ViewBag.ReportBaseUrl = _configuration["Apisettings:CrystalReportService"];
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BindCardCode()
        {
            DataTable dt = await _BL.BindCardCode();
            if (dt.Rows.Count > 0)
            {
                var Res = JsonConvert.SerializeObject(dt);
                return Ok(Res);
            }
            else
            {
                return BadRequest("Data not found");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BindGstRnNO(string CardCode)
        {
            DataTable dt = await _BL.BindGstRnNO(CardCode);
            if (dt.Rows.Count > 0)
            {
                var Res = JsonConvert.SerializeObject(dt);
                return Ok(Res);
            }
            else
            {
                return BadRequest("Data not found!");
            }
        }

    }
}
