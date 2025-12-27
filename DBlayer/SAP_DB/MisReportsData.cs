using EntityClass;
using System.Data;

namespace DBlayer.SAP_DB
{
    /// <summary>
    /// MIS (Management Information System) Reports Data Access Layer for SAP Business One
    /// Provides comprehensive reporting functionality for various business documents and transactions
    /// Handles document drafts, counts, business partner data, GST reports, payment drafts, stale checks, stock summaries, and tax returns
    /// </summary>

    public class MisReportsData
    {
        private readonly ConnectionClass _connectionClass;
        string Query = "";
        DataTable dt = new DataTable();

        /// <summary>
        /// Initializes a new instance of the MisReportsData class
        /// </summary>
        /// <param name="connectionClass">Database connection class instance for SAP HANA operations</param>

        public MisReportsData(ConnectionClass connectionClass)
        {
            _connectionClass = connectionClass;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Document Drafts Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Retrieves document drafts report based on user, document type, and date range
        /// Includes comprehensive document information such as posting details, business partner data, 
        /// dispatch information, payment blocks, e-invoice details, and various custom fields
        /// </summary>
        /// <param name="UserSign">User signature/name to filter documents by specific user</param>
        /// <param name="ObjType">Document object type (e.g., sales order, delivery, invoice)</param>
        /// <param name="FromDate">Start date for the report period (inclusive)</param>
        /// <param name="Todate">End date for the report period (inclusive)</param>
        /// <returns>DataTable containing document draft details with all relevant fields</returns>

        public DataTable DocumentDrafts(string? UserSign, string? ObjType, string FromDate, string Todate)
        {
            string Query = $@"
                SELECT 
                       T0.""ObjType"" as ""Document"",
                       T0.""DocNum"" as ""Document No"",
                       T0.""DocDate"" as ""Posting Date"",
                       T0.""CardCode"" as ""BP Code"",
                       T0.""NumAtCard"" as ""Cust./Vend. Ref. No."",
                       T0.""Comments"" as ""Remarks"", 
                       T0.""U_UNE_MOD"" AS ""Mode of Dispatch"", 
                       T0.""U_PAYBLOCK"" AS ""Block Payment"", 
                       T0.""U_IRN"" AS ""IRN Number"", 
                       T0.""U_ACKNO"" AS ""Acknowledgement Number"", 
                       T0.""U_OverHeadC"" as ""OverHead Cost"",
                       T0.""U_EBRC"" AS ""EBRC Number"", 
                       T0.""U_EInvoice"" as ""E-Invoice"", 
                       T0.""U_Segments"" as ""Segments"", 
                       T0.""U_AMT_FC"" AS ""Amount in FC"",
                       T0.""U_Com_Inv_No"" as ""Commercial Invoice No"",
                       T0.""U_Com_Inv_Dt"" as ""Commercial Invoice Date"", 
                       T0.""U_Forwarder"" as ""Forwarder"", 
                       T0.""U_Country"", 
                       T0.""U_ROSCTL_Amt"" as ""ROSCTL Amt"",
                       T0.""U_Validate"", 
                       T0.""U_CanDel"" as ""Cancel Delivery"", 
                       T0.""U_SYNC"" AS ""Sync"", 
                       T0.""U_UPDATE"" AS ""Update""
                FROM ""**DB**"".ODRF T0
                LEFT JOIN ""**DB**"".OUSR T1 ON T0.""UserSign"" = T1.""USERID""
                WHERE T0.""DocDate"" >= '{FromDate}' 
                  AND T0.""DocDate"" <= '{Todate}' 
            ";

            if (!string.IsNullOrEmpty(ObjType))
            {
                Query += $@" AND T0.""ObjType"" = '{ObjType}' ";
            }
            if (!string.IsNullOrEmpty(UserSign))
            {
                Query += $@" AND  T0.""UserSign"" = '{UserSign}' ";
            }

            DataTable dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }


        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Document Drafts Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Document Count Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates comprehensive document count report across all SAP document types
        /// Provides daily breakdown of document creation counts including sales orders, deliveries, invoices,
        /// credit memos, purchase orders, goods receipts/issues, inventory transfers, and payments
        /// </summary>
        /// <param name="FromDate">Start date for counting documents (YYYY-MM-DD format)</param>
        /// <param name="Todate">End date for counting documents (YYYY-MM-DD format)</param>
        /// <returns>DataTable with daily document counts across all document types, zero counts for missing document types per date</returns>

        public DataTable Document_Count(string FromDate, string Todate)
        {
            string FormatedFromDate = DateTime.Parse(FromDate).ToString("yyyy-MM-dd");
            string FormatedToDate = DateTime.Parse(Todate).ToString("yyyy-MM-dd");
            Query = @$"SELECT 
                Dates.""TaxDate"" as ""Dates"",
                IFNULL(SO.Count, 0) AS ""Sales Orders"",
                IFNULL(DL.Count, 0) AS ""Deliveries"",
                IFNULL(AR.Count, 0) AS ""A/R Invoices"",
                IFNULL(CM.Count, 0) AS ""A/R Credit Memos"",
                IFNULL(PO.Count, 0) AS ""Purchase Orders"",
                IFNULL(GRPO.Count, 0) AS ""GRPOs"",
                IFNULL(AP.Count, 0) AS ""A/P Invoices"",
                IFNULL(APCM.Count, 0) AS ""A/P Credit Memos"",
                IFNULL(GR.Count, 0) AS ""Goods Receipt"",
                IFNULL(GI.Count, 0) AS ""Goods Issue"",
                IFNULL(IT.Count, 0) AS ""Inventory Transfer"",
                IFNULL(IP.Count, 0) AS ""Incoming Paymets"",
                IFNULL(OP.Count, 0) AS ""Outgoing Payments""
                
                FROM (
                    SELECT DISTINCT ""TaxDate"" FROM (
                        SELECT ""TaxDate"" FROM ""**DB**"".ORDR T0 WHERE T0.""TaxDate"" >= '{FromDate}' and T0.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".ODLN T1 WHERE T1.""TaxDate"" >= '{FromDate}' and T1.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OINV T2 WHERE T2.""TaxDate"" >= '{FromDate}' and T2.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".ORIN T3 WHERE T3.""TaxDate"" >= '{FromDate}' and T3.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OPOR T4  WHERE T4.""TaxDate"" >='{FromDate}' and T4.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OPDN T5 WHERE T5.""TaxDate"" >= '{FromDate}' and T5.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OPCH T6 WHERE T6.""TaxDate"" >= '{FromDate}' and T6.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".ORPC T7 WHERE T7.""TaxDate"" >= '{FromDate}' and T7.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OIGN T8 WHERE T8.""TaxDate"" >= '{FromDate}' and T8.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OIGE T9 WHERE T9.""TaxDate"" >= '{FromDate}' and T9.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OWTR T10 WHERE T10.""TaxDate"" >='{FromDate}' and T10.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".ORCT T11 WHERE T11.""TaxDate"" >='{FromDate}' and T11.""TaxDate"" <= '{Todate}'
                        UNION SELECT ""TaxDate"" FROM ""**DB**"".OVPM T12 WHERE T12.""TaxDate"" >='{FromDate}' and T12.""TaxDate"" <= '{Todate}'
                    ) AS AllDates
                ) as Dates
               
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".ORDR GROUP BY ""TaxDate"" ) SO ON SO.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".ODLN GROUP BY ""TaxDate"" ) DL ON DL.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OINV GROUP BY ""TaxDate"" ) AR ON AR.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".ORIN GROUP BY ""TaxDate"" ) CM ON CM.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OPOR GROUP BY ""TaxDate"" ) PO ON PO.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OPDN GROUP BY ""TaxDate"" ) GRPO ON GRPO.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OPCH GROUP BY ""TaxDate"" ) AP ON AP.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".ORPC GROUP BY ""TaxDate"" ) APCM ON APCM.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OIGN GROUP BY ""TaxDate"" ) GR ON GR.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OIGE GROUP BY ""TaxDate"" ) GI ON GI.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OWTR GROUP BY ""TaxDate"" ) IT ON IT.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".ORCT GROUP BY ""TaxDate"" ) IP ON IP.""TaxDate"" = Dates.""TaxDate""
                LEFT JOIN ( SELECT ""TaxDate"", COUNT(*) AS Count FROM ""**DB**"".OVPM GROUP BY ""TaxDate"" ) OP ON OP.""TaxDate"" = Dates.""TaxDate""
                WHERE Dates.""TaxDate"" >= '{FromDate}' and Dates.""TaxDate"" <= '{Todate}'
                ORDER BY Dates.""TaxDate"""
            ;
            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Document Count Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //BP In SAP Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Retrieves Business Partner (BP) information from SAP including customer and vendor details
        /// Provides filtered view of business partners with their contact information, type classification, and current balances
        /// </summary>
        /// <param name="CardName">Business Partner code for filtering (use "0" for no filter)</param>
        /// <param name="GroupName">Business Partner group name for filtering (use "--Please Select--" for no filter)</param>
        /// <returns>DataTable containing BP code, name, type (Customer/Vendor), group, mobile number, and current balance</returns>

        public DataTable Bp_Sap(string CardName = "", string GroupName = "")
        {
            if (CardName == "--Please Select--") CardName = "";
            if (GroupName == "--Please Select--") GroupName = "";

            string Query = @"
                SELECT 
                    T0.""CardCode"" as ""BP Code"",
                    T0.""CardName"" as ""BP Name"",
                    CASE WHEN T0.""CardType"" = 'S' THEN 'Vendor' ELSE 'Customer' END AS ""Type"",
                    T1.""GroupName"" as ""Group"",
                    T0.""Phone1"" as ""Mobile No"",
                    T0.""Balance""
                FROM ""**DB**"".OCRD T0
                LEFT JOIN ""**DB**"".OCRG T1 ON T0.""GroupCode"" = T1.""GroupCode""
                WHERE 1=1"
            ;
            if (!string.IsNullOrEmpty(CardName))
            {
                Query += $" AND T0.\"CardName\" = '{CardName}'";
            }
            if (!string.IsNullOrEmpty(GroupName))
            {
                Query += $" AND T1.\"GroupName\" = '{GroupName}'";
            }

            DataTable dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }


        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //BP In SAP Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Credit Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates GST Credit Note report for accounts receivable credit memos with comprehensive tax calculations
        /// Includes GSTIN validation, tax rate breakdowns (CGST, SGST, IGST), reverse charge indicators, 
        /// and ITC eligibility determination for compliance reporting
        /// </summary>
        /// <param name="FromDate">Start date for credit note filtering (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for credit note filtering (YYYY-MM-DD format)</param>
        /// <param name="CardName">Business Partner Name filter (use "0" for all partners)</param>
        /// <param name="CompanyName">Filter data using CompanyName filter</param>
        /// <returns>DataTable with detailed GST credit note information including tax breakdowns and compliance fields</returns>

        public DataTable GST_Credit(string FromDate, string ToDate, string CardName, string CompanyName)
        {
            if (CardName == "0")
            {
                CardName = "";
            }
            if (CompanyName == "0")
            {
                CompanyName = "";
            }

            Query = $@"SELECT 
                    CASE WHEN T0.""GSTTranTyp"" ='GA' THEN 'GST Tax Invoice' ELSE 'Bill of Supply' END AS ""GST Type"",
                    CASE  WHEN T3.""DocEntry"" = T4.""DocEntry"" AND T0.""NumAtCard"" = T4.""NumAtCard""  THEN T6.""GSTRegnNo""   ELSE NULL 
                    END AS ""GSTIN"", 
                    T0.""CardName"" AS ""Name of Party"", 
                    T5.""State1"" AS ""State"", 
                    '' AS ""POS"",  
                    T0.""NumAtCard"" AS ""Credit/Debit No"", 
                    T0.""DocDate"" AS ""Credit/Debit Date"",
                    CASE   WHEN T3.""DocEntry"" = T4.""DocEntry""  THEN T4.""DocNum""   ELSE NULL 
                    END AS ""Invoice No"", 
                    T4.""DocDate"" AS ""Invoice Date"", 
                    (T0.""DocTotalSy"" - T0.""VatSumSy"" + T0.""WTAppliedS"" - T0.""RoundDifSy"" + T0.""DiscSum"") AS ""Differential Value (+/-)"", 
                    CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""CGST Rate"",
                   CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND ((T0.""VatSumSy""/2),2) ELSE NULL END AS ""CGST Amt"",
                   CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""SGST Rate"",
                   CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND((T0.""VatSumSy""/2),2)  ELSE NULL END AS ""SGST Amt"",
                   CASE WHEN T1.""TaxCode"" LIKE 'IGST@%' or T1.""TaxCode"" LIKE 'NIGST@%' THEN T7.""Rate"" ELSE NULL END AS ""IGST Rate"",
                   CASE WHEN T1.""TaxCode"" LIKE 'IGST@%' or T1.""TaxCode"" LIKE 'NIGST@%' THEN ROUND(T0.""VatSumSy"",2) ELSE NULL END AS ""IGST Amt"", 0 as ""Cess Rate"", 0 as ""Cess Amt"", CASE WHEN T0.""DocType"" = 'I' THEN 'Inputs' WHEN T0.""DocType"" = 'S' THEN 'Input Services' ELSE NULL END as ""Eligibility of ITC"",
                   'Credit' as ""Debit/Credit Note Type"",
                   Case WHEN T1.""TaxCode"" LIKE 'R%' THEN 'Yes' ELSE 'No' END as ""Reverse Charge"", '' as ""Reason for Issuing DR/CR Note"",'' AS ""Pre-GST Regime"",
                   T0.""DocNum"" as ""Voucher No"",
                   T0.""DocDate"" AS ""Voucher Date"",
                   T0.""ObjType"" as ""TC"",
                   T10.""AcctName"" as ""Expense Name"",
                   T8.""TaxIdNum"" as ""Company GSTIN""
                FROM ""**DB**"".ORIN T0
                LEFT JOIN (SELECT ""DocEntry"",""TaxCode"",""AcctCode"" FROM ""**DB**"".RIN1 GROUP BY ""DocEntry"",""TaxCode"",""AcctCode"") AS T1 ON T0.""DocEntry"" = T1.""DocEntry""
                LEFT JOIN (SELECT ""DocEntry"", ""TrgetEntry"" FROM ""**DB**"".INV1 GROUP BY ""DocEntry"", ""TrgetEntry"") AS T3 ON T1.""DocEntry"" = T3.""TrgetEntry""
                LEFT JOIN  ""**DB**"".OINV T4 ON T3.""DocEntry"" = T4.""DocEntry"" AND T0.""NumAtCard"" = T4.""NumAtCard""
                LEFT JOIN  ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                LEFT JOIN ( SELECT C1.""CardCode"", C1.""GSTRegnNo"" FROM ""**DB**"".CRD1 C1
                              INNER JOIN ( SELECT ""CardCode"", MAX(""LineNum"") AS MaxLine FROM ""**DB**"".CRD1 GROUP BY ""CardCode"" ) AS Latest ON C1.""CardCode"" = Latest.""CardCode"" AND C1.""LineNum"" = Latest.MaxLine
                          ) AS T6 ON T5.""CardCode"" = T6.""CardCode""

                LEFT JOIN ""**DB**"".OSTC T7 ON T1.""TaxCode""= T7.""Code""
                LEFT JOIN ""**DB**"".OBPL T8 ON T0.""BPLName"" = T8.""BPLName""
                LEFT JOIN ""**DB**"".OACT T10 ON T1.""AcctCode"" = T10.""AcctCode""
                WHERE  T0.""DocDate"" >= '{FromDate}' AND T0.""DocDate"" <= '{ToDate}'
            ";

            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $@" AND T0.""BPLName"" = '{CompanyName}' ";
            }
            if (!string.IsNullOrEmpty(CardName) && CardName != "--Select CardName--")
            {
                Query += $@" AND T0.""CardName"" = '{CardName}' ";
            }
            Query += " ORDER BY  T0.\"DocNum\"; ";

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Credit Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Credit Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates GST Debit Note report for accounts payable credit memos with detailed tax analysis
        /// Provides comprehensive debit note information including GST type classification, party details,
        /// tax calculations (CGST, SGST, IGST), ITC eligibility, and reverse charge applicability
        /// </summary>
        /// <param name="FromDate">Start date for debit note filtering (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for debit note filtering (YYYY-MM-DD format)</param>
        /// <param name="CardName">Vendor name filter (use "0" for all vendors)</param>
        /// <param name="BplID">Branch/Plant ID for location-specific filtering (use "--Please Select--" for all branches)</param>
        /// <returns>DataTable with detailed GST purchase information including tax breakdowns, HSN/SAC codes, and import/export details</returns>="BplID">Branch/Plant ID for location-specific filtering (use "--Please Select--" for all locations)</param>
        /// <returns>DataTable with detailed GST debit note data including tax breakdowns and compliance information</returns>

        public DataTable GST_Debit(string FromDate, string ToDate, string CardName, string CompanyName)
        {
            if (CardName == "0")
            {
                CardName = "";
            }
            if (CompanyName == "0")
            {
                CompanyName = "";
            }

            Query = $@"SELECT 
                        CASE WHEN T0.""GSTTranTyp"" ='GA' THEN 'GST Tax Invoice' ELSE 'Bill of Supply' END AS ""GST Type"",
                        CASE  WHEN T3.""DocEntry"" = T4.""DocEntry"" AND T0.""NumAtCard"" = T4.""NumAtCard"" THEN T6.""GSTRegnNo"" ELSE NULL END AS ""GSTIN"", 
                        T0.""CardName"" AS ""Name of Party"", 
                        T5.""State1"" AS ""State"", 
                        '' AS ""POS"",  
                        T0.""NumAtCard"" AS ""Credit/Debit No"", 
                        T0.""DocDate"" AS ""Credit/Debit Date"",
                        CASE WHEN T3.""DocEntry"" = T4.""DocEntry"" THEN T4.""DocNum"" ELSE NULL END AS ""Invoice No"", 
                        T4.""DocDate"" AS ""Invoice Date"", 
                        (T0.""DocTotalSy"" - T0.""VatSumSy"" + T0.""WTAppliedS"" - T0.""RoundDifSy"" + T0.""DiscSum"") AS ""Differential Value (+/-)"", 
                        CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""CGST Rate"",
                        CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND ((T0.""VatSumSy""/2),2) ELSE NULL END AS ""CGST Amt"",
                        CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""SGST Rate"",
                        CASE WHEN T1.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND((T0.""VatSumSy""/2),2)  ELSE NULL END AS ""SGST Amt"",
                        CASE WHEN T1.""TaxCode"" LIKE 'IGST@%' or T1.""TaxCode"" LIKE 'NIGST@%' THEN T7.""Rate"" ELSE NULL END AS ""IGST Rate"",
                        CASE WHEN T1.""TaxCode"" LIKE 'IGST@%' or T1.""TaxCode"" LIKE 'NIGST@%' THEN ROUND(T0.""VatSumSy"",2) ELSE NULL END AS ""IGST Amt"",
                        0 as ""Cess Rate"", 0 as ""Cess Amt"", CASE WHEN T0.""DocType"" = 'I' THEN 'Inputs' WHEN T0.""DocType"" = 'S' THEN 'Input Services' ELSE NULL END as ""Eligibility of ITC"",
                        'Debit' as ""Debit/Credit Note Type"",
                        Case WHEN T1.""TaxCode"" LIKE 'R%' THEN 'Yes' ELSE 'No' END as ""Reverse Charge"",  '' as ""Reason for Issuing DR/CR Note"",'' AS ""Pre-GST Regime"",
                        T0.""DocNum"" as ""Voucher No"",
                        T0.""DocDate"" AS ""Voucher Date"",
                        T0.""ObjType"" as ""TC"",
                        T10.""AcctName"" as ""Expense Name"",
                        T8.""TaxIdNum"" as ""Company GSTIN""
                    FROM  ""**DB**"".ORPC T0
                    LEFT JOIN (SELECT ""DocEntry"",""TaxCode"", ""AcctCode""  FROM ""**DB**"".RPC1 GROUP BY ""DocEntry"",""TaxCode"", ""AcctCode"" ) AS T1 ON T0.""DocEntry"" = T1.""DocEntry""
                    LEFT JOIN (SELECT ""DocEntry"", ""TrgetEntry"" FROM ""**DB**"".PCH1 GROUP BY ""DocEntry"", ""TrgetEntry"") AS T3 ON T1.""DocEntry"" = T3.""TrgetEntry""
                    LEFT JOIN ""**DB**"".OPCH T4 ON T3.""DocEntry"" = T4.""DocEntry"" AND T0.""NumAtCard"" = T4.""NumAtCard""
                    LEFT JOIN ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                    LEFT JOIN (
                         SELECT C1.""CardCode"", C1.""GSTRegnNo"" FROM ""**DB**"".CRD1 C1 INNER JOIN 
                           (
                             SELECT ""CardCode"", MAX(""LineNum"") AS MaxLine FROM ""**DB**"".CRD1 GROUP BY ""CardCode""
                           ) AS Latest ON C1.""CardCode"" = Latest.""CardCode"" AND C1.""LineNum"" = Latest.MaxLine
                    ) AS T6 ON T5.""CardCode"" = T6.""CardCode""

                    LEFT JOIN ""**DB**"".OSTC T7 ON T1.""TaxCode""= T7.""Code""
                    LEFT JOIN ""**DB**"".OBPL T8 ON T0.""BPLName"" = T8.""BPLName""
                    LEFT JOIN ""**DB**"".OACT T10 ON T1.""AcctCode"" = T10.""AcctCode""
                    WHERE T0.""DocDate"" >='{FromDate}' AND T0.""DocDate""<='{ToDate}'
            ";

            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $"AND T0.\"BPLName\" = '{CompanyName}'";
            }
            if (!string.IsNullOrEmpty(CardName) && CardName != "--Select CardName--")
            {
                Query += $"AND T0.\"CardName\" = '{CardName}'";
            }

            Query += @" ORDER BY  T0.""DocNum""";

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Credit Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Purchase Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates comprehensive GST Purchase Register report for accounts payable invoices
        /// Includes detailed tax calculations, HSN/SAC code mapping, ITC eligibility determination,
        /// import/export details, and vendor GSTIN validation for GST compliance and filing
        /// </summary>
        /// <param name="FromDate">Start date for purchase invoice filtering (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for purchase invoice filtering (YYYY-MM-DD format)</param>
        /// <param name="CardName">Vendor name filter (use "0" for all vendors)</param>
        /// <param name = "CompanyName">CompanyName filter </param>

        public DataTable GST_Purchase(string FromDate, string ToDate, string CardName, string CompanyName)
        {
            if (CardName == "0")
            {
                CardName = "";
            }
            if (CompanyName == "0")
            {
                CompanyName = "";
            }

            Query = @$"SELECT T2.""GSTRegnNo"",
                           T0.""CardName"" AS ""Name of Party"",
                           T10.""Name"" AS ""State"",
                           '' AS ""POS"", 
                           T0.""NumAtCard"" AS ""Invoice No"",
                           T5.""LineTotal"" as ""Item Value"",
                           CASE WHEN T5.""HsnEntry"" <> 0 THEN T3.""ChapterID"" 
                                WHEN T5.""SacEntry"" <> 0 THEN T4.""ServCode"" 
                                ELSE NULL END as ""HSN/SAC Code"",
                           CASE WHEN T0.""DocType"" = 'I' THEN 'Goods' 
                                WHEN T0.""DocType"" = 'S' THEN 'Services' END as ""Goods/Services"",
                           (T0.""DocTotalSy"" - T0.""VatSumSy"" + T0.""WTAppliedS"" - T0.""RoundDifSy"" + T0.""DiscSum"" - T0.""TotalExpns"") as ""Taxable Value"",
                           CASE WHEN T0.""DocType"" = 'I' THEN T5.""Quantity"" 
                                WHEN T0.""DocType"" = 'S' THEN NULL END as ""Qty"", 
                           T13.""BuyUnitMsr"" as ""UQC"",
                           CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""CGST Rate"",
                           CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND((T0.""VatSumSy""/2),2) ELSE NULL END AS ""CGST Amt"",
                           CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""SGST Rate"",
                           CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND((T0.""VatSumSy""/2),2) ELSE NULL END AS ""SGST Amt"",
                           CASE WHEN T5.""TaxCode"" LIKE 'IGST@%' OR T5.""TaxCode"" LIKE 'NIGST@%' THEN T7.""Rate"" ELSE NULL END AS ""IGST Rate"",
                           CASE WHEN T5.""TaxCode"" LIKE 'IGST@%' OR T5.""TaxCode"" LIKE 'NIGST@%' THEN ROUND(T0.""VatSumSy"",2) ELSE NULL END AS ""IGST Amt"",
                           0 as ""Cess Rate"", 
                           0 as ""Cess Amt"",
                           CASE WHEN T0.""DocType"" = 'I' THEN 'Inputs' 
                                WHEN T0.""DocType"" = 'S' THEN 'Input Services' 
                                ELSE NULL END as ""Eligibility of ITC"",
                           CASE WHEN T0.""GSTTranTyp"" = 'GA' THEN 'No' ELSE 'Yes' END AS ""Bill of Supply"",
                           CASE WHEN T5.""TaxCode"" LIKE 'R%' THEN 'Yes' ELSE 'No' END as ""Reverse Charge"",
                           CASE WHEN T5.""TaxCode"" LIKE 'N%' THEN 'Non GST' ELSE NULL END AS ""Supply Type"",
                           '' as ""Import Type"",
                           T0.""U_Port"" as ""Port Code"", 
                           T0.""U_Ship_Bill_No"" as ""Shipping Bill/ Bill of Export No."", 
                           T0.""U_Ship_Bill_DT"" as ""Shipping Bill/ Bill of Export Date"",
                           T0.""DocDate"" AS ""Invoice Date"",
                           T12.""U_BOE"" AS ""BOE No"", 
                           '' AS ""BOE Date"", 
                           T0.""DocTotal"" as ""Total Value"",
                           T0.""DocNum"" as ""Voucher No"", 
                           T0.""DocDate"" as ""Voucher Date"", 
                           '' as ""INELIGIBLE ITC(AS PER SECTION 17(5))"",
                           T0.""ObjType"" as ""TC"", 
                           T8.""AcctName"" as ""Expense Name"",
                           T9.""TaxIdNum"" as ""Company GSTIN"", 
                           CASE WHEN T0.""DocType"" = 'I' THEN T5.""ItemCode"" 
                                WHEN T0.""DocType"" = 'S' THEN T5.""Dscription"" END as ""Item""
                    FROM ""**DB**"".OPCH T0
                    LEFT JOIN ""**DB**"".PCH1 T5 ON T0.""DocEntry"" = T5.""DocEntry""
                    LEFT JOIN ""**DB**"".OCRD T1 ON T0.""CardCode"" = T1.""CardCode""
                    LEFT JOIN (
                        SELECT C1.""CardCode"", C1.""GSTRegnNo""
                        FROM ""**DB**"".CRD1 C1
                        INNER JOIN (
                            SELECT ""CardCode"", MAX(""LineNum"") AS MaxLine
                            FROM ""**DB**"".CRD1
                            GROUP BY ""CardCode""
                        ) AS Latest ON C1.""CardCode"" = Latest.""CardCode"" AND C1.""LineNum"" = Latest.MaxLine
                    ) AS T2 ON T1.""CardCode"" = T2.""CardCode""
                    LEFT JOIN ""**DB**"".OCHP T3 ON T5.""HsnEntry"" = T3.""AbsEntry""
                    LEFT JOIN ""**DB**"".OSAC T4 ON T5.""SacEntry"" = T4.""AbsEntry""
                    LEFT JOIN ""**DB**"".OSTC T7 ON T5.""TaxCode"" = T7.""Code""
                    LEFT JOIN ""**DB**"".OACT T8 ON T5.""AcctCode"" = T8.""AcctCode""
                    LEFT JOIN ""**DB**"".OBPL T9 ON T0.""BPLId"" = T9.""BPLId""
                    LEFT JOIN ""**DB**"".OCST T10 ON T1.""State1"" = T10.""Code""
                    LEFT JOIN ""**DB**"".VPM2 T11 ON T0.""DocEntry"" = T11.""DocEntry""
                    LEFT JOIN ""**DB**"".OVPM T12 ON T11.""DocNum"" = T12.""DocEntry""
                    LEFT JOIN ""**DB**"".OITM T13 ON T5.""ItemCode"" = T13.""ItemCode""
                    WHERE T0.""DocDate"" >= '{FromDate}' 
                      AND T0.""DocDate"" <= '{ToDate}' 
            ";

            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $"AND T0.\"BPLName\" <= '{CompanyName}'";
            }
            if (!string.IsNullOrEmpty(CardName) && CardName != "--Select CardName--")
            {
                Query += $"AND T0.\"CardName\" <= '{CardName}'";
            }

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Purchase Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Sales Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates detailed GST Sales Register report for accounts receivable invoices
        /// Includes customer GSTIN, invoice/tax details, HSN/SAC mapping, 
        /// GST rate breakup (CGST, SGST, IGST), place of supply, and supply type classification.
        /// Useful for GST return filing, compliance checks, and reconciliation.
        /// </summary>
        /// <param name="FromDate">Start date for sales invoice filtering (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for sales invoice filtering (YYYY-MM-DD format)</param>
        /// <param name="CardName">Customer name filter (use "0" for all customers)</param>
        /// <param name="CompanyName">Filters the data using CompanyName</param>
        /// <returns>DataTable containing GST Sales Register details</returns>

        public DataTable GST_Sales(string FromDate, string ToDate, string CardName, string CompanyName)
        {
            if (CardName == "0")
            {
                CardName = "";
            }
            if (CompanyName == "0")
            {
                CompanyName = "";
            }

            Query = $@"
                      SELECT T2.""GSTRegnNo"", 
                      '' AS ""Party UIN"",
                      T0.""CardName"" AS ""Name of Party"",
                      T10.""Name"" AS ""State"",
                      '' AS ""POS"",
                      T0.""NumAtCard"" AS ""Invoice No"",
                      T0.""DocDate"" AS ""Invoice Date"", 
                      T0.""DocTotal"" as ""Total Invoice Value"",
                      CASE WHEN T5.""HsnEntry"" <>0 THEN T3.""ChapterID"" WHEN T5.""SacEntry"" <> 0 THEN T4.""ServCode"" else null end as ""HSN/SAC Code"",
                      CASE WHEN T0.""DocType"" = 'I' THEN 'Goods' WHEN T0.""DocType"" = 'S' THEN 'Services' end as ""Goods/Services"",
                      (T0.""DocTotalSy"" - T0.""VatSumSy"" + T0.""WTAppliedS"" - T0.""RoundDifSy"" + T0.""DiscSum"" - T0.""TotalExpns"") as ""Taxable Value"",
                      CASE WHEN T0.""DocType"" = 'I' THEN T5.""Quantity"" WHEN T0.""DocType"" = 'S' THEN NULL end as ""Qty"", 
                      T13.""BuyUnitMsr"" as ""UQC"",
                      CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""CGST Rate"",
                      CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND ((T0.""VatSumSy""/2),2) ELSE NULL END AS ""CGST Amt"",
                      CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN T7.""Rate""/2 ELSE NULL END AS ""SGST Rate"",
                      CASE WHEN T5.""TaxCode"" LIKE 'CG+SG@%' THEN ROUND((T0.""VatSumSy""/2),2)  ELSE NULL END AS ""SGST Amt"",
                      CASE WHEN T5.""TaxCode"" LIKE 'IGST@%' or T5.""TaxCode"" LIKE 'NIGST@%' THEN T7.""Rate"" ELSE NULL END AS ""IGST Rate"",
                      CASE WHEN T5.""TaxCode"" LIKE 'IGST@%' or T5.""TaxCode"" LIKE 'NIGST@%' THEN ROUND(T0.""VatSumSy"",2) ELSE NULL END AS ""IGST Amt"",
                      0 as ""Cess Rate"", 
                      0 as ""Cess Amt"", 
                      CASE WHEN T5.""TaxCode"" LIKE 'N%' THEN 'Non GST' ELSE NULL END AS ""Supply Type"", 
                      '' as ""Export Type"",
                      Case WHEN T5.""TaxCode"" LIKE 'R%' THEN 'Yes' ELSE 'No' END as ""Reverse Charge"", 
                      T0.""U_Port"" as ""Port Code"", 
                      T0.""U_Ship_Bill_No"" as ""Shipping Bill/ Bill of Export No."", 
                      T0.""U_Ship_Bill_DT"" as ""Shipping Bill/ Bill of Export Date"", 
                      '' as ""ECOM GSTIN"",
                      T0.""DocNum"" as ""Voucher No"", 
                      T0.""DocDate"" as ""Voucher Date"",
                      '' as ""Lease of Old Car"", 
                      T0.""ObjType"" as ""TC"", 
                      T8.""AcctName"" as ""Expense Name"",
                      T9.""TaxIdNum"" as ""Company GSTIN"", 
                      CASE WHEN T0.""DocType"" = 'I' THEN T5.""ItemCode"" WHEN T0.""DocType"" = 'S' THEN T5.""Dscription"" end as ""Item""
                    FROM ""**DB**"".OINV T0
                    LEFT JOIN ""**DB**"".INV1 T5 ON T0.""DocEntry"" = T5.""DocEntry""
                    LEFT JOIN ""**DB**"".OCRD T1 ON T0.""CardCode"" = T1.""CardCode""
                    LEFT JOIN (
                                SELECT C1.""CardCode"", C1.""GSTRegnNo""
                                FROM ""**DB**"".CRD1 C1
                                  INNER JOIN (
                                                SELECT ""CardCode"", MAX(""LineNum"") AS MaxLine
                                                FROM ""**DB**"".CRD1
                                                GROUP BY ""CardCode""
                                              ) AS Latest ON C1.""CardCode"" = Latest.""CardCode"" AND C1.""LineNum"" = Latest.MaxLine
                              ) AS T2 ON T1.""CardCode"" = T2.""CardCode""
                    LEFT JOIN ""**DB**"".OCHP T3 ON T5.""HsnEntry"" = T3.""AbsEntry""
                    LEFT JOIN ""**DB**"".OSAC T4 ON T5.""SacEntry"" = T4.""AbsEntry""
                    LEFT JOIN ""**DB**"".OSTC T7 ON T5.""TaxCode""= T7.""Code""
                    LEFT JOIN ""**DB**"".OACT T8 ON T5.""AcctCode"" = T8.""AcctCode""
                    LEFT JOIN ""**DB**"".OBPL T9 ON T0.""BPLId"" = T9.""BPLId""
                    LEFT JOIN ""**DB**"".OCST T10 ON T1.""State1"" = T10.""Code""
                    LEFT JOIN ""**DB**"".OITM T13 ON T5.""ItemCode"" = T13.""ItemCode""
                    WHERE 
                        T0.""DocDate"" >= '{FromDate}'
                        AND T0.""DocDate"" <= '{ToDate}' 
            ";

            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $"AND T0.\"BPLName\" = '{CompanyName}'";
            }
            if (!string.IsNullOrEmpty(CardName) && CardName != "--Select CardName--")
            {
                Query += $" AND T0.\"CardName\" = '{CardName}';";
            }

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GST Sales Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Payment Draft Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates Payment Draft Register report including vendor payments, receipts, and draft status.
        /// Helps in tracking pending drafts, approvals, and reconciliation with bank entries.
        /// </summary>
        /// <param name="FromDate">Start date for filtering draft payments (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for filtering draft payments (YYYY-MM-DD format)</param>
        /// <param name="CardCode">Business Partner code filter (use "0" for all partners)</param>
        /// <param name="BplID">Business Place filter</param>
        /// <returns>DataTable containing Payment Draft details</returns>

        public DataTable Payment_Draft(string ObjType, string Name, string FromDate, string ToDate)
        {
            if (Name == "--Select UserSign--") { Name = ""; }
            Query = $@"
                    SELECT 
                        T0.""DocNum"" as ""Document No"",
                        T0.""DocDate"" as ""Posting Date"",
                        T0.""CardCode"" as ""BP Code"" ,
                        T0.""CardName"" as ""BP Name"",
                        '' as ""Total"",
                        T0.""Comments"" as ""Remarks"",
                        T0.""BPLName"" as ""Branch Name"", 
                        T0.""U_UNE_Narration"",
                        T0.""U_Type"", T0.""U_EMPCODE""
                    FROM ""**DB**"".OPDF T0
                    LEFT JOIN ""**DB**"".OUSR T1 ON T0.""UserSign"" = T1.""USERID""
                    WHERE T0.""DocDate"" >= '{FromDate}' and T0.""DocDate"" <= '{ToDate}'  
            ";

            if (!string.IsNullOrEmpty(ObjType))
            {
                Query += $@" AND T0.""ObjType"" = '{ObjType}' ";
            }
            if (!string.IsNullOrEmpty(Name))
            {
                Query += $@" AND T1.""U_NAME"" = '{Name}'";
            }

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Payment Draft Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stale Check Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates report of stale cheques not presented/cleared within validity period.
        /// Helps in identifying expired cheques, revalidation, and reversal entries.
        /// </summary>
        /// <param name="FromDate">Start date for filtering cheques (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for filtering cheques (YYYY-MM-DD format)</param>
        /// <param name="BplID">Business Place filter</param>
        /// <returns>DataTable containing stale cheque details</returns>

        public DataTable Stale_Check(string FromDate, string ToDate)
        {

            Query = $@"
                    SELECT 
                        T1.""CheckNum"" as ""Check No."",
                        T1.""DueDate"" as ""Check Date"",
                        T0.""JrnlMemo"" as ""Remarks"",
                        T1.""CheckSum"" as ""Amount"",
                        T0.""U_CHCLEARDT"" as ""Clear Date"",
                        T0.""DocEntry"" as ""Voucher No."",
                        T0.""DocDate"" as ""Voucher Date"",
                        CASE WHEN T0.""CardCode"" LIKE 'V%' THEN T0.""CardName"" ELSE T0.""U_EMPCODE"" END as ""Party"",
                        FLOOR(MONTHS_BETWEEN(T1.""DueDate"" ,CURRENT_DATE )) AS ""MonthsOverdue""
                    FROM ""**DB**"".OVPM T0
                    INNER JOIN ""**DB**"".VPM1 T1 ON T0.""DocEntry"" = T1.""DocNum""
                    WHERE T0.""U_CHCLEARDT"" IS NULL AND FLOOR(MONTHS_BETWEEN(T1.""DueDate"" ,CURRENT_DATE)) >= 3 and T0.""DocDate"" >= '{FromDate}' and T0.""DocDate"" <= '{ToDate}'
            ";

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stale Check Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stock Summary Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates Stock Summary report with item-wise quantity, value, and warehouse distribution.
        /// Useful for inventory valuation, stock audits, and reconciliation with GL.
        /// </summary>
        /// <param name="FromDate">Start date for stock movement filtering (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for stock movement filtering (YYYY-MM-DD format)</param>
        /// <param name="ItemCode">Item code filter (use "0" for all items)</param>
        /// <param name="WhsCode">Warehouse code filter (use "0" for all warehouses)</param>
        /// <returns>DataTable containing Stock Summary details</returns>

        public DataTable Stock_Summary(string FromDate, string ToDate, string ItmsGrpNam)
        {

            if (ItmsGrpNam == "-- Select Item Group Name --")
            {
                ItmsGrpNam = "";
            }

            Query = $@"
                   SELECT 
                    T.""ItemCode"",
                    T1.""ItemName"" as ""Description"",
                    T1.""U_Process"" as ""Process"",
                    T1.""U_Width"" as ""Width"",
                    sum( COALESCE(GRN.""Price"" * GRN.""Quantity"", 0) +
                    COALESCE(GIN.""Price"" * GIN.""Quantity"", 0) +
                    COALESCE(TRF.""Price"" * TRF.""Quantity"", 0) +
                    COALESCE(GRPO.""Price"" * GRPO.""Quantity"", 0) +
                    COALESCE(DLV.""Price"" * DLV.""Quantity"", 0)) AS ""Total Amount"",
                    SUM(CASE WHEN T.""DocDate"" < '{FromDate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) AS ""Opening Bal."",
                    SUM(CASE WHEN T.""DocDate"" BETWEEN '{FromDate}' AND '{ToDate}' THEN T.""InQty"" ELSE 0 END) AS ""Received"",
                    SUM(CASE WHEN T.""DocDate"" BETWEEN '{FromDate}' AND '{ToDate}' THEN T.""OutQty"" ELSE 0 END) AS ""Issued"",
                    SUM(CASE WHEN T.""DocDate"" < '{FromDate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) + 
                    SUM(CASE WHEN T.""DocDate"" BETWEEN '{FromDate}' AND '{ToDate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) AS ""Closing Bal."",
                    T1.""InvntryUom"" as ""UOM"",
                    CASE WHEN T1.""EvalSystem"" = 'A' THEN 'Moving Average' else null end as ""Rate"",
                    '' as ""Amount""
                 FROM ""**DB**"".OINM T
                    LEFT JOIN ""**DB**"".OITM T1 ON T.""ItemCode"" = T1.""ItemCode""
                    LEFT JOIN ""**DB**"".IGN1 GRN ON  T.""CreatedBy"" = GRN.""DocEntry"" AND  T.""DocLineNum"" = GRN.""LineNum"" AND T.""TransType"" = 59
                    LEFT JOIN ""**DB**"".IGE1 GIN ON T.""CreatedBy"" = GIN.""DocEntry"" AND T.""DocLineNum"" = GIN.""LineNum"" AND T.""TransType"" = 60
                    LEFT JOIN ""**DB**"".WTR1 TRF ON T.""CreatedBy"" = TRF.""DocEntry"" AND T.""DocLineNum"" = TRF.""LineNum"" AND T.""TransType"" = 67
                    LEFT JOIN ""**DB**"".PDN1 GRPO ON T.""CreatedBy"" = GRPO.""DocEntry"" AND T.""DocLineNum"" = GRPO.""LineNum"" AND T.""TransType"" = 20
                    LEFT JOIN ""**DB**"".DLN1 DLV ON T.""CreatedBy"" = DLV.""DocEntry"" AND T.""DocLineNum"" = DLV.""LineNum"" AND T.""TransType"" = 15
                    LEFT JOIN ""**DB**"".OITB T3 ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""
                where  T3.""ItmsGrpNam"" ='{ItmsGrpNam}' 
                    GROUP BY T.""ItemCode"",T1.""ItemName"",T1.""InvntryUom"" ,T1.""U_Process"",T1.""U_Width"",T1.""EvalSystem"" 
                    ORDER BY T.""ItemCode""
            ";

            dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stock Summary Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GL In SAP Report Start 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates General Ledger report including debit/credit balances,
        /// account-wise transactions, and posting references.
        /// Supports drill-down for reconciliation with financial statements.
        /// </summary>
        /// <param name="FromDate">Start date for GL entries (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for GL entries (YYYY-MM-DD format)</param>
        /// <param name="AcctCode">Account code filter (use "0" for all accounts)</param>
        /// <param name="BplID">Business Place filter</param>
        /// <returns>DataTable containing General Ledger details</returns>

        public DataTable GL_SAP(string AccountName, string Type)
        {
            if (AccountName == "--Select Account--")
            {
                AccountName = "";
            }
            if (Type == "--Please Type--")
            {
                Type = "";
            }
            string Query = @$"
                SELECT X.""Account Code"", X.""Account Name"", X.""Type"",
                CASE 
                    WHEN X.""Type"" = 1 THEN ( SELECT SUM(""CurrTotal"") FROM ""**DB**"".""OACT""  WHERE LEFT(""AcctCode"", 1) = LEFT(X.""Account Code"", 1) GROUP BY LEFT(""AcctCode"", 1))
                    WHEN X.""Type"" = 2 THEN ( SELECT SUM(""CurrTotal"") FROM ""**DB**"".""OACT"" WHERE LEFT(""AcctCode"", 2) = LEFT(X.""Account Code"", 2) GROUP BY LEFT(""AcctCode"", 2))
                    WHEN X.""Type"" = 3 THEN ( SELECT SUM(""CurrTotal"") FROM ""**DB**"".""OACT"" WHERE LEFT(""AcctCode"", 4) = LEFT(X.""Account Code"", 4) GROUP BY LEFT(""AcctCode"", 4))
                    WHEN X.""Type"" = 4 THEN ( SELECT SUM(""CurrTotal"") FROM ""**DB**"".""OACT"" WHERE LEFT(""AcctCode"", 5) = LEFT(X.""Account Code"", 5) GROUP BY LEFT(""AcctCode"", 5))
                    WHEN X.""Type"" = 5 THEN ( SELECT SUM(""CurrTotal"") FROM ""**DB**"".""OACT"" WHERE ""AcctCode"" = X.""Account Code"")
                END AS ""Account""
                FROM (
                    SELECT T0.""AcctCode"" AS ""Account Code"", T0.""AcctName"" AS ""Account Name"", T0.""Levels"" AS ""Type"", T0.""CurrTotal"" AS ""Balance"" FROM ""**DB**"".""OACT"" T0) AS X    
                WHERE X.""Type"" = '{Type}'
            ";

            if (!string.IsNullOrEmpty(AccountName) && AccountName != "--Select Account--")
            {
                Query += $"AND X.\"Account Name\" = '{AccountName}'";
            }
            Query += @" ORDER BY X.""Account Code"" ";

            DataTable dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }


        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //GL In SAP Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //TCS Return Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates Tax Collected at Source (TCS) report for applicable sales transactions.
        /// Includes party PAN, transaction value, tax collected, and section-wise applicability.
        /// Useful for filing quarterly TCS returns and compliance audit.
        /// </summary>
        /// <param name="FromDate">Start date for TCS transactions (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for TCS transactions (YYYY-MM-DD format)</param>
        /// <param name="BplID">Business Place filter</param>
        /// <returns>DataTable containing TCS Return details</returns>

        public DataTable TCS_Return(string? FromDate, string? ToDate, string? CompanyName, string? CardName, string? ECode, string? Rate)
        {
            if (ECode == "--Select ECode--") { ECode = ""; }
            if (Rate == "--Select Rate--") { Rate = ""; }
            if (CardName == "--Select Card Code--") { CardName = ""; }
            if (CompanyName == "--Select Company--") { CompanyName = ""; }

            string Query = @"
                SELECT 
                    '' as ""Serial Number in Challan"",
                    T0.""U_PAN"" as ""Deductee Ref. No."", 
                    CASE WHEN T2.""Assessee"" = '1'  THEN 'Company' ELSE 'Others' END AS ""Deductee Code"",
                    '' as ""Mode"",
                    T4.""TaxId0"" as ""PAN of the Deductee"",
                    T0.""CardName"" as ""Name of the Deductee"",
                    T3.""eCode"" as ""Colletion Code"", 
                    '' as ""Date of Received/Debited"",
                    T0.""DocTotal"" as ""Total Value of Purchase"", 
                    T0.""DocTotal"" as ""Amount Received/Debited"", 
                    T1.""WTAmnt"" as ""TCS"",
                    0.00 AS ""Surcharge"",
                    0.00 AS ""Education Cess"",
                    T1.""WTAmnt"" as ""Total Tax Collected"", 
                    T1.""WTAmnt"" as ""Total Tax Deposited"",
                    T0.""DocDate"" as ""Date of Collection"", 
                    T1.""Rate"" as ""Rate at which Tax Collected"", 
                    T0.""DocNum"" as ""Voucher No."", 
                    T0.""ObjType"" as ""TC"",
                    T0.""DocDate"" as ""Voucher Date"", 
                    '' as ""Company No"",
                    T0.""U_GST"" AS ""Company GST"",
                    T2.""WTCode""
                FROM ""**DB**"".OPCH T0
                INNER JOIN ""**DB**"".PCH5 T1 ON T0.""DocEntry"" = T1.""AbsEntry""
                LEFT JOIN ""**DB**"".OWHT T2 ON T1.""WTCode"" = T2.""WTCode""
                LEFT JOIN ""**DB**"".OSEC T3 ON T2.""Section"" = T3.""AbsId""
                LEFT JOIN (
                    SELECT C.""CardCode"", C.""TaxId0"" 
                    FROM ""**DB**"".CRD7 C
                    INNER JOIN (
                        SELECT ""CardCode"", MAX(""TaxId0"") AS ""TaxId0"" 
                        FROM ""**DB**"".CRD7 
                        GROUP BY ""CardCode""
                    ) AS MaxEntry
                    ON C.""CardCode"" = MaxEntry.""CardCode"" AND C.""TaxId0"" = MaxEntry.""TaxId0""
                    GROUP BY C.""CardCode"", C.""TaxId0""
                ) T4 ON T0.""CardCode"" = T4.""CardCode""
                LEFT JOIN ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                WHERE T2.""WTCode"" LIKE 'TC%' "
            ;

            if (!string.IsNullOrEmpty(FromDate))
            {
                Query += $@" AND T0.""DocDate"" >= '{FromDate}' ";
            }
            if (!string.IsNullOrEmpty(ToDate))
            {
                Query += $@" AND T0.""DocDate"" <= '{ToDate}' ";
            }
            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $@" AND T0.""BPLName"" = '{CompanyName}' ";
            }
            if (!string.IsNullOrEmpty(CardName))
            {
                Query += $@" AND T0.""CardName"" = '{CardName}' ";
            }
            if (!string.IsNullOrEmpty(ECode))
            {
                Query += $@" AND T3.""eCode"" = '{ECode}' ";
            }
            if (!string.IsNullOrEmpty(Rate))
            {
                Query += $@" AND T1.""Rate"" = {Rate} ";
            }
            Query += @"
                UNION
                SELECT 
                    '' as ""Serial Number in Challan"",
                    T0.""U_PAN"" as ""Deductee Ref. No."", 
                    CASE WHEN T2.""Assessee"" = '1'  THEN 'Company' ELSE 'Others' END AS ""Deductee Code"",
                    '' as ""Mode"",
                    T4.""TaxId0"" as ""PAN of the Deductee"",
                    T0.""CardName"" as ""Name of the Deductee"",
                    T3.""eCode"" as ""Colletion Code"", 
                    '' as ""Date of Received/Debited"",
                    T0.""DocTotal"" as ""Total Value of Purchase"", 
                    T0.""DocTotal"" as ""Amount Received/Debited"", 
                    T1.""WTAmnt"" as ""TCS"",
                    0.00 AS ""Surcharge"",
                    0.00 AS ""Education Cess"",
                    T1.""WTAmnt"" as ""Total Tax Collected"", 
                    T1.""WTAmnt"" as ""Total Tax Deposited"",
                    T0.""DocDate"" as ""Date of Collection"", 
                    T1.""Rate"" as ""Rate at which Tax Collected"", 
                    T0.""DocNum"" as ""Voucher No."", 
                    T0.""ObjType"" as ""TC"",
                    T0.""DocDate"" as ""Voucher Date"", 
                    '' as ""Company No"",
                    T0.""U_GST"" AS ""Company GST"",
                    T2.""WTCode""
                FROM ""**DB**"".ODPO T0
                INNER JOIN ""**DB**"".DPO5 T1 ON T0.""DocEntry"" = T1.""AbsEntry""
                LEFT JOIN ""**DB**"".OWHT T2 ON T1.""WTCode"" = T2.""WTCode""
                LEFT JOIN ""**DB**"".OSEC T3 ON T2.""Section"" = T3.""AbsId""
                LEFT JOIN (
                    SELECT C.""CardCode"", C.""TaxId0"" 
                    FROM ""**DB**"".CRD7 C
                    INNER JOIN (
                        SELECT ""CardCode"", MAX(""TaxId0"") AS ""TaxId0"" 
                        FROM ""**DB**"".CRD7 
                        GROUP BY ""CardCode""
                    ) AS MaxEntry
                    ON C.""CardCode"" = MaxEntry.""CardCode"" AND C.""TaxId0"" = MaxEntry.""TaxId0""
                    GROUP BY C.""CardCode"", C.""TaxId0""
                ) T4 ON T0.""CardCode"" = T4.""CardCode""
                LEFT JOIN ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                WHERE T2.""WTCode"" LIKE 'TC%' "
            ;

            if (!string.IsNullOrEmpty(FromDate))
            {
                Query += $@" AND T0.""DocDate"" >= '{FromDate}' ";
            }
            if (!string.IsNullOrEmpty(ToDate))
            {
                Query += $@" AND T0.""DocDate"" <= '{ToDate}' ";
            }
            if (!string.IsNullOrEmpty(CompanyName))
            {
                Query += $@" AND T0.""BPLName"" = '{CompanyName}' ";
            }
            if (!string.IsNullOrEmpty(CardName))
            {
                Query += $@" AND T0.""CardName"" = '{CardName}' ";
            }
            if (!string.IsNullOrEmpty(ECode))
            {
                Query += $@" AND T3.""eCode"" = '{ECode}' ";
            }
            if (!string.IsNullOrEmpty(Rate))
            {
                Query += $@" AND T1.""Rate"" = {Rate} ";
            }
            DataTable dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //TCS Return Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //TDS Return Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Generates Tax Deducted at Source (TDS) report for vendor/party payments.
        /// Includes section code, PAN, deduction rate, deducted amount, and challan references.
        /// Useful for quarterly TDS return filing and reconciliation.
        /// </summary>
        /// <param name="FromDate">Start date for TDS transactions (YYYY-MM-DD format)</param>
        /// <param name="ToDate">End date for TDS transactions (YYYY-MM-DD format)</param>
        /// <param name="BplID">Business Place filter</param>
        /// <returns>DataTable containing TDS Return details</returns>

        public DataTable TDS_Return(string? FromDate, string? ToDate, string? CompanyName, string? CardName, string? ECode, string? Rate)
        {
            // Handle dropdown default values
            if (ECode == "--Select ECode--") { ECode = ""; }
            if (Rate == "--Select Rate--") { Rate = ""; }
            if (CardName == "--Select Card Code--") { CardName = ""; }
            if (CompanyName == "--Select Company--") { CompanyName = ""; }
            string Query = @"
                SELECT '' as ""Serial Number in Challan"",
                       T0.""U_PAN"" as ""Deductee Ref. No."",
                       CASE WHEN T2.""Assessee"" = '1' THEN 'Company' ELSE 'Others' END AS ""Deductee Code"",
                       '' as ""Mode"",
                       T4.""TaxId0"" as ""PAN of the Deductee"",
                       T0.""CardName"" as ""Name of the Deductee"",
                       T3.""eCode"" as ""Section Code"",
                       '' as ""Date of Payment/Credit"",
                       T0.""DocTotal"" as ""Amount Paid/Credited"",
                       T1.""WTAmnt"" as ""TDS"",
                       0.00 AS ""Surcharge"",
                       0.00 AS ""Education Cess"",
                       T1.""WTAmnt"" as ""Total Tax Deducted"",
                       T1.""WTAmnt"" as ""Total Tax Deposited"",
                       T0.""DocDate"" as ""Date of Deduction"",
                       T1.""Rate"" as ""Rate at which Tax Deducted"",
                       T0.""DocNum"" as ""Voucher No."",
                       T0.""ObjType"" as ""TC"",
                       T0.""DocDate"" as ""Voucher Date"",
                       '' as ""Company No"",
                       T0.""U_GST"" AS ""Company GST"",
                       T2.""WTCode"",
                       T0.""CardCode"",
                       T0.""BPLId""
                FROM ""**DB**"".OPCH T0
                INNER JOIN ""**DB**"".PCH5 T1 ON T0.""DocEntry""= T1.""AbsEntry""
                LEFT JOIN ""**DB**"".OWHT T2 ON T1.""WTCode"" = T2.""WTCode""
                LEFT JOIN ""**DB**"".OSEC T3 ON T2.""Section"" = T3.""AbsId""
                LEFT JOIN (
                    SELECT C.""CardCode"", C.""TaxId0""
                    FROM ""**DB**"".CRD7 C
                    INNER JOIN (
                        SELECT ""CardCode"", MAX(""TaxId0"") AS ""TaxId0""
                        FROM ""**DB**"".CRD7
                        GROUP BY ""CardCode""
                    ) AS MaxEntry
                    ON C.""CardCode"" = MaxEntry.""CardCode"" AND C.""TaxId0"" = MaxEntry.""TaxId0""
                    GROUP BY C.""CardCode"", C.""TaxId0""
                ) T4 ON T0.""CardCode"" = T4.""CardCode""
                LEFT JOIN ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                WHERE T2.""WTCode"" LIKE 'TD%' "
            ;

            // Apply optional filters
            if (!string.IsNullOrEmpty(FromDate))
                Query += $@" AND T0.""DocDate"" >= '{FromDate}' ";
            if (!string.IsNullOrEmpty(ToDate))
                Query += $@" AND T0.""DocDate"" <= '{ToDate}' ";
            if (!string.IsNullOrEmpty(CompanyName))
                Query += $@" AND T0.""BPLName"" = '{CompanyName}' ";
            if (!string.IsNullOrEmpty(CardName))
                Query += $@" AND T0.""CardName"" = '{CardName}' ";
            if (!string.IsNullOrEmpty(ECode))
                Query += $@" AND T3.""eCode"" = '{ECode}' ";
            if (!string.IsNullOrEmpty(Rate))
                Query += $@" AND T1.""Rate"" = {Rate} ";

            // Add UNION part
            Query += @"
                    UNION
                    SELECT '' as ""Serial Number in Challan"",
                           T0.""U_PAN"" as ""Deductee Ref. No."",
                           CASE WHEN T2.""Assessee"" = '1' THEN 'Company' ELSE 'Others' END AS ""Deductee Code"",
                           '' as ""Mode"",
                           T4.""TaxId0"" as ""PAN of the Deductee"",
                           T0.""CardName"" as ""Name of the Deductee"",
                           T3.""eCode"" as ""Section Code"",
                           '' as ""Date of Payment/Credit"",
                           T0.""DocTotal"" as ""Amount Paid/Credited"",
                           T1.""WTAmnt"" as ""TDS"",
                           0.00 AS ""Surcharge"",
                           0.00 AS ""Education Cess"",
                           T1.""WTAmnt"" as ""Total Tax Deducted"",
                           T1.""WTAmnt"" as ""Total Tax Deposited"",
                           T0.""DocDate"" as ""Date of Deduction"",
                           T1.""Rate"" as ""Rate at which Tax Deducted"",
                           T0.""DocNum"" as ""Voucher No."",
                           T0.""ObjType"" as ""TC"",
                           T0.""DocDate"" as ""Voucher Date"",
                           '' as ""Company No"",
                           T0.""U_GST"" AS ""Company GST"",
                           T2.""WTCode"",
                           T0.""CardCode"",
                           T0.""BPLId""
                    FROM ""**DB**"".ODPO T0
                    INNER JOIN ""**DB**"".DPO5 T1 ON T0.""DocEntry""= T1.""AbsEntry""
                    LEFT JOIN ""**DB**"".OWHT T2 ON T1.""WTCode"" = T2.""WTCode""
                    LEFT JOIN ""**DB**"".OSEC T3 ON T2.""Section"" = T3.""AbsId""
                    LEFT JOIN (
                        SELECT C.""CardCode"", C.""TaxId0""
                        FROM ""**DB**"".CRD7 C
                        INNER JOIN (
                            SELECT ""CardCode"", MAX(""TaxId0"") AS ""TaxId0""
                            FROM ""**DB**"".CRD7
                            GROUP BY ""CardCode""
                        ) AS MaxEntry
                        ON C.""CardCode"" = MaxEntry.""CardCode"" AND C.""TaxId0"" = MaxEntry.""TaxId0""
                        GROUP BY C.""CardCode"", C.""TaxId0""
                    ) T4 ON T0.""CardCode"" = T4.""CardCode""
                    LEFT JOIN ""**DB**"".OCRD T5 ON T0.""CardCode"" = T5.""CardCode""
                    WHERE T2.""WTCode"" LIKE 'TD%' "
            ;

            // Apply same filters for UNION
            if (!string.IsNullOrEmpty(FromDate))
                Query += $@" AND T0.""DocDate"" >= '{FromDate}' ";
            if (!string.IsNullOrEmpty(ToDate))
                Query += $@" AND T0.""DocDate"" <= '{ToDate}' ";
            if (!string.IsNullOrEmpty(CompanyName))
                Query += $@" AND T0.""BPLName"" = '{CompanyName}' ";
            if (!string.IsNullOrEmpty(CardName))
                Query += $@" AND T0.""CardName"" = '{CardName}' ";
            if (!string.IsNullOrEmpty(ECode))
                Query += $@" AND T3.""eCode"" = '{ECode}' ";
            if (!string.IsNullOrEmpty(Rate))
                Query += $@" AND T1.""Rate"" = {Rate} ";

            DataTable dt = _connectionClass.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //TDS Return Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stock Summary Detail Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public DataTable Stock_Detail(ReportDowenlodEntity Entity)
        {
            if (Entity.ItmsGrpNam == "-- Please Select --") { Entity.ItmsGrpNam = ""; }
            //if(Entity.TC == "-- Please Select --") { Entity.TC = ""; }
            if (Entity.BuyerId == "-- Please Select --") { Entity.BuyerId = ""; }
            if (Entity.StyleId == "-- Please Select --") { Entity.StyleId = ""; }
            if (Entity.KeyNumber == "-- Please Select --") { Entity.KeyNumber = ""; }

            Query = $@"SELECT T.""ItemCode"",T.""Warehouse"",T1.""ItemName"" as ""Description"",
                       T1.""U_Process"" as ""Process"",
                       COALESCE(GRN.""ObjType"", GIN.""ObjType"", TRF.""ObjType"", GRPO.""ObjType"", DLV.""ObjType"") AS ""TC"",
                       COALESCE(GRN.""U_BuyerID"", GIN.""U_BuyerID"", TRF.""U_BuyerID"", GRPO.""U_BuyerID"", DLV.""U_BuyerID"") AS ""Buyer"",
                       COALESCE(GRN.""U_StyleID"", GIN.""U_StyleID"", TRF.""U_StyleID"", GRPO.""U_StyleID"", DLV.""U_StyleID"") AS ""Style"",
                       COALESCE(GRN.""U_KeyNumber"", GIN.""U_KeyNumber"", TRF.""U_KeyNumber"", GRPO.""U_KeyNumber"", DLV.""U_KeyNumber"") AS ""Key Number"",
                       T3.""ItmsGrpNam"", T1.""U_Width"" as ""Width"",
                       T1.""U_Accessory"" as ""Accessory"",
                       T1.""U_Type"" as ""Type"",
                       T1.""U_Size"" as ""Size"",
                       T1.""U_Colour"" as ""Colour"",
                       T1.""U_UNITS"" as ""Units"",
                       T1.""U_Fabric"" as ""Fabric"",
                       T1.""U_Print"" as ""Print"",
                       T1.""U_Quality"" as ""Quality"",
                       T1.""U_L_Size"" as ""U_L_Size"",
                       SUM(CASE WHEN T.""DocDate"" < '{Entity.Fromdate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) AS ""Opening Bal."",
                       SUM(CASE WHEN T.""DocDate"" BETWEEN '{Entity.Fromdate}' AND '{Entity.Todate}' THEN T.""InQty"" ELSE 0 END) AS ""Received"",
                       SUM(CASE WHEN T.""DocDate"" BETWEEN '{Entity.Fromdate}' AND '{Entity.Todate}' THEN T.""OutQty"" ELSE 0 END) AS ""Issued"",
                       SUM(CASE WHEN T.""DocDate"" < '{Entity.Fromdate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) + 
                       SUM(CASE WHEN T.""DocDate"" BETWEEN '{Entity.Fromdate}' AND '{Entity.Todate}' THEN T.""InQty"" - T.""OutQty"" ELSE 0 END) AS ""Closing Bal."",
                       T1.""InvntryUom"" as ""UOM"",
                       CASE WHEN T1.""EvalSystem"" = 'A' THEN 'Moving Average' else null end as ""Rate"",COALESCE(GRN.""Price"" * GRN.""Quantity"", GIN.""Price"" *  GIN.""Quantity"", 
                       TRF.""Price"" *  TRF.""Quantity"", GRPO.""Price"" * GRPO.""Quantity"", DLV.""Price"" * DLV.""Quantity"") AS ""Amount""--,T2.""AvgPrice"" as ""Amount""
                    FROM ""**DB**"".OINM T
                    LEFT JOIN ""**DB**"".OITM T1 ON T.""ItemCode"" = T1.""ItemCode""
                    LEFT JOIN ""**DB**"".IGN1 GRN ON  T.""CreatedBy"" = GRN.""DocEntry"" AND  T.""DocLineNum"" = GRN.""LineNum"" AND T.""TransType"" = 59
                    LEFT JOIN ""**DB**"".IGE1 GIN ON T.""CreatedBy"" = GIN.""DocEntry"" AND T.""DocLineNum"" = GIN.""LineNum"" AND T.""TransType"" = 60
                    LEFT JOIN ""**DB**"".WTR1 TRF ON T.""CreatedBy"" = TRF.""DocEntry"" AND T.""DocLineNum"" = TRF.""LineNum"" AND T.""TransType"" = 67
                    LEFT JOIN ""**DB**"".PDN1 GRPO ON T.""CreatedBy"" = GRPO.""DocEntry"" AND T.""DocLineNum"" = GRPO.""LineNum"" AND T.""TransType"" = 20
                    LEFT JOIN ""**DB**"".DLN1 DLV ON T.""CreatedBy"" = DLV.""DocEntry"" AND T.""DocLineNum"" = DLV.""LineNum"" AND T.""TransType"" = 15
                    LEFT JOIN ""**DB**"".OITB T3 ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""
                    WHERE 
                        T3.""ItmsGrpNam"" = '{Entity.ItmsGrpNam}'

                    AND ( GRN.""U_BuyerID"" = '{Entity.BuyerId}' OR GIN.""U_BuyerID"" = '{Entity.BuyerId}' OR TRF.""U_BuyerID"" = '[%3]' OR GRPO.""U_BuyerID"" = '{Entity.BuyerId}' OR DLV.""U_BuyerID"" = '{Entity.BuyerId}' )
                    AND ( GRN.""U_StyleID"" = '{Entity.StyleId}' OR GIN.""U_StyleID"" = '{Entity.StyleId}' OR TRF.""U_StyleID"" = '[%4]' OR GRPO.""U_StyleID"" = '{Entity.StyleId}' OR DLV.""U_StyleID"" = '{Entity.StyleId}' )
                    AND ( GRN.""U_KeyNumber"" = '{Entity.KeyNumber}' OR GIN.""U_KeyNumber"" = '{Entity.KeyNumber}' OR TRF.""U_KeyNumber"" = '{Entity.KeyNumber}' OR GRPO.""U_KeyNumber"" = '{Entity.KeyNumber}' OR DLV.""U_KeyNumber"" = '{Entity.KeyNumber}' )
    
                    GROUP BY T.""ItemCode"", T.""Warehouse"",T1.""ItemName"",T1.""InvntryUom"" ,T1.""U_Process"",T1.""U_Width"",T1.""U_Accessory"",
                    T1.""U_Type"",T1.""U_Size"",T1.""U_Colour"",T1.""U_UNITS"",T1.""U_Fabric"",T1.""U_Print"",T1.""U_Quality"",T1.""U_L_Size"",T1.""EvalSystem"",
                    GRN.""U_StyleID"", GIN.""U_StyleID"", TRF.""U_StyleID"", GRPO.""U_StyleID"", DLV.""U_StyleID"",GRN.""U_KeyNumber"", GIN.""U_KeyNumber"", TRF.""U_KeyNumber"", GRPO.""U_KeyNumber"", 
                    DLV.""U_KeyNumber"",GRN.""U_BuyerID"", GIN.""U_BuyerID"", TRF.""U_BuyerID"", GRPO.""U_BuyerID"", DLV.""U_BuyerID"",
                    GRN.""ObjType"", GIN.""ObjType"", TRF.""ObjType"", GRPO.""ObjType"", DLV.""ObjType"",
                    GRN.""Price"",GRN.""Quantity"", GIN.""Price"",GIN.""Quantity"", TRF.""Price"",TRF.""Quantity"", GRPO.""Price"", GRPO.""Quantity"", DLV.""Price"",DLV.""Quantity"", T3.""ItmsGrpNam""
                    ORDER BY T.""ItemCode""
            ";
            return _connectionClass.SapExecuteQryDataTable(Query);
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //Stock Summary Detail Report End 
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    }
}
