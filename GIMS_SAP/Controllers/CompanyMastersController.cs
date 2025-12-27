using BusinessLogic.SAP;
using EntityClass;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace GIMS_SAP.Controllers
{
    public class CompanyMastersController : Controller
    {
        private readonly CompanyMaster _compMas;
        public CompanyMastersController(CompanyMaster compMas)
        {
            _compMas = compMas;
        }

        public string BindCompanyname()
        {
            DataTable dtCompanyName = new DataTable();
            var result = "";
            try
            {
                dtCompanyName = _compMas.BindCompanyname();
                result = JsonConvert.SerializeObject(dtCompanyName);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return result;
        }

        [HttpGet]
        public IActionResult BindPort()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindPort();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindAccount()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindAccount();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindSegments()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindSegments();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult UserSign()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.UserSign();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult UserSignMis()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.UserSignMis();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindDebitNoteCardName(string Actionds)
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindDebitNoteCardName(Actionds);
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindUserName(string Actionds)
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindUserName(Actionds);
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindBalance_confirmationCardName()
        {
            DataTable Port = new DataTable();
            var result = "";
            try
            {
                Port = _compMas.BindBalance_confirmationCardName();
                result = JsonConvert.SerializeObject(Port);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Response.Redirect("/Admin/Error");
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult BindObjectType(string Actions)
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindObjectType(Actions);
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
            ;
        }

        [HttpGet]
        public IActionResult CardCodeAndGroupName(string Levels)
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.CardCodeAndGroupName(Levels);
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
            ;
        }

        [HttpPost]
        public IActionResult CardCodeAndBplID([FromBody] ReportDowenlodEntity Entity)
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.CardCodeAndBplID(Entity.Action);
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
            ;
        }

        [HttpGet]
        public IActionResult GetAccounts()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.GetAccounts();   // BLL call
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindCardCode()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindCardCode();   // BLL call
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindRate()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindRate();   // BLL call
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindECode()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindECode();   // BLL call
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindItemsGroupName()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindItemsGroupName();
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindTC()
        {
            DataTable dt = new DataTable();
            var res = "";
            try
            {
                dt = _compMas.BindTC();
                res = JsonConvert.SerializeObject(dt);
            }
            catch (Exception ex)
            {
                Response.Redirect("Admin/Error");
            }
            return Ok(res);
        }

        [HttpGet]
        public IActionResult BindBuyerID()
        {
            try
            {
                DataTable dt = new DataTable();
                var Response = "";
                dt = _compMas.BindBuyerID();
                if (dt.Rows.Count > 0)
                {
                    Response = JsonConvert.SerializeObject(dt);
                    return Ok(Response);
                }
                else
                {
                    return StatusCode(500, new { success = false, Message = "No Data Found" });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
                return StatusCode(500, new { success = false, Message = $"{Ex.Message}" });
                throw Ex;
            }
        }

        [HttpGet]
        public IActionResult BindGroupdName(string CardName)
        {
            try
            {
                DataTable dt = new DataTable();
                var Response = "";
                dt = _compMas.BindGroupdName(CardName);
                if (dt.Rows.Count > 0)
                {
                    Response = JsonConvert.SerializeObject(dt);
                    return Ok(Response);
                }
                else
                {
                    return StatusCode(500, new { success = false, Message = "No Data Found" });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
                return StatusCode(500, new { success = false, Message = $"{Ex.Message}" });
                throw Ex;
            }
        }

        [HttpGet]
        public IActionResult BindCardName()
        {
            try
            {
                DataTable dt = new DataTable();
                var Response = "";
                dt = _compMas.BindCardName();
                if (dt.Rows.Count > 0)
                {
                    Response = JsonConvert.SerializeObject(dt);
                    return Ok(Response);
                }
                else
                {
                    return StatusCode(500, new { success = false, Message = "No Data Found" });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
                return StatusCode(500, new { success = false, Message = $"{Ex.Message}" });
                throw Ex;
            }
        }

        [HttpGet]
        public IActionResult BindStyle(string BuyerID)
        {
            if (BuyerID == "-- Please Select --")
            {
                BuyerID = "";
            }
            try
            {
                DataTable dt = new DataTable();
                var Response = "";
                dt = _compMas.BindStyle(BuyerID);
                if (dt.Rows.Count > 0)
                {
                    Response = JsonConvert.SerializeObject(dt);
                    return Ok(Response);
                }
                else
                {
                    return StatusCode(500, new { success = false, Message = "No Data Found" });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
                return StatusCode(500, new { success = false, Message = $"{Ex.Message}" });
                throw Ex;
            }
        }

        [HttpGet]
        public IActionResult BindKeyNumber(string StyleID)
        {
            if (StyleID == "-- Please Select --")
            {
                StyleID = "";
            }
            try
            {
                DataTable dt = new DataTable();
                var Response = "";
                dt = _compMas.BindKeyNumber(StyleID);
                if (dt.Rows.Count > 0)
                {
                    Response = JsonConvert.SerializeObject(dt);
                    return Ok(Response);
                }
                else
                {
                    return StatusCode(500, new { success = false, Message = "No Data Found" });
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
                return StatusCode(500, new { success = false, Message = $"{Ex.Message}" });
                throw Ex;
            }
        }
    }
}
