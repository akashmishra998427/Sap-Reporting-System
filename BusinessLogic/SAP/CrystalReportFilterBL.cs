using DBlayer.SAP_DB;
using System.Data;

namespace BusinessLogic.SAP
{
    public class CrystalReportFilterBL
    {
        private readonly CrystalReportFilterDL _DL;

        public CrystalReportFilterBL(CrystalReportFilterDL dl)
        {
            _DL = dl;
        }

        public async Task<DataTable> BindCardCode()
        {
            return await _DL.BindCardCode();
        }

        public async Task<DataTable> BindGstRnNO(string CardCode)
        {
            return await _DL.BindGstRnNO(CardCode);
        }
    }
}
