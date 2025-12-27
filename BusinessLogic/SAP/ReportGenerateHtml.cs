using CommonLogic;
using DBlayer;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BusinessLogic.ReportGenerateHtml
{
    public class ReportGenerateHtml
    {
        private readonly ReportGenerateData _rptData;
        public ReportGenerateHtml(ReportGenerateData rptData)
        {
            _rptData = rptData;
        }

        private static string RefineDecimal_Points(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            if (decimal.TryParse(value.ToString(), out var d))
                return d.ToString("N2");
            return value.ToString();
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // TDSSummaryreportHtml Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string TDSSummaryreportHtml(string Fromdate, string Todate, string CompneyName)
        {

            float FABRICATIONSubTotalAmt = 0;
            float EMBROIDERYSubTotalAmt = 0;
            float PRINTINGSubTotalAmt = 0;
            float OthersSubTotalAmt = 0;
            float TDSSubTotalAmt = 0;
            float SubTotal = 0;
            DataTable dt = _rptData.TDSSummaryReportData(Fromdate, Todate, CompneyName);
            string GstInNo = dt.Rows[1]["U_GSTIN"].ToString();
            StringBuilder sb = new StringBuilder();
            sb.Append("<table style='width:1035px;'>");
            sb.Append("<tr style='text-align:center; font-size:22px;'><td><b>RICHACO EXPORTS PRIVATE LIMITED (FORMERLY KNOWN AS RICHA & CO)</b></td></tr>");
            sb.Append($"<tr style='text-align:center; font-size:22px;'><td><b>GST No: {GstInNo}</b></td></tr>");
            sb.Append($"<tr style='text-align:center;'><td><h4>T. D. S. SUMMARY FROM <span id='spnfromdate'>{Fromdate}</span> TO <span id='spntodate'>{Todate}</span></h4></td></tr>");
            sb.Append("<tr style='text-align:left;'><td style='padding-left:2%;'><h4>94C- Contractor</h4></td></tr>");
            sb.Append("<tr><td><table style='width:100%; min-height:10%; border:1px solid black; border-collapse:collapse; font-size:13px;'><thead><tr>");
            sb.Append("<th style='border:1px solid black; width:300px;  padding-left:5px;'>NAME OF SUPPLIER</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>FABRICATION</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>EMBROIDERY</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>PRINTING & DYEING VAT</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>OTHERS</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>T. D. S.</th>");
            sb.Append("<th style='text-align:center; border:1px solid black; width:10px;'>TOTAL</th>");
            sb.Append("</tr></thead><tbody id='tbody_tbl_tdsreport'>");
            foreach (DataRow row in dt.Rows)
            {
                FABRICATIONSubTotalAmt += CommonConversions.ConvertStringToFloat(row["FABRICATIONAmt"].ToString());
                EMBROIDERYSubTotalAmt += CommonConversions.ConvertStringToFloat(row["EMBROIDERYAmt"].ToString());
                PRINTINGSubTotalAmt += CommonConversions.ConvertStringToFloat(row["PRINTINGAmt"].ToString());
                OthersSubTotalAmt += CommonConversions.ConvertStringToFloat(row["OtherAmt"].ToString());
                TDSSubTotalAmt += CommonConversions.ConvertStringToFloat(row["TDS"].ToString());
                SubTotal += CommonConversions.ConvertStringToFloat(row["Total"].ToString());
                sb.Append("<tr style='height: 40px;' >");
                sb.Append($"<td style='border:1px solid black; font-size:12px; padding-left:5px;'><div style='float:left' >{row["Party Name"]}</div> <div style='float:right; padding-right:5px;'>(<b>{row["GST NO"]}</b>)</div></td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["FABRICATIONAmt"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["FABRICATIONAmt"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["EMBROIDERYAmt"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["EMBROIDERYAmt"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["PRINTINGAmt"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["PRINTINGAmt"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["OtherAmt"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["OtherAmt"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black;  font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["TDS"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["TDS"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black;  font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["Total"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["Total"].ToString(), 2))}</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("<tfoot><tr style='height: 40px;'>");
            sb.Append("<td style='border:1px solid black;   padding-left:1%;'><b>Total :-</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(FABRICATIONSubTotalAmt == 0 ? "" : FABRICATIONSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(EMBROIDERYSubTotalAmt == 0 ? "" : EMBROIDERYSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(PRINTINGSubTotalAmt == 0 ? "" : PRINTINGSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(OthersSubTotalAmt == 0 ? "" : OthersSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(TDSSubTotalAmt == 0 ? "" : TDSSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='border:1px solid black; font-size:13px; text-align:right; padding-right:5px;'><b>{(SubTotal == 0 ? "" : SubTotal.ToString("N2"))}</b></td></tr></tfoot>");
            sb.Append("</table></td></tr></table>");
            return sb.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // TDSSummaryreportHtml End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // TDSRegisterreportHtml Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string TDSRegisterreportHtml(string Companyname, string Fromdate, string Todate)
        {
            DataTable dt = _rptData.TDSRegisterreportData(Companyname, Fromdate, Todate);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table style='width:1035px; table-layout:fixed;'>");
            sb.Append("    <tr style='text-align:center; font-size:22px;'>");
            sb.Append("        <td>");
            sb.Append("            <b>RICHACO EXPORTS PRIVATE LIMITED (FORMERLY KNOWN AS RICHA & CO)</b>");
            sb.Append("        </td>");
            sb.Append("    </tr>");
            sb.Append("    <tr style='text-align:center;'>");
            sb.Append("        <td>");
            sb.Append("            <b>GSTIN : </b>");
            sb.Append("        </td>");
            sb.Append("    </tr>");
            sb.Append("    <tr style='text-align:center;'>");
            sb.Append("        <td>");
            sb.Append("            <b>T. D. S. REGISTER</b>");
            sb.Append("        </td>");
            sb.Append("    </tr>");
            sb.Append("    <tr style='text-align:center;'>");
            sb.Append("        <td>");
            sb.Append($"            <b>FROM <span id='spnfromdate'>{Fromdate}</span> TO <span id='spntodate'>{Todate}</span></b>");
            sb.Append("        </td>");
            sb.Append("    </tr>");
            sb.Append("    <tr>");
            sb.Append("        <td>");
            sb.Append("            <table style='width:100%; min-height:10%; border-collapse:collapse; font-size:12px; table-layout:fixed; margin-top:15px;'>");
            sb.Append("                <thead>");
            sb.Append("                    <tr style='padding:2px;vertical-align:top;'>");
            sb.Append("                        <th style='border:1px solid black; border-bottom:none;' rowspan='1' >Voucher No</th>");
            sb.Append("                        <th style='border:1px solid black; width: 67px;' rowspan='3'  >Bill No / <br />Bill Date</th>");
            sb.Append("                        <th style='border:1px solid black; ' rowspan='3' colspan='2'  >Name Of Supplier</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='1' colspan='2'>FABRICATION</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='1' colspan='2'>EMBROIDERY</th>");
            sb.Append("                        <th style='border:1px solid black; ' rowspan='1' colspan='2'>PRINTING & DYEING</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='1' colspan='2'>OTHERS 1</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='1' colspan='2'>OTHERS 2</th>");
            sb.Append("                        <th style='border:1px solid black; ' rowspan='3'>T. D. S.</th>");
            sb.Append("                        <th style='border:1px solid black;  text-align:right' rowspan='3' colspan='2'>GST SUMMARY<br /> Taxable Value<br /> GST %</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:right' rowspan='3' colspan='2'>Taxiable Value<br /> Non-Taxable<br /> round Off<br /> Advance Gross</th>");
            sb.Append("                    </tr>");
            sb.Append("                    <tr style=''>");
            sb.Append("                        <th style='border:1px solid black; border-top:none;' rowspan='2'>E-Invoice</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='2'>HSN Code</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='2'>SAC Code</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' rowspan='2' colspan='2'>Taxable Value</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' colspan='2'>CGST</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' colspan='2'>SGST</th>");
            sb.Append("                        <th style='border:1px solid black; text-align:center;' colspan='2'>IGST</th>");
            sb.Append("                    </tr>");
            sb.Append("                    <tr style='border:1px solid black; text-align:center;'>");
            sb.Append("                        <th style='border:1px solid black; width:40px;'>%</th>");
            sb.Append("                        <th style='border:1px solid black;'>Value</th>");
            sb.Append("                        <th style='border:1px solid black; width:40px;'>%</th>");
            sb.Append("                        <th style='border:1px solid black;'>Value</th>");
            sb.Append("                        <th style='border:1px solid black; width:40px;'>%</th>");
            sb.Append("                        <th style='border:1px solid black;'>Value</th>");
            sb.Append("                    </tr>");
            sb.Append("                </thead>");
            sb.Append("<tbody>");
            foreach (DataRow row in dt.Rows)
            {
                var groupCount = Convert.ToInt32(row["GroupCount"].ToString()) + 1;
                if (row["RowID"].ToString() == "1")
                {
                    sb.Append("    <tr style=' border:1px solid black; vertical-align:top; font-size:10px;border-style: solid;'>");
                    sb.Append("        <td style='border:1px solid black; border-bottom:none;'   rowspan='" + groupCount + "' >" + row["DocEntry"].ToString() + " / " + row["U_EInvoice"].ToString() + " </td>");
                    sb.Append("        <td style='border:1px solid black; border-bottom:none;'   rowspan='" + groupCount + "' >" + row["Bill No"].ToString() + " / " + (row["Bill Date"].ToString() != "" ? Convert.ToDateTime(row["Bill Date"]).ToString("dd/mm/yyy") : "") + "</td>");
                    sb.Append("        <td style='border:1px solid black;'  rowspan='" + groupCount + "' colspan='2' >" + row["CardName"].ToString() + "</td>");
                    sb.Append("        <td style='border:1px solid black; border-bottom:none;' colspan='10' ><b>" + row["CustRefNo"].ToString() + "</b></td>");
                    sb.Append("        <td style='border:1px solid black; text-align:right;'  rowspan='" + groupCount + "'>" + row["TDS Rate"].ToString() + "</td>");
                    sb.Append("        <td style='border:1px solid black;' colspan='2' rowspan='" + groupCount + "'>");
                    sb.Append("            <div style='text-align:left; float:left'><span><b>Total</b></span></div><div style='text-align:right'><span>" + Convert.ToDecimal(row["TDSSum"]).ToString("N2") + "</span></div>");
                    sb.Append("            <div style='text-align:left; float:left'><span><b>CGST</b></span></div><div style='text-align:right'><span>" + Convert.ToDecimal(row["TotalCGSTAMNT"]).ToString("N2") + "</span></div>");
                    sb.Append("            <div style='text-align:left; float:left'><span><b>SGST</b></span></div><div style='text-align:right'><span>" + Convert.ToDecimal(row["TotalSGSTAMNT"]).ToString("N2") + "</span></div>");
                    sb.Append("        </td>");
                    sb.Append("        <td style='border:1px solid black;' colspan='2' rowspan='" + groupCount + "'>");
                    sb.Append("            <div style='text-align:right; height:12px;'><span>" + Convert.ToDecimal(row["TotalTaxableAMT"]).ToString("N2") + "</span></div>");
                    sb.Append("            <div style='text-align:right; height:12px;'><span></span></div>");
                    sb.Append("            <div style='text-align:right; height:12px;'><span>" + Convert.ToDecimal(row["TotalRoundDif"]).ToString("N2") + "</span></div>");
                    sb.Append("            <div style='text-align:right; height:12px;'><span>" + Convert.ToDecimal(row["TotalTaxableAMT"]).ToString("N2") + "</span></div>");
                    sb.Append("        </td>");
                    sb.Append("    </tr>");
                }
                sb.Append("<tr style=' border:1px solid black; vertical-align:top; font-size:10px;'>");
                sb.Append("<td style='border:1px solid black;text-align:right;'> " + row["ChapterID"].ToString().Replace(".", "") + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + row["SacCode"].ToString() + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'colspan='2'>" + Convert.ToDecimal(row["Taxable Amount"]).ToString("N2") + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + row["Tax Code"].ToString() + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + Convert.ToDecimal(row["CGSTAMNT"]).ToString("N2") + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + row["Tax Code"].ToString() + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + Convert.ToDecimal(row["SGSTAMNT"]).ToString("N2") + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + row["Tax Code"].ToString() + "</td>");
                sb.Append("<td style='border:1px solid black;text-align:right;'>" + Convert.ToDecimal(row["IGSTAMNT"]).ToString("N2") + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("        </td>");
            sb.Append("    </tr>");
            sb.Append("</table>");
            return sb.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // TDSRegisterreportHtml End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // ExportSalesBuyerWisereport Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ExportSalesBuyerWisereport(string Companyname, string Fromdate, string Todate)
        {

            float INSubTotalAmt = 0;
            float ValueinfobSubTotalAmt = 0;
            float ValueinrsTotalAmt = 0;

            DataTable dt = _rptData.ExportSalesBuyerWisereportData(Companyname, Fromdate, Todate);
            string gstin = dt.Rows.Count > 0 ? dt.Rows[0]["U_GSTIN"]?.ToString() : "";
            StringBuilder sb = new StringBuilder();
            sb.Append("<table style='width:1035px;' id='tbl_ExportSalesBuyerWisereport'>");
            sb.Append("<tr style='text-align:center; font-size:22px;'><td><b>RICHACO EXPORTS PRIVATE LIMITED (FORMERLY KNOWN AS RICHA & CO)</b></td></tr>");
            sb.Append("<tr style='text-align:center; font-size:22px;'><td><b>239 UDYOG VIHAR, PHASE-I</b></td></tr>");
            sb.Append($"<tr style='text-align:center; font-size:22px;'><td><b>GSTIN : <span id='spnGtinno' >{gstin}</span></b></td></tr>");
            sb.Append("<tr style='text-align:center; font-size:22px;'><td><b>Export Sales Buyer Wise</b></td></tr>");
            sb.Append($"<tr style='text-align:center;'><td><h4><span id='spnfromdate'>{Fromdate}</span> TO <span id='spntodate'>{Todate}</span></h4></td></tr>");
            sb.Append("<tr><td><table style='width:100%; min-height:10%; border:1px solid black; border-collapse:collapse; font-size:13px;'><thead><tr>");
            sb.Append("<th style='border:1px solid black; width:300px;  padding-left:5px;'>BUYER</th>");
            sb.Append("<th style='border:1px solid black; width:300px;  padding-left:5px;'>IN %</th>");
            sb.Append("<th style='border:1px solid black; width:300px;  padding-left:5px;'>VALUE IN FOB.</th>");
            sb.Append("<th style='border:1px solid black; width:300px;  padding-left:5px;'>VALUE IN RS.</th>");
            sb.Append("</tr></thead><tbody id='tbody_tbl_ExportSalesBuyerWisereport'>");

            foreach (DataRow row in dt.Rows)
            {
                INSubTotalAmt += CommonConversions.ConvertStringToFloat(row["In %"].ToString());
                ValueinfobSubTotalAmt += CommonConversions.ConvertStringToFloat(row["Value in FOB."].ToString());
                ValueinrsTotalAmt += CommonConversions.ConvertStringToFloat(row["Value in RS."].ToString());
                sb.Append("<tr style='height: 40px;' >");
                sb.Append($"<td style='border:1px solid black; font-size:12px; padding-left:5px;'><div style='float:left' >{row["CardName"]}</div></td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["In %"].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["In %"].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["Value in FOB."].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["Value in FOB."].ToString(), 2))}</td>");
                sb.Append($"<td style='border:1px solid black; font-size:12px; text-align:right; padding-right:5px;'>{(CommonConversions.ConvertStringToFixedFloat(row["Value in RS."].ToString(), 2) == ".00" ? "" : CommonConversions.ConvertStringToFixedFloat(row["Value in RS."].ToString(), 2))}</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("<tfoot><tr style='height: 40px;'>");
            sb.Append("<td style='border:1px solid black;   padding-left:1%;'><b>Total :-</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(INSubTotalAmt == 0 ? "" : INSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='text-align:center; border:1px solid black;   text-align:right; padding-right:5px;'><b>{(ValueinfobSubTotalAmt == 0 ? "" : ValueinfobSubTotalAmt.ToString("N2"))}</b></td>");
            sb.Append($"<td style='border:1px solid black; font-size:13px; text-align:right; padding-right:5px;'><b>{(ValueinrsTotalAmt == 0 ? "" : ValueinrsTotalAmt.ToString("N2"))}</b></td></tr></tfoot>");
            sb.Append("</table></td></tr></table>");
            return sb.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // ExportSalesBuyerWisereport End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // SupplierDayBookRCMreportHtml Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string SupplierDayBookRCMreportHtml(string Companyname, string Fromdate, string Todate)
        {
            DataTable dt = _rptData.SupplierDayBookRCMreportData(Companyname, Fromdate, Todate);
            StringBuilder sb = new StringBuilder();
            return sb.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // SupplierDayBookRCMreportHtml End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // GRN_InvoiceDate_Mismatch Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string GRN_InvoiceDate_Mismatch()
        {
            DataTable grnDt = _rptData.GRN_InvoiceDate_Mismatch();
            StringBuilder str = new StringBuilder();

            str.Append("<table class='table table-hover table-bordered' id='dataTable' style='border-collapse:collapse;'>");
            str.Append("<thead>");
            str.Append("<tr>");
            str.Append("<tr style='border: 1px solid black;'>");
            str.Append("<th style='width: 70px;  border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>GRPO No</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Posting Date</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>GRN No</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>GRN Date</th>");
            str.Append("<th style='width: 200px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Party Name</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Invoice No</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Invoice Date</th>");
            str.Append("<th style='width: 70px;  border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Total Amount</th>");
            str.Append("<th style='width: 50px;  border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>A/P DocEntry</th>");
            str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>A/P DocDate</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in grnDt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["GRPO No."]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0:dd-MM-yyyy}</td>", row["Posting Date"] is DateTime pd ? pd : (object)"");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["GRN No."]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0:dd-MM-yyyy}</td>", row["GRN Date"] is DateTime gd ? gd : (object)"");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["Party Name"]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["Invoice No."]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0:dd-MM-yyyy}</td>", row["Invoice Date"] is DateTime id ? id : (object)"");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0:N2}</td>", row["Total Amount"] is decimal amt ? amt : 0);
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["A/P DocEntry"]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0:dd-MM-yyyy}</td>", row["A/P DocDate"] is DateTime apd ? apd : (object)"");
                str.Append("</tr>");
            }

            str.Append("</tbody>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // GRN_InvoiceDate_Mismatch End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //34. ADVANCE ADJUSTED CHECK LIST (TDS) Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string AdvanceAdjusted_CheckList_TDS(string Fromdate, string Todate, string Companyname)
        {
            DataTable tdsDt = _rptData.AdvanceAdjusted_CheckList_TDS(Fromdate, Todate, Companyname);
            StringBuilder str = new StringBuilder();

            string formattedFromDate = "";
            string formattedToDate = "";
            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }
            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>Advance Adjusted Check List (TDS)</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table class='table table-hover table-bordered' id='dataTable' style='border-collapse:collapse;'>");
            str.Append("<thead>");
            str.Append("<tr>");
            str.Append("<tr style='border: 1px solid black;'>");
            str.Append("<th style='width: 70px;  border: 1px solid black;'>CardCode</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>CardName </th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>AP Invoice No</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>AP Invoice Date</th>");
            str.Append("<th style='width: 200px; border: 1px solid black;'>Advance Amount</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>TDS Deducted</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'> WCT Deducted</th>");
            str.Append("<th style='width: 70px;  border: 1px solid black;'>Adjusted Amount</th>");
            str.Append("<th style='width: 50px;  border: 1px solid black;'>TDS Deducted1</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>TDS %</th>");
            str.Append("<th style='width: 100px; border: 1px solid black;'>Balance Amount</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in tdsDt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; color:black;'>{0}</td>", row["CardCode"]?.ToString() ?? "");
                str.AppendFormat("<td style='border: 1px solid black; color:black;'>{0:dd-MM-yyyy}</td>", row["CardName"]);
                str.AppendFormat("<td style='border: 1px solid black; color:black;'>{0}</td>", row["AP Invoice No"] is DateTime pd ? pd : (object)"");
                str.AppendFormat("<td style='border: 1px solid black; color:black;'>{0:dd-MM-yyyy}</td>", row["AP Invoice Date"]);
                str.AppendFormat("<td style='border: 1px solid black; color:black;text-align:right'>{0}</td>", RefineDecimal_Points(row["Advance Amount"]?.ToString() ?? ""));
                str.AppendFormat("<td style='border: 1px solid black; color:black;text-align:right'>{0}</td>", RefineDecimal_Points(row["TDS Deducted"]?.ToString() ?? ""));
                str.AppendFormat("<td style='border: 1px solid black; color:black;'>{0:dd-MM-yyyy}</td>", RefineDecimal_Points(row["WCT Deducted"].ToString()));
                str.AppendFormat("<td style='border: 1px solid black; color:black;text-align:right'>{0:N2}</td>", RefineDecimal_Points(row["Adjusted Amount"] is decimal abt ? abt : 0));
                str.AppendFormat("<td style='border: 1px solid black; color:black;text-align:right'>{0}</td>", RefineDecimal_Points(row["TDS Deducted1"]?.ToString() ?? ""));
                str.AppendFormat("<td style='border: 1px solid black; color:black;text-align:right'>{0:dd-MM-yyyy}</td>", RefineDecimal_Points(row["TDS %"].ToString()));
                str.AppendFormat("<td style='border: 1px solid black; color:black;'text-align:right>{0:dd-MM-yyyy}</td>", RefineDecimal_Points(row["Balance Amount"].ToString()));
                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //34. ADVANCE ADJUSTED CHECK LIST (TDS)End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- 
        // Bank Book Register Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string BankBook_Register(string Fromdate, string Todate, string Companyname)
        {
            try
            {
                DataTable BankDt = _rptData.BankBook_Register(Fromdate, Todate, Companyname);
                StringBuilder str = new StringBuilder();

                string formattedFromDate = "";
                string formattedToDate = "";

                if (DateTime.TryParse(Fromdate, out DateTime fromDt))
                {
                    formattedFromDate = fromDt.ToString("dd/MM/yyyy");
                }

                if (DateTime.TryParse(Todate, out DateTime toDt))
                {
                    formattedToDate = toDt.ToString("dd/MM/yyyy");
                }

                str.Append("<div style='text-align: center; line-height: 1.5;'>");
                str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
                str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
                str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>Bank Book Register</div>");
                str.Append($"<div style='font-size: 14px;'>From {formattedFromDate}  To  {formattedToDate}</div>");
                str.Append("</div><br/>");
                str.Append("<table class='table table-hover table-bordered' id='dataTable' style='border-collapse:collapse;'>");
                str.Append("<thead>");
                str.Append("<tr>");
                str.Append("<tr style='border: 1px solid black;'>");
                str.Append("<th style='width: 70px;  border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Voucher No</th>");
                str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>TC</th>");
                str.Append("<th style='width: 250px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Description</th>");
                str.Append("<th style='width: 150px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Particulars</th>");
                str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Cheque No</th>");
                str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Cheque Date</th>");
                str.Append("<th style='width: 100px; border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Debit</th>");
                str.Append("<th style='width: 70px;  border: 1px solid black; font-family: Arial, Helvetica, sans-serif; font-weight: bold; padding:8px 5px;'>Credit</th>");
                str.Append("</tr>");
                str.Append("</thead>");
                str.Append("<tbody>");

                foreach (DataRow row in BankDt.Rows)
                {
                    str.Append("<tr>");
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:right'>{0}</td>", row["Voucher No."]?.ToString() ?? "");
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:right'>{0:dd-MM-yyyy}</td>", row["TC"]);
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:left;'>{0}</td>", row["Description"].ToString());
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:left;'>{0:dd-MM-yyyy}</td>", row["Particulars"].ToString());
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["Cheque No"].ToString());
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;'>{0}</td>", row["Cheque Date"] is DateTime id ? id : (object)"");
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:right'>{0:dd-MM-yyyy}</td>", RefineDecimal_Points(row["Debit"].ToString()));
                    str.AppendFormat("<td style='border: 1px solid black; color:black; font-family: Arial, Helvetica, sans-serif;padding: 2px 3px 5px;text-align:right'>{0:N2}</td>", RefineDecimal_Points(row["Credit"].ToString()));
                    str.Append("</tr>");
                }

                str.Append("</tbody>");
                str.Append("</table>");
                return str.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Bank Book Register End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Bank Reconciliation Detail Report Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string Bank_ReconciliationDetail(string Fromdate, string Todate, string CompneyName, string AccountName)
        {
            DataTable Bank_DetailDt = _rptData.Bank_ReconciliationDetail(Fromdate, Todate, CompneyName, AccountName);
            StringBuilder strBank_Detail = new StringBuilder();
            string formattedFromDate = "";
            string formattedToDate = "";
            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }
            string GetHeaderHTML()
            {
                StringBuilder header = new StringBuilder();
                header.Append("<div style='text-align: left; line-height: 1.5;'>");
                header.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                header.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
                header.Append("<div style='font-size: 16px;'>GURGAON</div>");
                header.Append("<div style='font-size: 16px;'>122016</div>");
                header.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
                header.Append($"<div style='font-size: 18px; font-weight: bold;'>{AccountName}</div>");
                header.Append("</div>");
                return header.ToString();
            }
            strBank_Detail.Append(GetHeaderHTML());
            strBank_Detail.Append("<div style='display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; margin-top: 10px;'>");
            strBank_Detail.Append("<div style='font-weight: bold; text-decoration: underline;'>");
            strBank_Detail.Append($"Cheques Issued but not Presented As On ({formattedToDate})");
            strBank_Detail.Append("</div>");
            strBank_Detail.Append("<div style='font-weight: bold;'>Annexure A</div>");
            strBank_Detail.Append("</div>");
            strBank_Detail.Append("<table style='border-collapse:collapse; width:100%; font-size: 12px;'>");
            strBank_Detail.Append("<thead>");
            strBank_Detail.Append("<tr style='border: 1px solid black;'>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 5%;'>S.No.</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Cheque Date</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Cheque No</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Voucher Date</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Voucher No</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 30%;'>Narration</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Amount</th>");
            strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 5%;'>Clearing Date</th>");
            strBank_Detail.Append("</tr>");
            strBank_Detail.Append("</thead>");
            strBank_Detail.Append("<tbody>");
            int serialNo = 1;
            decimal pageTotal = 0;
            int rowCount = 0;
            const int rowsPerPage = 20;
            int currentPage = 1;
            int totalPages = (int)Math.Ceiling((double)Bank_DetailDt.Rows.Count / rowsPerPage);

            foreach (DataRow row in Bank_DetailDt.Rows)
            {
                if (rowCount > 0 && rowCount % rowsPerPage == 0)
                {
                    strBank_Detail.Append("<tr style='font-weight: bold; background-color: #f0f0f0;'>");
                    strBank_Detail.Append($"<td colspan='6' style='border: 1px solid black; padding: 4px; text-align: center;'>Page Total :</td>");
                    strBank_Detail.Append($"<td style='border: 1px solid black; padding: 4px; text-align: right;'>{pageTotal:N2}</td>");
                    strBank_Detail.Append("<td style='border: 1px solid black;'></td>");
                    strBank_Detail.Append("</tr>");
                    strBank_Detail.Append("</tbody></table>");
                    strBank_Detail.Append("</div>");
                    strBank_Detail.Append("<div style='page-break-before: always;'></div>");
                    strBank_Detail.Append(GetHeaderHTML());
                    currentPage++;
                    pageTotal = 0;
                    strBank_Detail.Append("<div style='display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px;'>");
                    strBank_Detail.Append("<div style='font-weight: bold; text-decoration: underline;'>");
                    strBank_Detail.Append($"Cheques Issued but not Presented As On {formattedToDate}");
                    strBank_Detail.Append("</div>");
                    strBank_Detail.Append("<div style='font-weight: bold;'>Annexure A</div>");
                    strBank_Detail.Append("</div>");
                    strBank_Detail.Append("<table style='border-collapse:collapse; width:100%; font-size: 12px;'>");
                    strBank_Detail.Append("<thead>");
                    strBank_Detail.Append("<tr style='border: 1px solid black;'>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 5%;'>S.No.</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Cheque Date</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Cheque No</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Voucher Date</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Voucher No</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 30%;'>Narration</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 12%;'>Amount</th>");
                    strBank_Detail.Append("<th style='border: 1px solid black; padding: 5px; text-align: center; width: 5%;'>Clearing Date</th>");
                    strBank_Detail.Append("</tr>");
                    strBank_Detail.Append("</thead>");
                    strBank_Detail.Append("<tbody>");
                }
                strBank_Detail.Append("<tr>");
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{serialNo}</td>");
                string chequeDate = "";
                if (row["Check Date"] != DBNull.Value && row["Check Date"] is DateTime cd)
                {
                    chequeDate = cd.ToString("dd/MM/yyyy");
                }
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{chequeDate}</td>");
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{row["Check No"]?.ToString() ?? ""}</td>");
                string voucherDate = "";
                if (row["Voucher Date"] != DBNull.Value && row["Voucher Date"] is DateTime vd)
                {
                    voucherDate = vd.ToString("dd/MM/yyyy");
                }
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{voucherDate}</td>");
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{row["Voucher No"]?.ToString() ?? ""}</td>");
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: left;'>{row["Narration"]?.ToString() ?? ""}</td>");
                decimal amount = 0;
                if (decimal.TryParse(row["DocTotal"]?.ToString(), out amount))
                {
                    pageTotal += amount;
                }
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: right;'>{amount:N2}</td>");
                string clearingDate = "";
                if (row["Clearing Date"] != DBNull.Value && row["Clearing Date"] is DateTime cld)
                {
                    clearingDate = cld.ToString("dd/MM/yyyy");
                }
                strBank_Detail.Append($"<td style='border: 1px solid black; padding: 3px; text-align: center;'>{clearingDate}</td>");
                strBank_Detail.Append("</tr>");
                serialNo++;
                rowCount++;
            }

            strBank_Detail.Append("<tr style='font-weight: bold; background-color: #f0f0f0;'>");
            strBank_Detail.Append($"<td colspan='6' style='border: 1px solid black; padding: 4px; text-align: center;'>Page Total :</td>");
            strBank_Detail.Append($"<td style='border: 1px solid black; padding: 4px; text-align: right;'>{pageTotal:N2}</td>");
            strBank_Detail.Append("<td style='border: 1px solid black;'></td>");
            strBank_Detail.Append("</tr>");
            strBank_Detail.Append("</tbody>");
            strBank_Detail.Append("</table>");
            strBank_Detail.Append("</div>");
            return strBank_Detail.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Bank Reconciliation Detail Report End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Bank Reconciliation Summary Report Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string BankReconciliation_Summary(string Fromdate, string Todate, string AccountName, string CompneyName)
        {
            try
            {
                DataTable BnkSummaryDt = _rptData.BankReconciliation_Summary(Fromdate, Todate, AccountName, CompneyName);
                StringBuilder html = new StringBuilder();
                string formattedToDate = "";
                if (DateTime.TryParse(Todate, out DateTime toDt))
                {
                    formattedToDate = toDt.ToString("dd MMMM, yyyy");
                }
                html.Append("<div>");
                html.Append("<div style='text-align: left; line-height: 1.5;'>");
                html.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                html.Append("<div style='font-size: 16px;font-weight: 500'>239, UDYOG VIHAR, PHASE - I</div>");
                html.Append("<div style='font-size: 16px;font-weight: 500'>GURGAON</div>");
                html.Append("<span style='font-size: 16px;font-weight: 500'>122016</span>");
                html.Append("<div style='font-size: 16px;font-weight: 500'>GSTIN : 06AALCR4331D1ZM</div>");
                html.Append($"<div style='font-size: 16px; font-weight: bold;margin-top: 70px;'>{AccountName}</div>");
                html.Append($"<p style='font-size: 16px; margin-top: 15px;'>BANK RECONCILIATION STATEMENT AS ON :- {formattedToDate}</p>");
                html.Append("<div style='border-top: 1px solid black; margin-top: 10px;'> </div>");
                html.Append("</div>");

                foreach (DataRow row in BnkSummaryDt.Rows)
                {
                    decimal openingBalance = GetDecimal(row["Opening Balance"]);
                    decimal outgoingPayments = GetDecimal(row["Outgoing Payments"]);
                    decimal incomingPayments = GetDecimal(row["Incoming Payments"]);
                    decimal balanceAsPerBank = openingBalance + outgoingPayments - incomingPayments;
                    html.Append("<table style='width: 100%; font-size: 16px; margin-top: 70px'>");
                    html.Append("<tr>");
                    html.Append("<td style='padding: 8px 8px 8px 80px;'>BALANCE AS PER OUR BANK BOOK</td>");
                    html.AppendFormat("<td style='text-align: right; padding: 8px;'>{0}</td>", openingBalance.ToString("0.00"));
                    html.Append("</tr>");
                    html.Append("<tr>");
                    html.Append("<td style='padding: 40px 8px 8px;'>ADD:- <span style='margin-left: 23px'>CHEQUE ISSUED BUT NOT YET PRESENTED</span></td>");
                    html.AppendFormat("<td style='text-align: right; padding: 8px;'>{0}</td>", outgoingPayments.ToString("0.00"));
                    html.Append("</tr>");
                    html.Append("<tr>");
                    html.Append("<td style='padding: 40px 8px 8px;'>LESS:- <span style='margin-left: 23px'>CHEQUE DEPOSITED BUT NOT CREDITED BY BANK</span></td>");
                    html.AppendFormat("<td style='text-align: right; padding: 8px;'>{0}</td>", incomingPayments.ToString("0.00"));
                    html.Append("</tr>");
                    html.Append("</table>");
                    html.Append("<div style='padding-top: 20px; margin-top: 70px; padding-bottom: 20px; border-top: 1px solid black;border-bottom: 1px solid black; font-weight: bold; font-size: 16px;'>");
                    html.Append("<table style='width: 100%;'>");
                    html.Append("<tr>");
                    html.Append("<td style='padding: 8px 8px 8px 80px;'>BALANCE AS PER BANK STATEMENT</td>");
                    html.AppendFormat("<td style='text-align: right; padding: 8px;'>{0}</td>", balanceAsPerBank.ToString("0.00"));
                    html.Append("</tr>");
                    html.Append("</table>");
                    html.Append("</div>");
                }
                html.Append("</div>");
                return html.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in BankReconciliation_Summary BLL: {ex.Message}");
                return $"<div style='color: red; text-align: center; padding: 20px;'>Error generating report: {ex.Message}</div>";
            }
        }

        private decimal GetDecimal(object value)
        {
            if (value == DBNull.Value || value == null) return 0.00m;
            decimal.TryParse(value.ToString(), out decimal result);
            return result;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Bank Reconciliation Summary Report End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // DBK Receivable Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string DBK_Receivable(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--")
            {
                Port = "";
            }
            DataTable dt = _rptData.DBK_Receivable(Fromdate, Todate, Companyname, Satatus, Segments, Port);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalDBKAmount = 0;
            decimal totalDBKAmountReceived = 0;
            decimal FoBasperBookSales = 0;

            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }

            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>DBK Receivable</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table style='width:100%; border-collapse: collapse; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='text-align: center; font-weight: bold;border-bottom:2px solid black'>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Conv. Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Woven/Knitted</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB Dt</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");
            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["DBK Receive Date"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", formattedFoB);

                totalFoBAmount += fobAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", RefineDecimal_Points(row["Conv. Rate"].ToString()));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Woven/Knitted"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["DBK Amount"]?.ToString(), out decimal dbkAmount);
                totalDBKAmount += dbkAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", dbkAmount != 0 ? dbkAmount.ToString("N2") : "");

                decimal.TryParse(row["DBK Amount Received"]?.ToString(), out decimal dbkReceived);
                totalDBKAmountReceived += dbkReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", dbkReceived != 0 ? dbkReceived.ToString("N2") : "");

                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='3'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalDBKAmount != 0 ? totalDBKAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", totalDBKAmountReceived != 0 ? totalDBKAmountReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // DBK Receivable End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //31. DBK - CLEAR & PENDING  Start     
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ClearPending(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--")
            {
                Port = "";
            }
            DataTable dt = _rptData.DBKClear_Pending(Fromdate, Todate, Segments);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalDBKAmount = 0;
            decimal totalDBKAmountReceived = 0;
            decimal FoBasperBookSales = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>DBK - Clear & Pending</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table style='width:100%; border-collapse: collapse; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='text-align: center; font-weight: bold;border-bottom:2px solid black'>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Conv. Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Woven/Knitted</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB Dt</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>DBK Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");
            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["DBK Receive Date"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", formattedFoB);

                totalFoBAmount += fobAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", RefineDecimal_Points(row["Conv. Rate"].ToString()));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Woven/Knitted"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["DBK Amount"]?.ToString(), out decimal dbkAmount);
                totalDBKAmount += dbkAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", dbkAmount != 0 ? dbkAmount.ToString("N2") : "");

                decimal.TryParse(row["DBK Amount Received"]?.ToString(), out decimal dbkReceived);
                totalDBKAmountReceived += dbkReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", dbkReceived != 0 ? dbkReceived.ToString("N2") : "");

                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='3'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalDBKAmount != 0 ? totalDBKAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", totalDBKAmountReceived != 0 ? totalDBKAmountReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // DBK - CLEAR & PENDING End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // ROSCTL Receivable Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ROSCTL_Receivable(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--")
            {
                Port = "";
            }
            DataTable dt = _rptData.ROSCTL_Receivable(Fromdate, Todate, Companyname, Satatus, Segments, Port);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalROSCTLAmount = 0;
            decimal totalROSCTLReceived = 0;
            decimal FoBasperBookSales = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }

            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>ROSCTL Receivable</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table style='width: 100%; border-collapse: collapse; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='text-align: center; font-weight: bold; background-color: white;'>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Conv. Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Woven/Knitted</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");

            str.Append("<tbody>");
            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["ROSCTL Receive Date"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                totalFoBAmount += fobAmount;

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", formattedFoB);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", RefineDecimal_Points(row["Conv. Rate"].ToString()));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Woven/Knitted"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["ROSCTL Amount"]?.ToString(), out decimal rosctlAmt);
                totalROSCTLAmount += rosctlAmt;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", rosctlAmt != 0 ? rosctlAmt.ToString("N2") : "");

                decimal.TryParse(row["ROSCTL Amount Received"]?.ToString(), out decimal rosctlReceived);
                totalROSCTLReceived += rosctlReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", rosctlReceived != 0 ? rosctlReceived.ToString("N2") : "");

                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; background-color: white; border-top: 2px solid black;'>");
            str.Append("<td colspan='3' style='border: 1px solid black; padding: 4px; text-align: right;'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalROSCTLAmount != 0 ? totalROSCTLAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", totalROSCTLReceived != 0 ? totalROSCTLReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");

            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // ROSCTL Receivable End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 32. ROCTL - CLEAR & PENDING  Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ROSCTL_ClearPending(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--")
            {
                Port = "";
            }
            DataTable dt = _rptData.ROSCTLClear_Pending(Fromdate, Todate, Segments);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalROSCTLAmount = 0;
            decimal totalROSCTLReceived = 0;
            decimal FoBasperBookSales = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }

            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>ROSCTL - Clear & Pending</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table style='width: 100%; border-collapse: collapse; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='text-align: center; font-weight: bold; background-color: white;'>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Conv. Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Woven/Knitted</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>SB Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 4px;'>ROSCTL Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");

            str.Append("<tbody>");
            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["ROSCTL Receive Date"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                totalFoBAmount += fobAmount;

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", formattedFoB);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", RefineDecimal_Points(row["Conv. Rate"].ToString()));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Woven/Knitted"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["ROSCTL Amount"]?.ToString(), out decimal rosctlAmt);
                totalROSCTLAmount += rosctlAmt;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", rosctlAmt != 0 ? rosctlAmt.ToString("N2") : "");

                decimal.TryParse(row["ROSCTL Amount Received"]?.ToString(), out decimal rosctlReceived);
                totalROSCTLReceived += rosctlReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", rosctlReceived != 0 ? rosctlReceived.ToString("N2") : "");

                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; background-color: white; border-top: 2px solid black;'>");
            str.Append("<td colspan='3' style='border: 1px solid black; padding: 4px; text-align: right;'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 4px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;' colspan='2'>{0:N2}</td>", totalROSCTLAmount != 0 ? totalROSCTLAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", totalROSCTLReceived != 0 ? totalROSCTLReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");

            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 32. ROCTL - CLEAR & PENDING  Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // IGST Receivable Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string IGST_Receivable(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--") { Port = ""; }

            DataTable dt = _rptData.IGST_Receivable(Fromdate, Todate, Companyname, Satatus, Segments, Port);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalIGSTAmount = 0;
            decimal totalIGSTReceived = 0;
            decimal FoBasperBookSales = 0;
            decimal TaxableValue = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }

            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>IGST Receivable</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 13px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black;border-bottom:2px solid black;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Conv Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Taxable Value</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>SB Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);

                string ReceiveDate = "";
                if (row["IGST Receive Date"] != null && row["IGST Receive Date"] != DBNull.Value && DateTime.TryParse(row["IGST Receive Date"].ToString(), out DateTime date))
                {
                    ReceiveDate = date.ToString("dd-MM-yyyy");
                }
                else
                {
                    ReceiveDate = row["IGST Receive Date"]?.ToString();
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", ReceiveDate);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                totalFoBAmount += fobAmount;

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", formattedFoB);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", RefineDecimal_Points(row["Conv. Rate"]));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Date"]);

                decimal.TryParse(row["Taxable Value"]?.ToString(), out decimal taxValue);
                TaxableValue += taxValue;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", taxValue != 0 ? taxValue.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["IGST Amount"]?.ToString(), out decimal igstAmt);
                totalIGSTAmount += igstAmt;
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", igstAmt != 0 ? igstAmt.ToString("N2") : "");

                decimal.TryParse(row["IGST Amount Received"]?.ToString(), out decimal igstReceived);
                totalIGSTReceived += igstReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", igstReceived != 0 ? igstReceived.ToString("N2") : "");
                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='3'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", TaxableValue != 0 ? TaxableValue.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", totalIGSTAmount != 0 ? totalIGSTAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", totalIGSTReceived != 0 ? totalIGSTReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // IGST Receivable End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // IGST Payable (Import) Tagging & Ledger
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string IGST_PayableImport(string Fromdate, string Todate, string Companyname, string Satatus, string Segments, string Port)
        {
            if (Port == "--Select Port--") { Port = ""; }

            DataTable dt = _rptData.IGSTPayableImport_Tagging(Fromdate, Todate, Segments);
            StringBuilder str = new StringBuilder();
            decimal totalFoBAmount = 0;
            decimal totalIGSTAmount = 0;
            decimal totalIGSTReceived = 0;
            decimal FoBasperBookSales = 0;
            decimal TaxableValue = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }

            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>IGST Payable (Import) Tagging & Ledger</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 13px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black;border-bottom:2px solid black;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Voucher No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Receive Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Buyer</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>FoB Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Conv Rate</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>FoB as per Book Sales</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GST Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Taxable Value</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Port</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>SB No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>SB Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>IGST Amount Received</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", row["Voucher No"]);
                str.AppendFormat("<td style='border: 1px solid black;color:black; white-space:nowrap;'>{0}</td>", row["Invoice No"]);

                string ReceiveDate = "";
                if (row["IGST Receive Date"] != null && row["IGST Receive Date"] != DBNull.Value && DateTime.TryParse(row["IGST Receive Date"].ToString(), out DateTime date))
                    ReceiveDate = date.ToString("dd-MM-yyyy");
                else
                    ReceiveDate = row["IGST Receive Date"]?.ToString();

                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", ReceiveDate);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Buyer"]);

                string rawFoB = row["FoB Amount"]?.ToString() ?? "";
                string cleanedFoB = Regex.Match(rawFoB, @"[\d,.]+").Value;
                string currency = Regex.Match(rawFoB, @"[A-Z]{3}").Value;

                decimal fobAmount = 0;
                if (cleanedFoB.Contains(',') && !cleanedFoB.Contains('.'))
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("fr-FR"), out fobAmount);
                }
                else
                {
                    decimal.TryParse(cleanedFoB, NumberStyles.Any, new CultureInfo("en-US"), out fobAmount);
                }

                totalFoBAmount += fobAmount;

                string formattedFoB = "";
                if (fobAmount != 0)
                {
                    formattedFoB = $"{fobAmount:N2}<br/>&nbsp;&nbsp;&nbsp;&nbsp;{currency}";
                }

                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", formattedFoB);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", RefineDecimal_Points(row["Conv. Rate"]));

                decimal.TryParse(row["FoB as per Book Sales"]?.ToString(), out decimal saleAmount);
                FoBasperBookSales += saleAmount;

                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", saleAmount != 0 ? saleAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["GST Invoice No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Date"]);

                decimal.TryParse(row["Taxable Value"]?.ToString(), out decimal taxValue);
                TaxableValue += taxValue;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0:N2}</td>", taxValue != 0 ? taxValue.ToString("N2") : "");

                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Port"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["SB No"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["SB Date"]);

                decimal.TryParse(row["IGST Amount"]?.ToString(), out decimal igstAmt);
                totalIGSTAmount += igstAmt;
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", igstAmt != 0 ? igstAmt.ToString("N2") : "");

                decimal.TryParse(row["IGST Amount Received"]?.ToString(), out decimal igstReceived);
                totalIGSTReceived += igstReceived;
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", igstReceived != 0 ? igstReceived.ToString("N2") : "");

                str.Append("</tr>");
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='3'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", totalFoBAmount != 0 ? totalFoBAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", FoBasperBookSales != 0 ? FoBasperBookSales.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", TaxableValue != 0 ? TaxableValue.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;' colspan='2'>{0:N2}</td>", totalIGSTAmount != 0 ? totalIGSTAmount.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", totalIGSTReceived != 0 ? totalIGSTReceived.ToString("N2") : "");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // IGST Payable (Import) Tagging & Ledger
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // GRPO & AP Invoice Month Variation Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string GRPOAPInvoice_Variation(string Fromdate, string Todate, string Companyname)
        {
            DataTable dt = _rptData.GRPOAPInvoice_Variation(Fromdate, Todate, Companyname);
            StringBuilder str = new StringBuilder();
            decimal TotalAmount = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>GRN & Voucher Month Mismatch</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 13px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black;border-bottom:2px solid black;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRPO No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Posting Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRN No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRN Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Party Name</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Total Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>A/P DocEntry</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>A/P DocDate</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", row["GRPO No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["Posting Date"]?.ToString(), out DateTime postingDate) ? postingDate.ToString("dd-MM-yyyy") : row["Posting Date"]?.ToString());
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", row["GRN No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["GRN Date"]?.ToString(), out DateTime grnDate) ? grnDate.ToString("dd-MM-yyyy") : row["GRN Date"]?.ToString());
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Party Name"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", row["Invoice No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["Invoice Date"]?.ToString(), out DateTime invoiceDate) ? invoiceDate.ToString("dd-MM-yyyy") : row["Invoice Date"]?.ToString());

                decimal.TryParse(row["Total Amount"]?.ToString(), out decimal totalValue);
                TotalAmount += totalValue;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", totalValue != 0 ? totalValue.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;text-align: right;'>{0}</td>", row["A/P DocEntry"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["A/P DocDate"]?.ToString(), out DateTime apDate) ? apDate.ToString("dd-MM-yyyy") : row["A/P DocDate"]?.ToString());
                str.Append("</tr>");
            }

            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: right;'>Total(s)</td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td colspan='2' style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", TotalAmount != 0 ? TotalAmount.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("</tr>");
            str.Append("</table>");

            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // GRPO & AP Invoice Month Variation End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- 
        // GRPO & UDF Month Variation Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string GRPoUDF_Variation(string Fromdate, string Todate, string Companyname)
        {
            DataTable dt = _rptData.GRPoUDF_Variation(Fromdate, Todate, Companyname);
            StringBuilder str = new StringBuilder();
            decimal TotalAmount = 0;
            string formattedFromDate = "";
            string formattedToDate = "";

            if (DateTime.TryParse(Fromdate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            if (DateTime.TryParse(Todate, out DateTime toDt))
            {
                formattedToDate = toDt.ToString("dd/MM/yyyy");
            }

            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>GRN & Invoice Month Mismatch</div>");
            str.Append($"<div style='font-size: 14px;'>From {formattedFromDate} To {formattedToDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 13px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black;border-bottom:2px solid black;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRPO No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Posting Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRN No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>GRN Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Party Name</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice No</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Invoice Date</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>Total Amount</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>A/P DocEntry</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px;'>A/P DocDate</th>");

            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            foreach (DataRow row in dt.Rows)
            {
                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", row["GRPO No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["Posting Date"]?.ToString(), out DateTime postingDate) ? postingDate.ToString("dd-MM-yyyy") : row["Posting Date"]?.ToString());
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", row["GRN No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["GRN Date"]?.ToString(), out DateTime grnDate) ? grnDate.ToString("dd-MM-yyyy") : row["GRN Date"]?.ToString());
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["Party Name"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", row["Invoice No."]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["Invoice Date"]?.ToString(), out DateTime invoiceDate) ? invoiceDate.ToString("dd-MM-yyyy") : row["Invoice Date"]?.ToString());

                decimal.TryParse(row["Total Amount"]?.ToString(), out decimal totalValue);
                TotalAmount += totalValue;
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right;'>{0}</td>", totalValue != 0 ? totalValue.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;'>{0}</td>", row["A/P DocEntry"]);
                str.AppendFormat("<td style='border: 1px solid black; padding: 6px;white-space:nowrap;'>{0}</td>", DateTime.TryParse(row["A/P DocDate"]?.ToString(), out DateTime apDate) ? apDate.ToString("dd-MM-yyyy") : row["A/P DocDate"]?.ToString());
                str.Append("</tr>");
            }

            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: right;'>Total(s)</td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td colspan='2' style='border: 1px solid black; padding: 6px; text-align: right;'>{0:N2}</td>", TotalAmount != 0 ? TotalAmount.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("</tr>");
            str.Append("</table>");

            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // GRPO & UDF Month Variation End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //    3. TRIAL BALANCE REPORT   Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable TrailBalance_Report(string FromDate, string Todate)
        {
            return null;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 33. TRIAL BALANCE REPORT   End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 33. PAYMENT LIST Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string PayMentList(string FromDate, string GroupName, string CompneyName, string Action)
        {
            if (GroupName == "--Select Company--")
            {
                GroupName = "";
            }
            DataTable dt = _rptData.Payment_List(FromDate, GroupName, CompneyName, Action);
            if (Action == "Detail")
            {
                return GenerateDetailReport(dt, FromDate, GroupName, CompneyName);
            }
            else
            {
                return GenerateSummaryReport(dt, FromDate, GroupName, CompneyName);
            }
        }

        // Summary Report Generation
        private string GenerateSummaryReport(DataTable dt, string FromDate, string GroupName, string CompneyName)
        {
            StringBuilder str = new StringBuilder();
            decimal TotalDebit = 0;
            decimal TotalCredit = 0;
            decimal TotalPaymentDue = 0;
            string formattedFromDate = "";
            if (DateTime.TryParse(FromDate, out DateTime fromDt))
            {
                formattedFromDate = fromDt.ToString("dd/MM/yyyy");
            }
            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>ACCESSORY SUPPLIER</div>");
            str.Append("<div style='font-size: 16px; font-weight: bold;'>Payment List</div>");
            str.Append($"<div style='font-size: 14px;'>Balance as on {FromDate}</div>");
            str.Append("</div><br/>");
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black; border-bottom: 2px solid black; background-color: #f0f0f0;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 50px;' rowspan='2'>S.No.</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 300px;' rowspan='2'>Description / P&L A/c No.</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;' colspan='2'>Balance</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 80px;' rowspan='2'>Credit Days</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;' rowspan='2'>Payment Due</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 150px;' rowspan='2'>Remark</th>");
            str.Append("</tr>");
            str.Append("<tr style='border: 1px solid black; background-color: #f0f0f0;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;'>Debit</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;'>Credit</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");

            int serialNumber = 1;
            foreach (DataRow row in dt.Rows)
            {
                decimal debitAmount = 0;
                decimal creditAmount = 0;
                decimal paymentDue = 0;
                int creditDays = 0;
                decimal.TryParse(row["Debit"]?.ToString(), out debitAmount);
                decimal.TryParse(row["Credit"]?.ToString(), out creditAmount);
                decimal.TryParse(row["Payment Due"]?.ToString(), out paymentDue);
                int.TryParse(row["Credit Days"]?.ToString(), out creditDays);
                TotalDebit += debitAmount;
                TotalCredit += creditAmount;
                TotalPaymentDue += paymentDue;

                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: center; width: 50px;'>{0}</td>", serialNumber++);
                string description = $"{row["Description"]?.ToString()}\n<span style='font-size: 10px;'>GSTN : {row["BpGSTN"]?.ToString()}</span>";
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: left; white-space: pre-line; width: 300px;'>{0}</td>", description);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", debitAmount != 0 ? debitAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", creditAmount != 0 ? creditAmount.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: center; width: 80px;'>{0}</td>", creditDays > 0 ? creditDays.ToString() : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", paymentDue != 0 ? paymentDue.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: left; width: 150px;'>{0}</td>", row["Payment Blok Reason"]?.ToString());
                str.Append("</tr>");
            }

            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black; background-color: #f0f0f0;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: center;' colspan='2'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalDebit != 0 ? TotalDebit.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalCredit != 0 ? TotalCredit.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalPaymentDue != 0 ? TotalPaymentDue.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        // Detail Report Generation with Grouped Records
        private string GenerateDetailReport(DataTable dt, string FromDate, string GroupName, string CompneyName)
        {
            StringBuilder str = new StringBuilder();
            decimal TotalDebit = 0;
            decimal TotalCredit = 0;
            decimal TotalPaymentDue = 0;
            str.Append("<div style='text-align: center; line-height: 1.5;'>");
            str.Append("<div style='font-size: 20px; font-weight: bold;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
            str.Append("<div style='font-size: 16px;'>239, UDYOG VIHAR, PHASE - I</div>");
            str.Append("<div style='font-size: 16px;'>GSTIN : 06AALCR4331D1ZM</div>");
            str.Append("<div style='font-size: 18px; font-weight: bold; margin-top: 5px;'>ACCESSORY SUPPLIER</div>");
            str.Append("<div style='font-size: 16px; font-weight: bold;'>Payment List (With Bill Detail)</div>");
            str.Append($"<div style='font-size: 14px;'>Balance as on {FromDate}</div>");
            str.Append("</div><br/>");
            var groupedData = dt.AsEnumerable().GroupBy(row => row["CardCode"]?.ToString()).ToList();
            str.Append("<table id='dataTable' style='border-collapse: collapse; width: 100%; font-family: Arial, sans-serif; font-size: 12px;'>");
            str.Append("<thead>");
            str.Append("<tr style='border: 1px solid black; border-bottom: 2px solid black; background-color: #f0f0f0;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 50px;' rowspan='2'>S.No.</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 300px;' rowspan='2'>Description / P&L A/c No.</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;' colspan='2'>Balance</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 80px;' rowspan='2'>Credit Days</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;' rowspan='2'>Total Payment Due</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 150px;' rowspan='2'>Remark</th>");
            str.Append("</tr>");
            str.Append("<tr style='border: 1px solid black; background-color: #f0f0f0;'>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;'>Debit</th>");
            str.Append("<th style='border: 1px solid black; padding: 6px; text-align: center; width: 100px;'>Credit</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");
            int serialNumber = 1;
            foreach (var group in groupedData)
            {
                var firstRow = group.First();
                decimal vendorDebit = group.Sum(row =>
                {
                    decimal.TryParse(row["Debit"]?.ToString(), out decimal d);
                    return d;
                });
                decimal vendorCredit = group.Sum(row =>
                {
                    decimal.TryParse(row["Credit"]?.ToString(), out decimal c);
                    return c;
                });
                decimal vendorTotalPaymentDue = group.Sum(row =>
                {
                    decimal.TryParse(row["Payment Due"]?.ToString(), out decimal p);
                    return p;
                });
                int creditDays = 0;
                int.TryParse(firstRow["Credit Days"]?.ToString(), out creditDays);
                TotalDebit += vendorDebit;
                TotalCredit += vendorCredit;
                TotalPaymentDue += vendorTotalPaymentDue;

                str.Append("<tr>");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: center; width: 50px;'>{0}</td>", serialNumber++);
                string description = $"{firstRow["Description"]?.ToString()}\n<span style='font-size: 10px;'>GSTN : {firstRow["BpGSTN"]?.ToString()}</span>";
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: left; white-space: pre-line; width: 300px;'>{0}</td>", description);
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", vendorDebit != 0 ? vendorDebit.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", vendorCredit != 0 ? vendorCredit.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: center; width: 80px;'>{0}</td>", creditDays > 0 ? creditDays.ToString() : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: right; width: 100px;'>{0}</td>", vendorTotalPaymentDue != 0 ? vendorTotalPaymentDue.ToString("N2") : "");
                str.AppendFormat("<td style='border: 1px solid black; padding: 4px; text-align: left; width: 150px;'>{0}</td>", firstRow["Payment Blok Reason"]?.ToString());
                str.Append("</tr>");
                if (group.Count() >= 1)
                {
                    str.Append("<tr>");
                    str.Append("<td style='border: 1px solid black;'></td>");
                    str.Append("<td colspan='5' style='border: 1px solid black; padding: 0;'>");
                    str.Append("<table style='width: 100%; border-collapse: collapse; margin: 0; background-color: #f9f9f9;'>");
                    str.Append("<thead>");
                    str.Append("<tr style='background-color: #e0e0e0;'>");
                    str.Append("<th style='border: 1px solid #ccc; padding: 3px; text-align: center; width: 25%; font-size: 11px;'>Doc No.</th>");
                    str.Append("<th style='border: 1px solid #ccc; padding: 3px; text-align: center; width: 25%; font-size: 11px;'>Ref No.</th>");
                    str.Append("<th style='border: 1px solid #ccc; padding: 3px; text-align: center; width: 25%; font-size: 11px;'>Ref Date</th>");
                    str.Append("<th style='border: 1px solid #ccc; padding: 3px; text-align: center; width: 25%; font-size: 11px;'>Payment Due</th>");
                    str.Append("</tr>");
                    str.Append("</thead>");
                    str.Append("<tbody>");

                    foreach (var docRow in group)
                    {
                        decimal docPaymentDue = 0;
                        decimal.TryParse(docRow["Payment Due"]?.ToString(), out docPaymentDue);
                        string refDate = "";
                        if (docRow["U_UNE_REF_DATE"] != null && !string.IsNullOrEmpty(docRow["U_UNE_REF_DATE"].ToString()))
                        {
                            if (DateTime.TryParse(docRow["U_UNE_REF_DATE"].ToString(), out DateTime refDt))
                            {
                                refDate = refDt.ToString("dd/MM/yyyy");
                            }
                        }
                        str.Append("<tr>");
                        str.AppendFormat("<td style='border: 1px solid #ccc; padding: 3px; text-align: center; font-size: 11px;'>{0}</td>", docRow["DocNum"]?.ToString());
                        str.AppendFormat("<td style='border: 1px solid #ccc; padding: 3px; text-align: center; font-size: 11px;'>{0}</td>", docRow["U_UNE_REF_NO"]?.ToString());
                        str.AppendFormat("<td style='border: 1px solid #ccc; padding: 3px; text-align: center; font-size: 11px;'>{0}</td>", refDate);
                        str.AppendFormat("<td style='border: 1px solid #ccc; padding: 3px; text-align: right; font-size: 11px;'>{0}</td>", docPaymentDue != 0 ? docPaymentDue.ToString("N2") : "");
                        str.Append("</tr>");
                    }
                    str.Append("</tbody>");
                    str.Append("</table>");
                    str.Append("</td>");
                    str.Append("<td style='border: 1px solid black;'></td>");
                    str.Append("</tr>");
                }
            }
            str.Append("</tbody>");
            str.Append("<tr style='font-weight: bold; border-top: 2px solid black; background-color: #f0f0f0;'>");
            str.Append("<td style='border: 1px solid black; padding: 6px; text-align: center;' colspan='2'>Total(s)</td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalDebit != 0 ? TotalDebit.ToString("N2") : "");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalCredit != 0 ? TotalCredit.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.AppendFormat("<td style='border: 1px solid black; padding: 6px; text-align: right;'>{0}</td>", TotalPaymentDue != 0 ? TotalPaymentDue.ToString("N2") : "");
            str.Append("<td style='border: 1px solid black; padding: 6px;'></td>");
            str.Append("</tr>");
            str.Append("</table>");
            return str.ToString();
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //   33. PAYMENT LIST End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 41. balance confirmation letter Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ConfirmationLetter(string FromDate, string CardName, string CompneyName)
        {
            try
            {
                DataTable dt = _rptData.ConfirmationLetter(FromDate, CardName, CompneyName);
                if (dt.Rows.Count > 0)
                {
                    string balance = Convert.ToDecimal(dt.Rows[0]["Balance"]).ToString("N2");
                    string formattedFromDate = "";

                    if (DateTime.TryParse(FromDate, out DateTime fromDt))
                    {
                        formattedFromDate = fromDt.ToString("dd/MM/yyyy");
                    }
                    StringBuilder str = new StringBuilder();

                    var Html = @$"
                        <div style='font-family: Arial, sans-serif; margin: 0; padding: 20px; background: white;'>
                            <div style='max-width: 800px; margin: 0 auto; padding: 20px; line-height:1.6;'>

                                <!-- Date Top Right -->
                                <div style='text-align: right; margin-bottom: 30px;'>
                                    {formattedFromDate}
                                </div>

                                <!-- Recipient Info -->
                                <div style='margin-bottom: 10px;'>
                                    <div style='margin-bottom: 3px;'>To,</div>
                                    <div>{CardName}</div>
                                    <div>{dt.Rows[0]["Address"]}</div>
                                    <div style='margin-top: 10px;'>
                                       GSTN : {dt.Rows[0]["U_GSTIN"]}
                                    </div>
                                </div>

                                <!-- Reference -->
                                <div style='margin-bottom: 13px; text-align:center'>
                                    <strong>Ref: Balance Confirmation as on {formattedFromDate}</strong>
                                </div>

                                <!-- Body -->
                                <div style='margin-bottom: 30px;'>
                                    <p>Dear Sir,</p>
                                    <p style='margin-top:20px'>
                                        We would like to inform you that our books of accounts show a balance of 
                                        Rs. <strong>{balance} Cr</strong> from/to you as on <strong>{formattedFromDate}</strong>.
                                    </p>
                                </div>

                                <!-- Terms -->
                                <div style='margin-bottom:30px;'>
                                    <p>
                                        You are requested to confirm the above account and return the copy of this 
                                        letter duly signed and stamped and mentioning your PAN and Jurisdiction therein.
                                    </p>
                                </div>

                                <div style='margin-bottom:30px;'>
                                    <p>
                                        If no confirmation is received within fifteen days from the date of this letter, 
                                        we shall presume that the balance shown by us is correct and confirmed.
                                    </p>
                                </div>

                                <!-- Authorization -->
                                <div style='margin-bottom:20px'>
                                    <p>Yours faithfully,</p>
                                    <p> For <strong> {dt.Rows[0]["BPLName"]}</strong></p>
                                    <div style='margin-top:50px;'>(Authorized Signatory)</div>
                                </div>

                                <!-- Confirmation Statement -->
                                <div style='margin-top:35px;'>
                                    <p>
                                        We hereby confirm the above balance of Rs. 
                                        <strong>{balance} Cr</strong> due from/to 
                                        <strong>{dt.Rows[0]["BPLName"]}</strong>, GSTIN: {dt.Rows[0]["U_GSTIN"]} 
                                        as on <strong>{formattedFromDate}</strong>, as per our records.
                                    </p>
                                </div>

                                <!-- Footer -->
                               <div style='margin-top:40px; '>
                                <p> Signature with stamp </p>
                                <div style='display:flex; justify-content:space-between;'>

                                    <div><strong>PAN:</strong> {dt.Rows[0]["PAN No"]}</div>
                                    <div><strong>JURISTDICTION:</strong></div>
                                </div>
                               </div>

                            </div>
                        </div>"
                    ;
                    //var Html = @" 
                    //        <style>
                    //            * {
                    //                margin: 0;
                    //                padding: 0;
                    //                box-sizing: border-box;
                    //            }

                    //            body {
                    //                font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    //                line-height: 1.6;
                    //                color: #333;
                    //                background-color: #f5f5f5;
                    //                padding: 20px;
                    //            }

                    //            .resume-container {
                    //                max-width: 800px;
                    //                margin: 0 auto;
                    //                background-color: white;
                    //                box-shadow: 0 0 20px rgba(0,0,0,0.1);
                    //                padding: 40px;
                    //                padding-top:20px;
                    //            }

                    //            .header {
                    //                text-align: center;
                    //                border-bottom: 3px solid #2c3e50;
                    //                padding-bottom: 20px;
                    //                margin-bottom: 30px;
                    //            }

                    //            .name {
                    //                font-size: 2.5em;
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //                margin-bottom: 10px;
                    //            }

                    //            .contact-info {
                    //                font-size: 0.95em;
                    //                color: #555;
                    //                line-height: 1.8;
                    //            }

                    //            .contact-info a {
                    //                color: #3498db;
                    //                text-decoration: none;
                    //            }

                    //            .contact-info a:hover {
                    //                text-decoration: underline;
                    //            }

                    //            .section {
                    //                margin-bottom: 25px;
                    //            }

                    //            .section-title {
                    //                font-size: 1.4em;
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //                border-bottom: 2px solid #3498db;
                    //                padding-bottom: 5px;
                    //                margin-bottom: 15px;
                    //            }

                    //            .job-title {
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //                font-size: 1.1em;
                    //                margin-bottom: 5px;
                    //            }

                    //            .company-date {
                    //                color: #666;
                    //                font-style: italic;
                    //                margin-bottom: 10px;
                    //            }

                    //            .job-description {
                    //                margin-bottom: 15px;
                    //            }

                    //            .job-description ul {
                    //                padding-left: 20px;
                    //                margin-top: 5px;
                    //            }

                    //            .job-description li {
                    //                margin-bottom: 5px;
                    //            }

                    //            .education-item {
                    //                margin-bottom: 10px;
                    //            }

                    //            .degree {
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //            }

                    //            .institution {
                    //                color: #666;
                    //                font-style: italic;
                    //            }

                    //            .skills-grid {
                    //                display: grid;
                    //                grid-template-columns: 1fr;
                    //                gap: 10px;
                    //            }

                    //            .skill-category {
                    //                margin-bottom: 10px;
                    //            }

                    //            .skill-category strong {
                    //                color: #2c3e50;
                    //            }

                    //            .project-item {
                    //                margin-bottom: 15px;
                    //            }

                    //            .project-title {
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //                font-style: italic;
                    //            }

                    //            .project-company {
                    //                color: #666;
                    //                font-size: 0.9em;
                    //            }

                    //            .certification-item {
                    //                margin-bottom: 8px;
                    //            }

                    //            .cert-name {
                    //                font-weight: bold;
                    //                color: #2c3e50;
                    //            }

                    //            .cert-provider {
                    //                color: #666;
                    //                font-style: italic;
                    //            }

                    //            @media print {
                    //                body {
                    //                    background-color: white;
                    //                    padding: 0;
                    //                }

                    //                .resume-container {
                    //                    box-shadow: none;
                    //                    padding: 20px;
                    //                }
                    //            }
                    //        </style>
                    //        <div class=""resume-container"">
                    //             <!-- Header Section -->
                    //            <div class=""header"">
                    //                <div class=""name"">Akash Mishra</div>
                    //                <div class=""contact-info"">
                    //                    📍 Basti, Uttar Pradesh | 📞 9984787872 | ✉️ <a href=""mailto:akashmishra31869@gmail.com"">akashmishra31869@gmail.com</a><br>
                    //                    🔗 <a href=""https://www.linkedin.com/feed/"" target=""_blank"">LinkedIn</a> | 🔗 <a href=""https://github.com/akashmishra998427"" target=""_blank"">GitHub</a>
                    //                </div>
                    //            </div>

                    //            <!-- Career Objective -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Career Objective</div>
                    //                <p>Aspiring and detail-oriented .NET Developer with hands-on experience in developing scalable web applications, database-driven solutions, and enterprise systems. Skilled in C#, .NET Core, SQL Server, and modern web technologies. Seeking opportunities to leverage technical expertise and problem-solving skills in building impactful software solutions.</p>
                    //            </div>

                    //            <!-- Skills -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Skills</div>
                    //                <div class=""skills-grid"">
                    //                    <div class=""skill-category"">
                    //                        <strong>Programming & Frameworks:</strong> C#, C++, JavaScript, .NET Core, ASP.NET MVC, Web Forms, ADO.NET, Entity Framework
                    //                    </div>
                    //                    <div class=""skill-category"">
                    //                        <strong>Databases:</strong> SQL Server, PostgreSQL, SAP HANA (basic)
                    //                    </div>
                    //                    <div class=""skill-category"">
                    //                        <strong>Web Technologies:</strong> HTML, CSS, JavaScript, jQuery, Bootstrap, Tailwind CSS, React (basic)
                    //                    </div>
                    //                    <div class=""skill-category"">
                    //                        <strong>Version Control:</strong> Git, GitHub
                    //                    </div>
                    //                    <div class=""skill-category"">
                    //                        <strong>Other:</strong> REST APIs, Role-Based Authentication, Reporting Systems
                    //                    </div>
                    //                </div>
                    //            </div>
                    //            <!-- Experience -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Experience</div>

                    //                <div class=""job-title"">Assistant Software Engineer</div>
                    //                <div class=""company-date"">Richaco Exports Pvt. Ltd. | Jan 2025 - Present</div>
                    //                <div class=""job-description"">
                    //                    <ul>
                    //                        <li>Developing and maintaining enterprise-grade applications using .NET Core MVC and SQL Server</li>
                    //                        <li>Designed and implemented Asset Management System with asset registration, transfers, QR generation, reporting, and ticket-raising features</li>
                    //                        <li>Built Finance Management System integrating SAP HANA & SQL Server, generating finance reports with multi-role login</li>
                    //                    </ul>
                    //                </div>

                    //                <div class=""job-title"">.NET Developer (Internship)</div>
                    //                <div class=""company-date"">VCQRU Pvt. Ltd. | Jun 2024 - Jan 2025</div>
                    //                <div class=""job-description"">
                    //                    <ul>
                    //                        <li>Contributed to the development of a loyalty dynamic app for VCQRU</li>
                    //                        <li>Developed Content Management System for Beniton Bathware client</li>
                    //                        <li>Worked on front-end (HTML, CSS, JS, jQuery) and back-end (ADO.NET, MVC, SQL Server) modules</li>
                    //                    </ul>
                    //                </div>
                    //            </div>

                    //            <!-- Education -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Education</div>

                    //                <div class=""education-item"">
                    //                    <div class=""degree"">Bachelor of Computer Applications (BCA)</div>
                    //                    <div class=""institution"">KS Saket PG College, Ayodhya | 2021 - 2024</div>
                    //                </div>

                    //                <div class=""education-item"">
                    //                    <div class=""degree"">Intermediate</div>
                    //                    <div class=""institution"">S T D Inter College | 2019 - 2021</div>
                    //                </div>

                    //                <div class=""education-item"">
                    //                    <div class=""degree"">High School</div>
                    //                    <div class=""institution"">S T D Inter College | 2017 - 2019</div>
                    //                </div>
                    //            </div>

                    //            <!-- Projects -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Projects</div>

                    //                <div class=""project-item"">
                    //                    <div class=""project-title"">Asset Management System</div>
                    //                    <div class=""project-company"">(Richaco Exports Pvt. Ltd.)</div>
                    //                    <p>Developed complete system for asset registration, transfers, QR generation, reports, and ticket raising. Implemented role-based login and database-driven workflows.</p>
                    //                </div>

                    //                <div class=""project-item"">
                    //                    <div class=""project-title"">Finance Management System</div>
                    //                    <p>Built system using .NET Core MVC with SAP HANA + SQL Server for financial reports and business logic.</p>
                    //                </div>

                    //                <div class=""project-item"">
                    //                    <div class=""project-title"">Loyalty Dynamic App</div>
                    //                    <div class=""project-company"">(VCQRU)</div>
                    //                    <p>Worked on a customer loyalty management application.</p>
                    //                </div>

                    //                <div class=""project-item"">
                    //                    <div class=""project-title"">Beniton CMS</div>
                    //                    <p>Content Management System for client Beniton Bathware.</p>
                    //                </div>
                    //            </div>

                    //            <!-- Certifications -->
                    //            <div class=""section"">
                    //                <div class=""section-title"">Certifications</div>

                    //                <div class=""certification-item"">
                    //                    <span class=""cert-name"">Responsive Web Designing</span> - <span class=""cert-provider"">FreeCodeCamp</span>
                    //                </div>

                    //                <div class=""certification-item"">
                    //                    <span class=""cert-name"">Advanced SQL</span> - <span class=""cert-provider"">Great Learning</span>
                    //                </div>

                    //                <div class=""certification-item"">
                    //                    <span class=""cert-name"">Using AI Tools</span> - <span class=""cert-provider"">Great Learning</span>
                    //                </div>

                    //                <div class=""certification-item"">
                    //                    <span class=""cert-name"">DOTNET Full Stack Development</span> - <span class=""cert-provider"">Ducat Institute of Technology, Gurugram</span>
                    //                </div>
                    //            </div>
                    //        </div>"
                    //;
                    str.Append(Html);
                    return str.ToString();
                }
                else
                {
                    return "no data found";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 41. balance confirmation letter End       
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //  Debit Note Book Report start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string DebitNoteBookReport(string FromDate, string ToDate, string CompanyName, string UserSign, string CardName)
        {
            try
            {
                DataTable dt = _rptData.DebitNote(FromDate, ToDate, CompanyName, UserSign, CardName);
                StringBuilder str = new StringBuilder();
                if (dt.Rows.Count > 0)
                {
                    str.Append(@"<style>
                             .thead{
                                    border: 1px solid #000;
                                    padding: 4px;
                                    text-align: center;
                                    vertical-align: top;
                                    background-color: #f0f0f0;
                                    font-weight: bold;
                                }
                              .tbody{
                                    border: 1px solid #000;
                                    padding: 4px;
                                    text-align: center; 
                                    vertical-align: top;
                                }
                              .tbodytd{
                                    border: 1px solid #000; 
                                    padding: 4px;
                                    text-align: left;
                                    vertical-align: top;
                                }
                              .footer{
                                    border: 1px solid #000; 
                                    padding: 4px;
                                    text-align: center;
                                    vertical-align: top;
                                    font-weight: bold;
                                    background-color: #f9f9f9;
                                }
                        </style>");

                    str.AppendLine("<div style='background-color: white;'>");
                    str.AppendLine("<div style='text-align: center; margin-bottom: 20px;'>");
                    str.AppendLine("<div style='font-size: 18px; font-weight: bold; margin-bottom: 5px;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                    str.AppendLine("<div style='font-size: 12px; margin-bottom: 3px;'>239, UDYOG VIHAR, PHASE -I GURGAON</div>");
                    str.AppendLine("<div style='font-size: 12px; margin-bottom: 10px;'>GSTIN : 06AALCR4331D1ZM</div>");
                    str.AppendLine("<div style='font-size: 16px; font-weight: bold; text-decoration: underline; margin-bottom: 5px;'>DEBIT NOTE BOOK</div>");
                    str.AppendLine($"<div style='font-size: 12px; margin-bottom: 20px;'>FROM {FromDate} TO {ToDate}</div>");
                    str.AppendLine("</div>");

                    str.AppendLine("<table style='width: 100%; border-collapse: collapse; font-size: 11px;'>");
                    str.AppendLine("<thead>");
                    str.AppendLine("<tr>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 3%;'>S. No.</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 8%;'>DEBIT NOTE NO.</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 8%;'>CHALLAN NO</th>");
                    str.AppendLine("<th colspan='2' class='thead'>VOUCHER</th>");   // ✅ FIXED
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 3%;'>TC</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 25%;'>DESCRIPTION</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 25%;'>PARTICULARS</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 7%;'>DEBIT AMOUNT RS.P.</th>");
                    str.AppendLine("<th rowspan='2' class='thead' style='width: 7%;'>CREDIT AMOUNT RS.P.</th>");
                    str.AppendLine("</tr>");
                    str.AppendLine("<tr>");
                    str.AppendLine("<th class='thead' style='width: 8%;'>DATE</th>");
                    str.AppendLine("<th class='thead' style='width: 6%;'>NO.</th>");
                    str.AppendLine("</tr>");
                    str.AppendLine("</thead>");
                    str.AppendLine("<tbody>");

                    decimal totalDebit = 0;
                    decimal totalCredit = 0;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        decimal debitAmt = 0, creditAmt = 0;

                        if (row["Debit Amt."] != DBNull.Value)
                            decimal.TryParse(row["Debit Amt."].ToString(), out debitAmt);

                        if (row["Credit Amt."] != DBNull.Value)
                            decimal.TryParse(row["Credit Amt."].ToString(), out creditAmt);

                        totalDebit += debitAmt;
                        totalCredit += creditAmt;

                        string voucherDate = row["Voucher Date"] != DBNull.Value
                                            ? Convert.ToDateTime(row["Voucher Date"]).ToString("dd/MM/yyyy")
                                            : "";

                        str.AppendLine("<tr>");
                        str.AppendLine($"<td class='tbody'>{i + 1}</td>");
                        str.AppendLine($"<td class='tbody'>DN {row["Debit Note No"]}</td>");
                        str.AppendLine($"<td class='tbody'>{row["Challan No"]}</td>");
                        str.AppendLine($"<td class='tbody'>{voucherDate}</td>");
                        str.AppendLine($"<td class='tbody'>{row["Voucher No"]}</td>");
                        str.AppendLine($"<td class='tbody'>{row["TC"]}</td>");
                        str.AppendLine($"<td class='tbodytd'>{row["Description"]}</td>");
                        str.AppendLine($"<td class='tbodytd'>{row["Particulars"]}</td>");
                        str.AppendLine($"<td class='tbody'>{(debitAmt > 0 ? debitAmt.ToString("N2") : "")}</td>");
                        str.AppendLine($"<td class='tbody'>{(creditAmt > 0 ? creditAmt.ToString("N2") : "")}</td>");
                        str.AppendLine("</tr>");
                    }

                    // Footer row
                    str.AppendLine("<tr>");
                    str.AppendLine("<td colspan='8' class='footer'><strong>TOTAL(s)</strong></td>");
                    str.AppendLine($"<td class='footer'><strong>{totalDebit:N2}</strong></td>");
                    str.AppendLine($"<td class='footer'><strong>{totalCredit:N2}</strong></td>");
                    str.AppendLine("</tr>");

                    str.AppendLine("</tbody>");
                    str.AppendLine("</table>");
                    str.AppendLine("</div>");

                    return str.ToString();
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating Debit Note Book report: {ex.Message}", ex);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Debit Note Book Report End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //  Credit Note Book Report start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string CreditNoteBookReport(string FromDate, string ToDate, string CompanyName, string UserSign, string CardName)
        {
            try
            {
                DataTable dt = _rptData.CreditNote(FromDate, ToDate, CompanyName, UserSign, CardName);
                StringBuilder str = new StringBuilder();

                if (dt.Rows.Count > 0)
                {
                    // Add CSS once
                    str.Append(@"<style>
                            .thead{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: center;
                                vertical-align: top;
                                background-color: #f0f0f0;
                                font-weight: bold;
                            }
                            .tbody{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: center;
                                vertical-align: top;
                            }
                            .tbodytd{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: left;
                                vertical-align: top;
                            }
                            .tbodynum{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: right;
                                vertical-align: top;
                            }
                            .footer{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: center;
                                vertical-align: top;
                                font-weight: bold;
                                background-color: #f9f9f9;
                            }
                            .footernum{
                                border: 1px solid #000;
                                padding: 4px;
                                text-align: right;
                                vertical-align: top;
                                font-weight: bold;
                                background-color: #f9f9f9;
                            }
                        </style>");

                    str.AppendLine("<div style='text-align: center; margin-bottom: 20px; font-family: Arial, sans-serif;'>");
                    str.AppendLine("    <div style='font-size: 18px; font-weight: bold; margin-bottom: 5px;'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                    str.AppendLine("    <div style='font-size: 12px; margin-bottom: 3px;'>239, UDYOG VIHAR, PHASE -I GURGAON</div>");
                    str.AppendLine("    <div style='font-size: 12px; margin-bottom: 10px;'>GSTIN : 06AALCR4331D1ZM</div>");
                    str.AppendLine("    <div style='font-size: 16px; font-weight: bold; text-decoration: underline; margin-bottom: 5px;'>CREDIT NOTE BOOK</div>");
                    str.AppendLine($"    <div style='font-size: 12px; margin-bottom: 20px;'>FROM {FromDate} TO {ToDate}</div>");
                    str.AppendLine("</div>");

                    str.AppendLine("<table style='width: 100%; border-collapse: collapse; font-size: 11px; font-family: Arial, sans-serif;'>");
                    str.AppendLine("    <thead>");
                    str.AppendLine("        <tr>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 3%;'>S. No.</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 8%;'>CREDIT NOTE NO.</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 8%;'>CHALLAN NO</th>");
                    str.AppendLine("            <th colspan='2' class='thead'>VOUCHER</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 3%;'>TC</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 25%;'>DESCRIPTION</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 25%;'>PARTICULARS</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 7%;'>DEBIT AMOUNT RS.P.</th>");
                    str.AppendLine("            <th rowspan='2' class='thead' style='width: 7%;'>CREDIT AMOUNT RS.P.</th>");
                    str.AppendLine("        </tr>");
                    str.AppendLine("        <tr>");
                    str.AppendLine("            <th class='thead' style='width: 8%;'>DATE</th>");
                    str.AppendLine("            <th class='thead' style='width: 6%;'>NO.</th>");
                    str.AppendLine("        </tr>");
                    str.AppendLine("    </thead>");
                    str.AppendLine("    <tbody>");

                    decimal totalDebit = 0;
                    decimal totalCredit = 0;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        decimal debitAmt = 0;
                        decimal creditAmt = 0;

                        if (row["Debit Amt."] != DBNull.Value)
                            decimal.TryParse(row["Debit Amt."].ToString(), out debitAmt);

                        if (row["Credit Amt"] != DBNull.Value)
                            decimal.TryParse(row["Credit Amt"].ToString(), out creditAmt);

                        totalDebit += debitAmt;
                        totalCredit += creditAmt;

                        string voucherDate = row["Voucher Date"] != DBNull.Value
                                            ? Convert.ToDateTime(row["Voucher Date"]).ToString("dd/MM/yyyy")
                                            : "";

                        str.AppendLine("        <tr>");
                        str.AppendLine($"            <td class='tbody'>{i + 1}</td>");
                        str.AppendLine($"            <td class='tbody'>CN {row["Credit Note No"]}</td>");
                        str.AppendLine($"            <td class='tbody'>{row["Challan Number"]}</td>");
                        str.AppendLine($"            <td class='tbody'>{voucherDate}</td>");
                        str.AppendLine($"            <td class='tbody'>{row["Voucher No"]}</td>");
                        str.AppendLine($"            <td class='tbody'>{row["TC"]}</td>");
                        str.AppendLine($"            <td class='tbodytd'>{row["Description"]}</td>");
                        str.AppendLine($"            <td class='tbodytd'>{row["Particulars"]}</td>");
                        str.AppendLine($"            <td class='tbodynum'>{(debitAmt > 0 ? debitAmt.ToString("N2") : "")}</td>");
                        str.AppendLine($"            <td class='tbodynum'>{(creditAmt > 0 ? creditAmt.ToString("N2") : "")}</td>");
                        str.AppendLine("        </tr>");
                    }

                    // Footer row
                    str.AppendLine("        <tr>");
                    str.AppendLine("            <td colspan='8' class='footer'><strong>TOTAL(s)</strong></td>");
                    str.AppendLine($"            <td class='footernum'><strong>{totalDebit:N2}</strong></td>");
                    str.AppendLine($"            <td class='footernum'><strong>{totalCredit:N2}</strong></td>");
                    str.AppendLine("        </tr>");

                    str.AppendLine("    </tbody>");
                    str.AppendLine("</table>");
                    return str.ToString();
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating Credit Note Book report: {ex.Message}", ex);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Debit Note Book Report End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // Export Sale - (Clear & Pending Dobtors) start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public string ExportSale(string FromDate, string ToDate, string CompanyName, string status, string segments, string Port)
        {
            try
            {
                DataTable dt = _rptData.ExportSale(FromDate, ToDate, CompanyName, status, segments, Port);
                StringBuilder str = new StringBuilder();

                if (dt.Rows.Count > 0)
                {
                    str.Append(@"<style>
                            body { font-family: Arial, sans-serif; }
                            .report-header { text-align: center; margin-bottom: 20px; }
                            .report-title { font-size: 18px; font-weight: bold; margin-bottom: 5px; }
                            .report-subtitle { font-size: 12px; margin-bottom: 3px; }
                            .report-gstin { font-size: 12px; margin-bottom: 10px; }
                            .report-section { font-size: 16px; font-weight: bold; text-decoration: underline; margin-bottom: 5px; }
                            .report-period { font-size: 12px; margin-bottom: 20px; }

                            table { width: 100%; border-collapse: collapse; font-size: 11px; table-layout: fixed; }
                            thead tr { background-color: #f5f5f5; }
                            th, td { border: 1px solid black; padding: 4px; }
                            th { font-weight: bold; text-align: center; }
                            td { text-align: center; vertical-align: middle; }

                            .text-left { text-align: left; }
                            .text-right { text-align: right; }
                            .nowrap { white-space: nowrap; }
                            .wrap { white-space: normal; word-wrap: break-word; overflow: hidden; }
                            .ellipsis { overflow: hidden; text-overflow: ellipsis; }
                            .highlight { font-weight: bold; background-color: #f5f5f5; }
                        </style>"
                    );

                    str.AppendLine("<div class='report-header'>");
                    str.AppendLine("    <div class='report-title'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                    str.AppendLine("    <div class='report-subtitle'>239, UDYOG VIHAR, PHASE -I GURGAON</div>");
                    str.AppendLine($"    <div class='report-gstin'>GSTIN : {dt.Rows[0]["U_GSTIN"]}</div>");
                    str.AppendLine("    <div class='report-section'>EXPORT SALES</div>");
                    str.AppendLine($"    <div class='report-period'>From {FromDate} To {ToDate}</div>");
                    str.AppendLine("</div>");
                    str.Append("<table>");
                    str.Append("<thead><tr>");
                    str.Append("<th width='50px'>Voucher No.</th>");
                    str.Append("<th width='100px'>Invoice No.</th>");
                    str.Append("<th width='100px'>Taxable <br/> Value</th>");
                    str.Append("<th width='100px'>Buyer</th>");
                    str.Append("<th width='100px'>Fob Amount</th>");
                    str.Append("<th width='50px'>Conv.<br/> Rate</th>");
                    str.Append("<th width='100px'>FOB as per Book Sales</th>");
                    str.Append("<th width='90px'>Total Amount</th>");
                    str.Append("<th width='120px'>GST Invoice No.</th>");
                    str.Append("<th width='100px'>Description</th>");
                    str.Append("<th width='50px'>Quantity</th>");
                    str.Append("<th width='70px'>Woven/<br/>Knitted</th>");
                    str.Append("<th width='100px'>ROSCTL</th>");
                    str.Append("<th width='100px'>Payment Date</th>");
                    str.Append("<th width='100px'>IGST <br/> Amount</th>");
                    str.Append("</tr></thead><tbody>");

                    decimal totalFoBAmount = 0, totalFoBBookSales = 0, totalAmount = 0, convRateTotal = 0, totalQuantity = 0, totalROSCTL = 0, totalTaxableValue = 0, totalIGST = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        str.Append("<tr>");
                        str.AppendFormat("<td class='nowrap'>{0}</td>", row["Voucher No"]?.ToString() ?? "");
                        str.AppendFormat("<td class='nowrap'>{0}</td>", row["Invoice No"]?.ToString() ?? "");

                        if (decimal.TryParse(row["Taxable Value"]?.ToString(), out decimal taxableValue))
                        {
                            totalTaxableValue += taxableValue;
                            str.AppendFormat("<td class='text-right'>{0:N2}</td>", taxableValue);
                        }
                        else
                        {
                            str.AppendFormat("<td class='text-right'>{0}</td>", row["Taxable Value"]?.ToString() ?? "");
                        }
                        str.AppendFormat("<td class='text-left ellipsis'>{0}</td>", row["Buyer"]?.ToString() ?? "");

                        string fobAmountValue = row["FoB Amount"]?.ToString() ?? "";
                        string currency = row["Currency"]?.ToString() ?? "";
                        string numericFoB = System.Text.RegularExpressions.Regex.Replace(fobAmountValue, @"[^\d.,]", "");
                        string formattedFoB = fobAmountValue + "<br/>" + currency;

                        if (decimal.TryParse(numericFoB, out decimal fobValue))
                        {
                            totalFoBAmount += fobValue;
                            formattedFoB = fobValue.ToString("N2") + "<br/>" + currency;
                        }
                        str.AppendFormat("<td class='text-right'>{0}</td>", formattedFoB);

                        decimal.TryParse(row["Conv. Rate"]?.ToString(), out decimal convRate);
                        convRateTotal += convRate;
                        str.AppendFormat("<td class='text-right'>{0:N2}</td>", convRate);

                        decimal.TryParse(row["FOB as per Book Sales"]?.ToString(), out decimal fobBookSales);
                        totalFoBBookSales += fobBookSales;
                        str.AppendFormat("<td class='text-right'>{0:N2}</td>", fobBookSales);

                        decimal.TryParse(row["Total Amount"]?.ToString(), out decimal totalAmountValue);
                        totalAmount += totalAmountValue;
                        str.AppendFormat("<td class='text-right'>{0:N2}</td>", totalAmountValue);

                        string gstInvNo = row["GST Invoice No"]?.ToString() ?? "";
                        string gstClass = gstInvNo.Length <= 17 ? "nowrap" : "wrap";
                        str.AppendFormat("<td class='{0}'>{1}</td>", gstClass, gstInvNo);

                        str.AppendFormat("<td class='ellipsis'>{0}</td>", row["Description"]?.ToString() ?? "");

                        if (decimal.TryParse(row["Quantity"]?.ToString(), out decimal qty))
                        {
                            totalQuantity += qty;
                            str.AppendFormat("<td class='text-right'>{0:N0}</td>", qty);
                        }
                        else
                            str.AppendFormat("<td class='text-right'>{0}</td>", row["Quantity"]?.ToString() ?? "");

                        str.AppendFormat("<td>{0}</td>", row["Woven/Knitted"]?.ToString() ?? "");

                        if (decimal.TryParse(row["ROSCTL Amount"]?.ToString(), out decimal rosctl))
                        {
                            totalROSCTL += rosctl;
                            str.AppendFormat("<td class='text-right'>{0:N2}</td>", rosctl);
                        }
                        else
                            str.AppendFormat("<td class='text-right'>{0}</td>", row["ROSCTL Amount"]?.ToString() ?? "");

                        string paymentDate = "";
                        if (DateTime.TryParse(row["Payment Date"]?.ToString(), out DateTime date))
                            paymentDate = date.ToString("dd/MM/yyyy");

                        str.AppendFormat("<td class='nowrap'>{0}</td>", paymentDate);

                        if (decimal.TryParse(row["IGST Amount"]?.ToString(), out decimal igst))
                        {
                            totalIGST += igst;
                            str.AppendFormat("<td class='text-right'>{0:N2}</td>", igst);
                        }
                        else
                            str.AppendFormat("<td class='text-right'>{0}</td>", row["IGST Amount"]?.ToString() ?? "");

                        str.Append("</tr>");
                    }

                    str.Append("</tbody>");
                    str.Append("<tr class='highlight'>");
                    str.Append("<td colspan='2'>Total:</td>");
                    str.AppendFormat("<td class='text-right'>{0:N2}</td>", totalTaxableValue);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N2}</td>", totalFoBAmount);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N2}</td>", totalFoBBookSales);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N2}</td>", totalAmount);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N0}</td>", totalQuantity);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N2}</td>", totalROSCTL);
                    str.AppendFormat("<td class='text-right' colspan='2'>{0:N2}</td>", totalIGST);
                    str.Append("</tr>");
                    str.Append("</table>");

                    return str.ToString();
                }
                else
                {
                    return "<div class='report-header'><h3>No Data Found</h3></div>";
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating Export Sale report: {ex.Message}", ex);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Export Sale - (Clear & Pending Dobtors) End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // JOURNAL ENTRY REGISTER start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public string JournalEntryReport(string FromDate, string ToDate, string CompanyName, int pageNumber, int pageSize, out int totalRecords)
        {
            try
            {
                DataTable fullData = _rptData.JournalEntry(FromDate, ToDate, CompanyName);
                totalRecords = fullData.Rows.Count;

                if (totalRecords == 0)
                    return "<div class='report-header'><strong>No Records Found</strong></div>";

                int skip = (pageNumber - 1) * pageSize;
                var paginatedRows = fullData.AsEnumerable().Skip(skip).Take(pageSize);

                DataTable CDT = fullData.Clone();
                foreach (var row in paginatedRows)
                    CDT.ImportRow(row);

                StringBuilder str = new StringBuilder();

                str.AppendLine("<style>");
                str.AppendLine(".report-header { text-align: center; margin-bottom: 20px; font-family: Arial, sans-serif; }");
                str.AppendLine(".company-name { font-size: 18px; font-weight: bold; margin-bottom: 5px; }");
                str.AppendLine(".company-address, .gst { font-size: 12px; margin-bottom: 3px; }");
                str.AppendLine(".report-title { font-size: 16px; font-weight: bold; text-decoration: underline; margin-bottom: 5px; }");
                str.AppendLine(".report-period { font-size: 12px; margin-bottom: 20px; }");
                str.AppendLine("table.report-table { width: 100%; border-collapse: collapse; font-size: 11px; font-family: Arial, sans-serif; table-layout: fixed; }");
                str.AppendLine("table.report-table th, table.report-table td { border: 1px solid #000; padding: 4px; }");
                str.AppendLine("table.report-table th { text-align: center; background-color: #f0f0f0; }");
                str.AppendLine(".nowrap { white-space: nowrap; }");
                str.AppendLine(".text-center { text-align: center; }");
                str.AppendLine(".text-left { text-align: left; }");
                str.AppendLine(".text-right { text-align: right; }");
                str.AppendLine(".total-row { font-weight: bold; background-color: #f9f9f9; }");
                str.AppendLine("</style>");

                str.AppendLine("<div class='report-header'>");
                str.AppendLine("<div class='company-name'>RICHACO EXPORTS PRIVATE LIMITED</div>");
                str.AppendLine("<div class='company-address'>239, UDYOG VIHAR, PHASE -I GURGAON</div>");
                str.AppendLine("<div class='gst'>GSTIN : 06AALCR4331D1ZM</div>");
                str.AppendLine("<div class='report-title'>Journal Entry</div>");
                str.AppendLine($"<div class='report-period'>FROM {FromDate} TO {ToDate}</div>");
                str.AppendLine("</div>");

                str.AppendLine("<table class='report-table'>");
                str.AppendLine("<thead>");
                str.AppendLine("<tr>");
                str.AppendLine("<th colspan='2'>VOUCHER</th>");
                str.AppendLine("<th rowspan='2'>TC</th>");
                str.AppendLine("<th rowspan='2'>Description</th>");
                str.AppendLine("<th rowspan='2'>Particulars</th>");
                str.AppendLine("<th rowspan='2'>Invoice No</th>");
                str.AppendLine("<th rowspan='2'>Invoice Date</th>");
                str.AppendLine("<th rowspan='2'>Credit</th>");
                str.AppendLine("<th rowspan='2'>Debit</th>");
                str.AppendLine("<th rowspan='2'>Cheque Date</th>");
                str.AppendLine("<th rowspan='2'>Cheque No</th>");
                str.AppendLine("<th rowspan='2'>Running Balance</th>");
                str.AppendLine("</tr>");
                str.AppendLine("<tr>");
                str.AppendLine("<th>DATE</th>");
                str.AppendLine("<th>NO.</th>");
                str.AppendLine("</tr>");
                str.AppendLine("</thead>");
                str.AppendLine("<tbody>");

                decimal totalCredit = 0;
                decimal totalDebit = 0;
                decimal RunningBalance = 0;

                foreach (DataRow row in CDT.Rows)
                {
                    string voucherNo = row["Voucher No."] == DBNull.Value ? "" : row["Voucher No."].ToString();
                    string voucherDate = row["Voucher Date"] == DBNull.Value ? "" : Convert.ToDateTime(row["Voucher Date"]).ToString("dd/MM/yyyy");
                    string tc = row["TC"] == DBNull.Value ? "" : row["TC"].ToString();
                    string description = row["Description"] == DBNull.Value ? "" : row["Description"].ToString();
                    string particulars = row["Particulars"] == DBNull.Value ? "" : row["Particulars"].ToString();
                    string invoiceNo = row["Invoice No"] == DBNull.Value ? "" : row["Invoice No"].ToString();
                    string invoiceDate = row["Invoice Date"] == DBNull.Value ? "" : Convert.ToDateTime(row["Invoice Date"]).ToString("dd/MM/yyyy");
                    decimal credit = row["Credit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Credit"]);
                    decimal debit = row["Debit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Debit"]);
                    string chequeDate = row["Cheque Date"] == DBNull.Value ? "" : Convert.ToDateTime(row["Cheque Date"]).ToString("dd/MM/yyyy");
                    string chequeNo = row["Cheque No"] == DBNull.Value ? "" : row["Cheque No"].ToString();
                    decimal runningBalance = row["Running Balance"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Running Balance"]);

                    totalCredit += credit;
                    totalDebit += debit;
                    RunningBalance = runningBalance;

                    str.AppendLine("<tr>");
                    str.AppendLine($"<td class='text-center nowrap'>{voucherDate}</td>");
                    str.AppendLine($"<td class='text-center'>{voucherNo}</td>");
                    str.AppendLine($"<td class='text-center'>{tc}</td>");
                    str.AppendLine($"<td class='text-left'>{description}</td>");
                    str.AppendLine($"<td class='text-left'>{particulars}</td>");
                    str.AppendLine($"<td class='nowrap'>{invoiceNo}</td>");
                    str.AppendLine($"<td class='text-center nowrap'>{invoiceDate}</td>");
                    str.AppendLine($"<td class='text-right nowrap'>{(credit > 0 ? credit.ToString("N2") : "")}</td>");
                    str.AppendLine($"<td class='text-right'>{(debit > 0 ? debit.ToString("N2") : "")}</td>");
                    str.AppendLine($"<td class='text-center nowrap'>{chequeDate}</td>");
                    str.AppendLine($"<td class='text-left'>{chequeNo}</td>");
                    str.AppendLine($"<td class='text-right'>{runningBalance:N2}</td>");
                    str.AppendLine("</tr>");
                }

                str.AppendLine("<tr class='total-row'>");
                str.AppendLine("<td colspan='7' class='text-right'>TOTAL :</td>");
                str.AppendLine($"<td class='text-right'>{totalCredit:N2}</td>");
                str.AppendLine($"<td class='text-right'>{totalDebit:N2}</td>");
                str.AppendLine("<td colspan='2'></td>");
                str.AppendLine($"<td class='text-right'>{RunningBalance:N2}</td>");
                str.AppendLine("</tr>");

                str.AppendLine("</tbody>");
                str.AppendLine("</table>");

                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                str.AppendLine("<div class='pagination-controls' style='margin:10px;'>");
                str.AppendLine("</div>");

                str.AppendLine($"<input type='hidden' id='totalRecords' value='{totalRecords}' />");
                str.AppendLine($"<input type='hidden' id='pageNumber' value='{pageNumber}' />");
                str.AppendLine($"<input type='hidden' id='pageSize' value='{pageSize}' />");

                return str.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating JOURNAL ENTRY report: {ex.Message}", ex);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //JOURNAL ENTRY REGISTER End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    }
}
