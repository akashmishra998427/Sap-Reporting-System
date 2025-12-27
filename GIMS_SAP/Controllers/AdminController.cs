using DBlayer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace GIMS_SAP.Controllers
{
    public class AdminController(AdminLogin login) : Controller
    {
        private readonly AdminLogin _Login = login;

        public IActionResult Login()
        {
            // _Filter.OnActionExecuting()
            return View();
        }

        public IActionResult DashBoard()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BindSAPMenu(string EmployeeCode)
        {
            try
            {

                DataTable dt = await _Login.BindSAPMenu(EmployeeCode);
                if (dt.Rows.Count > 0)
                {
                    var result = JsonConvert.SerializeObject(dt);
                    return Ok(result);
                }

                else
                {
                    return NotFound(new { success = false, message = "No menu items found for user" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardMenue()
        {
            try
            {
                DataTable dt = await _Login.GetDashboardMenue();
                if (dt.Rows.Count > 0)
                {
                    var result = JsonConvert.SerializeObject(dt);
                    return Ok(result);
                }
                else
                {
                    return NotFound(new { success = false, message = "No menu items found for user" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }
}
