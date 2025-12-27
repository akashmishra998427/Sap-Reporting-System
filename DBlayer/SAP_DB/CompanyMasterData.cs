using System.Data;

namespace DBlayer.SAP
{
    public class CompanyMasterData
    {
        private readonly ConnectionClass _con;

        public CompanyMasterData(ConnectionClass con)
        {
            _con = con;
        }

        public DataTable BindCompanynamedata()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT * FROM ""**DB**"".""OBPL"" WHERE ""BPLFrName"" IS NOT NULL";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindPort()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT DISTINCT ""U_Port"" FROM ""**DB**"".OINV";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindAccount()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"select distinct ""OrgAccName"" from ""**DB**"".jdt1 where ""ShortName"" like '1205%'";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindSegments()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"select distinct ""U_Segments"" from ""**DB**"".OINV";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable UserSign()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"select distinct t0.""UserSign"" , t1.""U_NAME"" from ""**DB**"".ousr t1 inner join ""**DB**"".OPCH t0   on T0.""UserSign"" = t1.""USERID""";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable UserSignMis()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"
                                    SELECT
                                        distinct T0.""UserSign"",
                                        T1.""U_NAME"" 
                                    FROM ""**DB**"".ODRF T0
                                    LEFT JOIN ""**DB**"".OUSR t1 on t0.""UserSign"" = T1.""USERID"" "
                ;
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindDebitNoteCardName(string Action)
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = "";
                if (Action == "DebitNote")
                {
                    sapQuery = @" select distinct ""CardName"" from ""**DB**"".ORPC ";
                }
                if (Action == "CreditNote")
                {
                    sapQuery = @" select distinct ""CardName"" from ""**DB**"".ORIN ";
                }
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindUserName(string Action)
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT ""GroupName"" FROM ""**DB**"".OCRG";

                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindBalance_confirmationCardName()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"select Distinct ""CardName"" from ""**DB**"".OCRD";

                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindObjectType(string action)
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = "";
                string tablename = "";
                if (action == "Payment")
                {
                    tablename = "OPDF";
                }
                else if (action == "Document")
                {
                    tablename = "ODRF";
                }
                sapQuery = $@"SELECT DISTINCT ""ObjType"" FROM ""**DB**"".{tablename}";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable CardCodeAndGroupName(string Levels)
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT distinct t0.""AcctName"" as ""CardCode"" FROM **DB**.OACT t0 ";
                if (!string.IsNullOrEmpty(Levels) && Levels != "0")
                {
                    sapQuery += $"where T0.\"Levels\" = '{Levels}'";
                }

                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable CardCodeAndBplID(string Action)
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = "";

                if (Action == "GST Credit Note Report")
                {
                    sapQuery = @"SELECT DISTINCT ""CardName"" FROM ""**DB**"".ORIN";
                }
                else if (Action == "GST Debit Note Report")
                {
                    sapQuery = @"SELECT DISTINCT ""CardName"" FROM ""**DB**"".ORPC";
                }
                else if (Action == "GST Purchase Report")
                {
                    sapQuery = @"SELECT DISTINCT ""CardName"" FROM ""**DB**"".ORPC";
                }
                else if (Action == "GST Sales Report")
                {
                    sapQuery = @"SELECT DISTINCT ""CardName"" FROM ""**DB**"".OINV";
                }

                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetAccounts()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT DISTINCT ""AcctName"" FROM ""**DB**"".OACT";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindCardCode()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT DISTINCT ""CardName"" FROM ""**DB**"".OPCH
                                    UNION 
                                    SELECT DISTINCT ""CardName"" FROM ""**DB**"".ODPO;"
                ;
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindRate()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT DISTINCT ""Rate"" FROM ""**DB**"".PCH5
                                    UNION
                                    SELECT DISTINCT ""Rate"" FROM ""**DB**"".DPO5;"
                ;
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindECode()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"SELECT DISTINCT ""eCode"" FROM ""**DB**"".OSEC;";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindItemsGroupName()
        {
            DataTable dt = new DataTable();
            try
            {
                string sapQuery = @"select ""ItmsGrpNam"" from ""**DB**"".oitb";
                dt = _con.SapExecuteQryDataTable(sapQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindTC()
        {
            DataTable dt = new DataTable();
            try
            {
                string TCQuery = @"SELECT DISTINCT 
                          COALESCE(GRN.""ObjType"", GIN.""ObjType"", TRF.""ObjType"", GRPO.""ObjType"", DLV.""ObjType"") AS ""TC"" 
                      FROM ""**DB**"".OINM T 
                          LEFT JOIN ""**DB**"".OITM T1 ON T.""ItemCode"" = T1.""ItemCode"" 
                          LEFT JOIN ""**DB**"".IGN1 GRN ON T.""CreatedBy"" = GRN.""DocEntry"" 
                              AND T.""DocLineNum"" = GRN.""LineNum"" AND T.""TransType"" = 59 
                          LEFT JOIN ""**DB**"".IGE1 GIN ON T.""CreatedBy"" = GIN.""DocEntry"" 
                              AND T.""DocLineNum"" = GIN.""LineNum"" AND T.""TransType"" = 60 
                          LEFT JOIN ""**DB**"".WTR1 TRF ON T.""CreatedBy"" = TRF.""DocEntry"" 
                              AND T.""DocLineNum"" = TRF.""LineNum"" AND T.""TransType"" = 67 
                          LEFT JOIN ""**DB**"".PDN1 GRPO ON T.""CreatedBy"" = GRPO.""DocEntry"" 
                              AND T.""DocLineNum"" = GRPO.""LineNum"" AND T.""TransType"" = 20 
                          LEFT JOIN ""**DB**"".DLN1 DLV ON T.""CreatedBy"" = DLV.""DocEntry"" 
                              AND T.""DocLineNum"" = DLV.""LineNum"" AND T.""TransType"" = 15     
                          LEFT JOIN ""**DB**"".OITB T3 ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""
                      WHERE COALESCE(GRN.""ObjType"", GIN.""ObjType"", TRF.""ObjType"", GRPO.""ObjType"", DLV.""ObjType"") IS NOT NULL
                ";
                dt = _con.SapExecuteQryDataTable(TCQuery);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dt;
        }

        public DataTable BindBuyerID()
        {
            DataTable dt = new DataTable();
            try
            {
                string Query = @"
                    SELECT DISTINCT 
                        COALESCE(GRN.""U_BuyerID"", GIN.""U_BuyerID"", TRF.""U_BuyerID"", GRPO.""U_BuyerID"", DLV.""U_BuyerID"") AS ""Buyer"" 
                    FROM ""**DB**"".OINM T
                    LEFT JOIN ""**DB**"".OITM T1 
                        ON T.""ItemCode"" = T1.""ItemCode""
                    LEFT JOIN ""**DB**"".IGN1 GRN 
                        ON T.""CreatedBy"" = GRN.""DocEntry"" 
                        AND T.""DocLineNum"" = GRN.""LineNum"" 
                        AND T.""TransType"" = 59
                    LEFT JOIN ""**DB**"".IGE1 GIN 
                        ON T.""CreatedBy"" = GIN.""DocEntry"" 
                        AND T.""DocLineNum"" = GIN.""LineNum"" 
                        AND T.""TransType"" = 60
                    LEFT JOIN ""**DB**"".WTR1 TRF 
                        ON T.""CreatedBy"" = TRF.""DocEntry"" 
                        AND T.""DocLineNum"" = TRF.""LineNum"" 
                        AND T.""TransType"" = 67
                    LEFT JOIN ""**DB**"".PDN1 GRPO 
                        ON T.""CreatedBy"" = GRPO.""DocEntry"" 
                        AND T.""DocLineNum"" = GRPO.""LineNum"" 
                        AND T.""TransType"" = 20
                    LEFT JOIN ""**DB**"".DLN1 DLV 
                        ON T.""CreatedBy"" = DLV.""DocEntry"" 
                        AND T.""DocLineNum"" = DLV.""LineNum"" 
                        AND T.""TransType"" = 15
                    LEFT JOIN ""**DB**"".OITB T3 
                        ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""
                ";
                dt = _con.SapExecuteQryDataTable(Query);
            }
            catch (Exception Ex)
            {
                _con.ExceptionLogs(Ex.Message.ToString());
            }
            return dt;
        }

        public DataTable BindStyle(string BuyerID)
        {
            string Query = @$"SELECT  DISTINCT   COALESCE(GRN.""U_Style"", GIN.""U_Style"", TRF.""U_Style"", GRPO.""U_Style"", DLV.""U_Style"") AS ""Style"" from  ""**DB**"".OINM T
	                LEFT JOIN ""**DB**"".OITM T1 ON T.""ItemCode"" = T1.""ItemCode""
	                LEFT JOIN ""**DB**"".IGN1 GRN ON  T.""CreatedBy"" = GRN.""DocEntry"" AND  T.""DocLineNum"" = GRN.""LineNum"" AND T.""TransType"" = 59
	                LEFT JOIN ""**DB**"".IGE1 GIN ON T.""CreatedBy"" = GIN.""DocEntry"" AND T.""DocLineNum"" = GIN.""LineNum"" AND T.""TransType"" = 60
	                LEFT JOIN ""**DB**"".WTR1 TRF ON T.""CreatedBy"" = TRF.""DocEntry"" AND T.""DocLineNum"" = TRF.""LineNum"" AND T.""TransType"" = 67
	                LEFT JOIN ""**DB**"".PDN1 GRPO ON T.""CreatedBy"" = GRPO.""DocEntry"" AND T.""DocLineNum"" = GRPO.""LineNum"" AND T.""TransType"" = 20
	                LEFT JOIN ""**DB**"".DLN1 DLV ON T.""CreatedBy"" = DLV.""DocEntry"" AND T.""DocLineNum"" = DLV.""LineNum"" AND T.""TransType"" = 15
                    LEFT JOIN ""**DB**"".OITB T3 ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""
                 WHERE 
	                ( 
	                 GRN.""U_BuyerID"" = '{BuyerID}' 
	                 OR GIN.""U_BuyerID"" = '{BuyerID}' 
	                 OR TRF.""U_BuyerID"" = '{BuyerID}' 
	                 OR GRPO.""U_BuyerID"" ='{BuyerID}' 
	                 OR DLV.""U_BuyerID"" = '{BuyerID}' 
	                )
            ";
            return _con.SapExecuteQryDataTable(Query);
        }

        public DataTable BindKeyNumber(string StyleID)
        {
            string Query = @$"
                        SELECT  DISTINCT   COALESCE(GRN.""U_KeyNumber"", GIN.""U_KeyNumber"", TRF.""U_KeyNumber"", GRPO.""U_KeyNumber"", DLV.""U_KeyNumber"") AS ""KeyNumber"" from  ""**DB**"".OINM T
	                        LEFT JOIN ""**DB**"".OITM T1 ON T.""ItemCode"" = T1.""ItemCode""
	                        LEFT JOIN ""**DB**"".IGN1 GRN ON  T.""CreatedBy"" = GRN.""DocEntry"" AND  T.""DocLineNum"" = GRN.""LineNum"" AND T.""TransType"" = 59
	                        LEFT JOIN ""**DB**"".IGE1 GIN ON T.""CreatedBy"" = GIN.""DocEntry"" AND T.""DocLineNum"" = GIN.""LineNum"" AND T.""TransType"" = 60
	                        LEFT JOIN ""**DB**"".WTR1 TRF ON T.""CreatedBy"" = TRF.""DocEntry"" AND T.""DocLineNum"" = TRF.""LineNum"" AND T.""TransType"" = 67
	                        LEFT JOIN ""**DB**"".PDN1 GRPO ON T.""CreatedBy"" = GRPO.""DocEntry"" AND T.""DocLineNum"" = GRPO.""LineNum"" AND T.""TransType"" = 20
	                        LEFT JOIN ""**DB**"".DLN1 DLV ON T.""CreatedBy"" = DLV.""DocEntry"" AND T.""DocLineNum"" = DLV.""LineNum"" AND T.""TransType"" = 15
                            LEFT JOIN ""**DB**"".OITB T3 ON T1.""ItmsGrpCod"" = T3.""ItmsGrpCod""

                         WHERE 
                            ( 
                              GRN.""U_Style"" =      '{StyleID}' 
                                OR GIN.""U_Style"" = '{StyleID}' 
                                OR TRF.""U_Style"" = '{StyleID}' 
                                OR GRPO.""U_Style"" ='{StyleID}' 
                                OR DLV.""U_Style"" = '{StyleID}'
                            )
            ";
            return _con.SapExecuteQryDataTable(Query);
        }

        public DataTable BindGroupdName(string CardName)
        {
            string Query = $@"
                    SELECT DISTINCT 
                        T1.""GroupName"" AS ""ItmsGrpNam""
                    FROM **DB**.OCRD T0
                    LEFT JOIN **DB**.OCRG T1 ON T0.""GroupCode"" = T1.""GroupCode""
            ";

            if (!string.IsNullOrEmpty(CardName) && CardName != "0")
            {
                Query += $@" WHERE T0.""CardName"" = '{CardName}'";
            }

            Query += @" GROUP BY  T1.""GroupName""";

            return _con.SapExecuteQryDataTable(Query);
        }

        public DataTable BindCardName()
        {
            string Query = @"SELECT DISTINCT ""CardName"" FROM **DB**.OCRD ";
            return _con.SapExecuteQryDataTable(Query);
        }
    }
}
