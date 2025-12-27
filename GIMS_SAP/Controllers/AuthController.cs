using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GIMS_SAP.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> GetLogin(string EmployeeCode, string Password)
        {
            try
            {
                string BaseUrl = _config["Apisettings:coreApi"];

                using (var client = new HttpClient())
                {
                    var URL = $"{BaseUrl}/Login/GetLogin?code={EmployeeCode}&pwd={Password}";

                    using (HttpResponseMessage Response = await client.PostAsync(URL, null))
                    {
                        if (Response.IsSuccessStatusCode)
                        {
                            HttpContext.Session.SetString("EmployeeCode", EmployeeCode);
                            HttpContext.Session.SetString("Password", Password);
                            HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString());

                            var responseMessage = await Response.Content.ReadAsStringAsync();
                            dynamic result = JsonConvert.DeserializeObject(responseMessage);
                            string UserName = result.userName;
                            string UserRoal = result.userRole;
                            HttpContext.Session.SetString("UserName", UserName);
                            HttpContext.Session.SetString("UserRole", UserRoal);
                            return Ok(responseMessage);
                        }
                        else
                        {
                            return StatusCode((int)Response.StatusCode,
                                new { success = false, message = "There was an error with the external API!" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    new { success = false, message = "An internal server error occurred." });
            }
        }
    }
}
