namespace EntityClass
{
    public class ReportDefinition
    {
        public string ApiEndpoint { get; set; }

        public HttpMethod Method { get; set; }

        public List<string> RequiredParams { get; set; } = new();
    }
    public enum ReportName
    {
        BP_Ledger,
        Sales_Register,
        Purchase_Register
    }

}
