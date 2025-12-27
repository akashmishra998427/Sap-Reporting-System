using EntityClass;

namespace BusinessLogic.CrystalReportServices
{
    public static class ReportRegistry
    {

        public static readonly Dictionary<ReportName, ReportDefinition> Reports =
        new()
        {
            [ReportName.BP_Ledger] = new ReportDefinition
            {
                ApiEndpoint = "Reports/BP_Ledger",
                Method = HttpMethod.Post,
                RequiredParams = new()
                {
                    "CardCode",
                    "GstNo",
                    "CardType",
                    "FromDate",
                    "ToDate"
                }
            }
        };
    }
}
