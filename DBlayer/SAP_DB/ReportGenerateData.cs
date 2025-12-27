using System.Data;
using String = System.String;

namespace DBlayer
{
    public class ReportGenerateData
    {
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Class Constructor Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        private readonly ConnectionClass _con;
        public ReportGenerateData(ConnectionClass con)
        {
            _con = con;
        }
        string Query = string.Empty;
        string finalQuery = string.Empty;
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Class Constructor End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // TDSSummaryReportData Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable TDSSummaryReportData(string Fromdate, string Todate, string CompneyName)
        {
            Query = $@"WITH TempResult AS (
                     Select A.""Party Name"",A.""GST NO"",A.""AcctCode"",A.""AcctName"",A.""Section Code"",A.""Section"",SUM(A.""TaxbleAmnt"") ""Taxable Amount"",SUM(A.""WTAmount"") ""TDS"",A.""Rate"", A.""U_GSTIN""
                     FROM (
                             SELECT T0.""DocEntry"",T0.""DocNum"", T0.""DocDate"",'AP Invoice' AS ""Document"",T0.""CardCode"" AS ""Party Code"",T0.""CardName"" AS ""Party Name"", 
                                             (select distinct ""TaxId0"" from ""**DB**"".""CRD7"" where ""CardCode""=T0.""CardCode"" and ""AddrType""='S' and IFNULL(""TaxId0"",'') != '') AS ""PAN No"",
                                           (Select A.""BpGSTN"" from ""**DB**"".""PCH12"" A Where A.""DocEntry""=T0.""DocEntry"") ""GST NO"",
                                           T1.""AcctCode"",T8.""AcctName"",
                                             T6.""Descr"" AS ""Section"", T6.""Code"" AS ""Section Code"",CASE when T7.""Descr"" != 'Company' then 'Non Company' Else T7.""Descr"" end as ""Co - Non Co"",
                                T2.""TaxbleAmnt"", T2.""Rate"",case when T0.""CANCELED""='Y' then -T2.""WTAmnt"" else T2.""WTAmnt"" end as ""WTAmount"",
                                CASE WHEN (T0.""GSTTranTyp""='GA') THEN 'GST Tax Invoice' WHEN (T0.""GSTTranTyp""='GD') THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END AS ""Type"",T0.""Comments"" AS ""Naration"", T9.""U_GSTIN"" as ""U_GSTIN""
                             FROM ""**DB**"".""OPCH"" T0 
                                 INNER JOIN ""**DB**"".PCH1 T1 ON T0.""DocEntry"" = T1.""DocEntry"" 
                                             INNER JOIN ""**DB**"".""PCH5"" T2 ON T0.""DocEntry"" = T2.""AbsEntry"" 
                                             INNER JOIN ""**DB**"".""OCRD"" T3 ON T0.""CardCode"" = T3.""CardCode"" 
                                             INNER JOIN ""**DB**"".""OWHT"" T5 ON T2.""WTCode"" = T5.""WTCode"" 
                                             INNER JOIN ""**DB**"".""OSEC"" T6 ON T5.""Section"" = T6.""AbsId""
                                             INNER JOIN ""**DB**"".""ONOA"" T7 ON T5.""Assessee"" = T7.""AbsId""
                                             LEFT JOIN ""**DB**"".""OACT"" T8 On T8.""AcctCode""=T1.""AcctCode""  
                                             LEFT JOIN ""**DB**"".""OBPL"" T9 ON T0.""BPLName"" = T9.""BPLName""					   
                             WHERE T1.""WtLiable"" = 'Y'  AND T0.""DocDate"" >='{Fromdate}'  and T0.""DocDate"" <= '{Todate}' and T0.""BPLName"" = '{CompneyName}' AND T0.""WTSum"" <> 0 
                             GROUP BY T0.""DocEntry"",T0.""DocNum"", T0.""DocDate"",T0.""CardCode"", T0.""CardName"",T6.""Descr"",T6.""Code"",T7.""Descr"",T0.""DocTotal"",T2.""Rate"",T2.""WTAmnt"",T2.""TaxbleAmnt"",
                                             T0.""CANCELED"",T0.""GSTTranTyp"",T0.""Comments"",T1.""AcctCode"",T8.""AcctName"", T9.""U_GSTIN""
                             UNION ALL
                             SELECT T0.""DocEntry"",T0.""DocNum"", T0.""DocDate"",'Advance Payment' AS ""Document"",T0.""CardCode"" AS ""Party Code"", T0.""CardName"" AS ""Party Name"", 
                                             (select distinct ""TaxId0"" from ""**DB**"".""CRD7"" where ""CardCode""=T0.""CardCode"" and ""AddrType""='S' and IFNULL(""TaxId0"",'') != '') AS ""PAN No"", 
                                           (Select A.""BpGSTN"" from ""**DB**"".""DPO12"" A Where A.""DocEntry""=T0.""DocEntry"") ""GST NO"",
                                           T1.""AcctCode"",T8.""AcctName"",
                                             T6.""Descr"" AS ""Section"",T6.""Code"" AS ""Section Code"",CASE when T7.""Descr"" != 'Company' then 'Non Company' Else T7.""Descr"" end AS ""Co - Non Co"",
                                T2.""TaxbleAmnt"", T2.""Rate"", (T2.""WTAmnt""*(-1)) AS ""WTAmount"",
                                CASE WHEN (T0.""GSTTranTyp""='GA') THEN 'GST Tax Invoice' WHEN (T0.""GSTTranTyp""='GD') THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END AS ""Type"",T0.""JrnlMemo"" AS ""Naration"", T9.""U_GSTIN"" as ""U_GSTIN""
                             FROM ""**DB**"".""ODPO"" T0  
                                             INNER JOIN ""**DB**"".""DPO1"" T1 ON T0.""DocEntry"" = T1.""DocEntry"" 
                                             INNER JOIN ""**DB**"".""DPO5"" T2 ON T0.""DocEntry"" = T2.""AbsEntry""
                                             INNER JOIN ""**DB**"".""OCRD"" T3 ON T0.""CardCode"" = T3.""CardCode"" 
                                             INNER JOIN ""**DB**"".""OWHT"" T5 ON T2.""WTCode"" = T5.""WTCode""
                                             INNER JOIN ""**DB**"".""OSEC"" T6 ON T5.""Section"" = T6.""AbsId"" 
                                             LEFT  JOIN ""**DB**"".""ONOA"" T7 ON T5.""Assessee"" = T7.""AbsId"" 
                                             LEFT JOIN ""**DB**"".""OACT"" T8 On T8.""AcctCode""=T1.""AcctCode""
					                         LEFT JOIN ""**DB**"".""OBPL"" T9 ON T0.""BPLName"" = T9.""BPLName""
                             WHERE T1.""WtLiable"" = 'Y' AND T0.""DocDate"" >='{Fromdate}'  and T0.""DocDate"" <='{Todate}' and T0.""BPLName"" = '{CompneyName}' AND T0.""WTSum""<> 0 
                             GROUP BY T0.""DocEntry"",T0.""DocNum"", T0.""DocDate"", T0.""CardCode"",T0.""CardName"" ,T6.""Descr"",T6.""Code"" ,T7.""Descr"",T0.""DocTotal"",T2.""TaxbleAmnt"",
                                             T2.""Rate"",T2.""WTAmnt"",T0.""GSTTranTyp"",T0.""JrnlMemo"",T1.""AcctCode"",T8.""AcctName"", T9.""U_GSTIN""
                      )A
                     GROUP BY A.""Party Name"",A.""GST NO"",A.""AcctCode"",A.""AcctName"",A.""Section Code"",A.""Section"",A.""Rate"", A.""U_GSTIN""
                     ORDER BY A.""Party Name"",A.""GST NO"",A.""AcctCode"" )
                        SELECT ""Party Name"",""GST NO"",SUM(CASE WHEN ""AcctName"" LIKE '%FABRICATION%' THEN ""Taxable Amount"" ELSE 0 END) as ""FABRICATIONAmt""
                             ,SUM(CASE WHEN ""AcctName"" LIKE '%EMBROIDERY%' THEN ""Taxable Amount"" else 0 END) AS ""EMBROIDERYAmt""
                             ,SUM(CASE WHEN ""AcctName"" LIKE '%PRINTING%' THEN ""Taxable Amount"" else 0 END) AS ""PRINTINGAmt""
                             ,SUM(CASE WHEN ""AcctName"" NOT LIKE '%FABRICATION%' and ""AcctName"" NOT LIKE '%EMBROIDERY%' and ""AcctName"" NOT LIKE '%PRINTING%' THEN ""Taxable Amount"" else 0 END) AS ""OtherAmt""
                             ,SUM(""TDS"") ""TDS"",
                             SUM(""Taxable Amount"") - sum(""TDS"") ""Total"",
                            ""U_GSTIN""
                            FROM TempResult
                         GROUP BY ""Party Name"",""GST NO"", ""U_GSTIN""
            ";

            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // TDSSummaryReportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // TDSRegisterreportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable TDSRegisterreportData(string Companyname, string Fromdate, string Todate)
        {
            string sapQuery = @" WITH TempResult AS (
                                SELECT OPCH.""BPLName"",T6.""SlpName"",
                                'AP Invoice' ""ItemService"", 
                                OPCH.""TransId"",
                                OPCH.""CardCode"",
                                OPCH.""CardName"",
                                replace(OPCH.""Address"",char(13),' ') As ""Address"",
                                (SELECT V1.""Name"" FROM ""**DB**"".""PCH12"" V0 
                                        INNER JOIN ""**DB**"".""OCST"" V1 ON V1.""Code""=V0.""StateB"" 
                                        AND V1.""Country""=V0.""CountryB"" 
                                        WHERE V0.""DocEntry""=""**DB**"".""OPCH"".""DocEntry"") AS ""State"",    
                                    (SELECT V0.""CityB"" FROM ""**DB**"".""PCH12"" V0  
                                        WHERE V0.""DocEntry""=""**DB**"".""OPCH"".""DocEntry"") AS ""City"",
                                    (Select MAX(""TaxId0"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" = ""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""PANNo"",
                                    (Select MAX(""TaxId11"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" = ""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""TINNo"",
                                    (Select MAX(""TaxId3"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                                    (Select MAX(""TaxId1"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" = ""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""CSTNo"",                   
                                        T1.""GSTRegnNo"" AS ""GST Number"",
                                        (CASE 
                                            WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' 
                                            WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' 
                                            WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
                                            WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' 
                                            WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
                                            WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                                        ""**DB**"".""OPCH"".""DocDate""  ""DocDate"",
                                        ""**DB**"".""OPCH"".""DocEntry"", 
                                        ""**DB**"".""NNM1"".""SeriesName"",
                                        (CASE 
                                            WHEN ""**DB**"".""OPCH"".""GSTTranTyp""='GA' THEN 'GST Tax Invoice' 
                                            WHEN ""**DB**"".""OPCH"".""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                                            ""**DB**"".""OPCH"".""DocNum"" ,'PU'||' '||""**DB**"".""OPCH"".""DocNum"" AS ""Document"",
                                            ""**DB**"".""OPCH"".""NumAtCard"" as ""CustRefNo"",
                                            ""**DB**"".""OPCH"".""U_EInvoice"", 
                                            ""**DB**"".""OPCH"".""U_UNE_REF_NO"" ""Bill No"",
                                            ""**DB**"".""OPCH"".""U_UNE_REF_DATE"" ""Bill Date"",
                                            ""**DB**"".""OPCH"".""U_ErpDocNo"" ""GRN NO"",
                                            T2.""U_Purchase_Type"",
                                            ""**DB**"".""OPCH"".""DocTotal"",
                                        (SELECT ""TransCat"" FROM 
                                            (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                                                row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                                            FROM  ""**DB**"".""PCH12"" WHERE  ""**DB**"".""PCH12"".""DocEntry"" =""**DB**"".""OPCH"".""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                                        (SELECT ""FormNo"" FROM 
                                            (SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                                                row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                                            FROM  ""**DB**"".""PCH12"" WHERE  ""**DB**"".""PCH12"".""DocEntry"" =""**DB**"".""OPCH"".""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                                            ""**DB**"".""OPCH"".""RoundDif"",                      
                                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".""PCH3"" 
                                            Where ""**DB**"".""PCH3"".""DocEntry"" = ""**DB**"".""OPCH"".""DocEntry"") as ""FreightBaseSum"",
                                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".""PCH4"" T1 
                                            Where T1.""DocEntry"" = ""**DB**"".""OPCH"".""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                                            ""**DB**"".""OPCH"".""Project"",
                                        (Select ""Location"" FROM ""**DB**"".""OLCT"" T1 Where ""**DB**"".""PCH1"".""LocCode""=T1.""Code"" ) ""Loc Name"",               
                                        (Select Max(P1.""Rate"") FROM ""**DB**"".""PCH5"" P1 Where P1.""AbsEntry""=""**DB**"".""OPCH"".""DocEntry"") ""TDS Rate"",""**DB**"".""OPCH"".""WTSum"" ""TDSSum"",
                                            ""**DB**"".""PCH1"".""ItemCode"",
                                            ""**DB**"".""PCH1"".""Dscription"",
                                            T3.""ItmsGrpNam"",
                                        (CASE 
                                            WHEN 
                                                IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE 
                                                IFNULL(""**DB**"".""PCH1"".""Quantity"",0) END) ""Quantity"",
                                                T2.""SalUnitMsr"",
                                                ""**DB**"".""PCH1"".""Price"",
                                        ((CASE 
                                            WHEN 
                                                IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE 
                                                IFNULL(""**DB**"".""PCH1"".""Quantity"",0) END) * 
                                                IFNULL(""**DB**"".""PCH1"".""Price"",0)) AS ""BasicPrice"",
                                                ""**DB**"".""OPCH"".""DiscPrcnt"" AS ""Discount Per"",
                                                ""**DB**"".""OPCH"".""DiscSum"" AS ""Disc Amount"",
                                        (Select OCHP.""ChapterID"" FROM ""**DB**"".""OITM"" 
                                            Inner join ""**DB**"".""OCHP"" On ""**DB**"".""OCHP"".""AbsEntry""=""**DB**"".""OITM"".""ChapterID"" 
                                            Where ""**DB**"".""OITM"".""ItemCode"" = ""**DB**"".""PCH1"".""ItemCode"") ""ChapterID"",
                                        (Select OSAC.""ServCode"" FROM ""**DB**"".""OSAC"" 
                                            Where ""**DB**"".""OSAC"".""AbsEntry""=""**DB**"".""PCH1"".""SacEntry"") ""SacCode"",
                                        (CASE 
                                            WHEN T2.""GstTaxCtg""='R' THEN 'Regular' 
                                            WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' 
                                            WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                                            ""**DB**"".""PCH1"".""AcctCode"",T7.""AcctName"", 
                                            SUM(IFNULL(""**DB**"".""PCH1"".""LineTotal"",0)) AS ""Taxable Amount"",
                                        (select MAX(T1.""StcCode"") FROM ""**DB**"".""PCH4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""PCH1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""PCH1"".""LineNum"") AS ""Tax Code"",
                                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".""PCH4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""PCH1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""PCH1"".""LineNum"") AS ""Tax Amount"",
                                        (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".""PCH4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""PCH1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""PCH1"".""LineNum"")""RCM"",
                                        (Select T1.""Rate"" FROM ""**DB**"".""PCH5"" T1 
                                            Where T1.""AbsEntry""=""**DB**"".""PCH1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""PCH1"".""LineNum"" ) ""TDS Rate"",
                                        (Select T1.""WTAmnt"" FROM ""**DB**"".""PCH5"" T1 
                                            Where T1.""AbsEntry""=""**DB**"".""PCH1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""PCH1"".""LineNum"" ) ""TDS Rate"",
                                        IFNULL(
                                               (SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                                       ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else 
                                                        Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then 
                                                        SUM(PCH4.""RvsChrgTax"") Else 
                                                        Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' Then  
                                                        SUM(PCH4.""TaxSum"") Else 
                                                        Sum(PCH4.""TaxSumFrgn"") End) END 
                                                FROM ""**DB**"".""PCH4"" 
                                                    WHERE ""**DB**"".""PCH4"".""DocEntry"" = ""**DB**"".""PCH1"".""DocEntry"" 
                                                        AND ""**DB**"".""PCH4"".""staType""='-100' 
                                                        AND ""**DB**"".""PCH4"".""LineNum""=""**DB**"".""PCH1"".""LineNum"" 
                                                        AND ""**DB**"".""PCH4"".""RelateType"" = 1),0) AS CGSTAMNT, 
                                        IFNULL(
                                               (SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                                       ((Case When OPCH.""DocCur"" = 'INR' Then  
                                                        SUM(PCH4.""TaxSum"") Else 
                                                        Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then 
                                                        SUM(PCH4.""RvsChrgTax"") Else 
                                                        Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' Then  
                                                        SUM(PCH4.""TaxSum"") Else 
                                                        Sum(PCH4.""TaxSumFrgn"") End) END 
                                                FROM ""**DB**"".""PCH4"" 
                                                    WHERE ""**DB**"".""PCH4"".""DocEntry"" = ""**DB**"".""PCH1"".""DocEntry"" 
                                                    AND ""**DB**"".""PCH4"".""staType"" in ( '-110','-150' ) 
                                                    AND ""**DB**"".""PCH4"".""LineNum""=""**DB**"".""PCH1"".""LineNum""  
                                                    AND ""**DB**"".""PCH4"".""RelateType"" = 1),0) AS SGSTAMNT , 
                                       IFNULL(
                                              (SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                                      ((Case When OPCH.""DocCur"" = 'INR' Then  
                                                       SUM(PCH4.""TaxSum"") Else 
                                                       Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then 
                                                       SUM(PCH4.""RvsChrgTax"") Else 
                                                       Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' Then  
                                                       SUM(PCH4.""TaxSum"") Else 
                                                       Sum(PCH4.""TaxSumFrgn"") End) END 
                                               FROM ""**DB**"".""PCH4"" 
                                                    WHERE ""**DB**"".""PCH4"".""DocEntry"" = ""**DB**"".""PCH1"".""DocEntry"" 
                                                        AND ""**DB**"".""PCH4"".""staType"" = '-120'
                                                        AND ""**DB**"".""PCH4"".""LineNum""=""**DB**"".""PCH1"".""LineNum"" 
                                                        AND ""**DB**"".""PCH4"".""RelateType"" = 1),0) AS IGSTAMNT,
                                                        ""**DB**"".""OPCH"".""CreateDate"" AS ""Create Date"",
                                                        T4.""U_NAME"" AS ""User Name""
                                FROM ""**DB**"".""OPCH""  
                                        INNER JOIN ""**DB**"".""PCH1"" ON ""**DB**"".""PCH1"".""DocEntry"" =""**DB**"".""OPCH"".""DocEntry""                   
                                        LEFT OUTER join ""**DB**"".""NNM1"" on ""**DB**"".""NNM1"".""Series"" =""**DB**"".""OPCH"".""Series"" 
                                        LEFT OUTER JOIN ""**DB**"".""OITM"" T2 ON T2.""ItemCode""=""**DB**"".""PCH1"".""ItemCode""
                                        LEFT OUTER JOIN ""**DB**"".""OITB"" T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
                                        LEFT OUTER JOIN ""**DB**"".""CRD1"" T1 ON T1.""CardCode""=""**DB**"".""OPCH"".""CardCode"" 
                                        AND T1.""Address""=""**DB**"".""OPCH"".""PayToCode"" AND T1.""AdresType""='B'
                                        LEFT OUTER JOIN ""**DB**"".""OUSR"" T4  ON T4.""USERID""=""**DB**"".""OPCH"".""UserSign2""
                                        LEFT OUTER JOIN ""**DB**"".""OWHS"" T5 ON T5.""WhsCode""=""**DB**"".""PCH1"".""WhsCode""
                                        LEFT OUTER JOIN ""**DB**"".""OSLP"" T6 ON ""**DB**"".""OPCH"".""SlpCode"" = T6.""SlpCode""
                                        LEFT JOIN ""**DB**"".""OACT"" T7 On T7.""AcctCode""=""**DB**"".""PCH1"".""AcctCode"" 
                                        WHERE ""**DB**"".""OPCH"".""DocDate"" >= TO_DATE('{0}') 
                                        AND  ""**DB**"".""OPCH"".""DocDate"" <=TO_DATE('{1}')  AND
                                        ""**DB**"".""OPCH"".""CANCELED"" ='N'
                                        AND ""**DB**"".""OPCH"".""BPLName""= '{2}' 
                                        GROUP BY 
                                            ""**DB**"".""OPCH"".""TransId"",
                                            ""**DB**"".""OPCH"".""CardCode"",
                                            ""**DB**"".""OPCH"".""CardName"",
                                            ""**DB**"".""OPCH"".""Address"",
                                            ""**DB**"".""OPCH"".""DocDate"",
                                            ""**DB**"".""OPCH"".""DocEntry"",
                                            ""**DB**"".""OPCH"".""ObjType"",
                                            ""**DB**"".""NNM1"".""SeriesName"",
                                            ""**DB**"".""OPCH"".""DocNum"",
                                            ""**DB**"".""OPCH"".""NumAtCard"",
                                            ""**DB**"".""OPCH"".""DiscPrcnt"",
                                            ""**DB**"".""OPCH"".""DiscSum"",
                                            ""**DB**"".""OPCH"".""DocTotal"",
                                            ""**DB**"".""OPCH"".""RoundDif"",
                                            ""**DB**"".""OPCH"".""Project"",
                                            ""**DB**"".""PCH1"".""LocCode"",
                                            ""**DB**"".""OPCH"".""WTSum"",
                                            ""**DB**"".""PCH1"".""ItemCode"",
                                            ""**DB**"".""PCH1"".""Dscription"",
                                            ""**DB**"".""PCH1"".""Quantity"",
                                            ""**DB**"".""PCH1"".""LineTotal"",
                                            ""**DB**"".""PCH1"".""AcctCode"",
                                            ""**DB**"".""PCH1"".""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",
                                            ""**DB**"".""PCH1"".""Price"",
                                            ""**DB**"".""PCH1"".""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                                            ""**DB**"".""OPCH"".""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",
                                            ""**DB**"".""OPCH"".""CreateDate"",
                                            ""**DB**"".""OPCH"".""DocCur"",
                                            ""**DB**"".""PCH1"".""DocEntry"",T5.""DropShip"",
                                            ""**DB**"".""OPCH"".""BPLName"",T6.""SlpName"",
                                            ""**DB**"".""PCH1"".""OcrCode"",
                                            ""**DB**"".""PCH1"".""OcrCode2"",
                                            ""**DB**"".""PCH1"".""OcrCode3"",
                                            ""**DB**"".""PCH1"".""OcrCode4"",
                                            ""**DB**"".""OPCH"".""U_EInvoice"", 
                                            ""**DB**"".""OPCH"".""U_UNE_REF_NO"" ,
                                            ""**DB**"".""OPCH"".""U_UNE_REF_DATE"",
                                            ""**DB**"".""OPCH"".""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",
                                            ""**DB**"".""PCH1"".""SacEntry""
                        Union All
                                SELECT ORPC.""BPLName"",T6.""SlpName"",
                                        'AP Credit Memo' ""ItemService"",
                                        ORPC.""TransId"",
                                        ORPC.""CardCode"",
                                        ORPC.""CardName"",
                                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                                        (SELECT V1.""Name"" FROM ""**DB**"".""RPC12"" V0 
                                                INNER JOIN ""**DB**"".""OCST"" V1 ON V1.""Code""=V0.""StateB"" 
                                                AND V1.""Country""=V0.""CountryB"" 
                                                WHERE V0.""DocEntry""=""**DB**"".""ORPC"".""DocEntry"") AS ""State"",    
                                        (SELECT V0.""CityB"" FROM ""**DB**"".""RPC12"" V0  
                                                WHERE V0.""DocEntry""=""**DB**"".""ORPC"".""DocEntry"") AS ""City"",
                                        (Select MAX(""TaxId0"") From ""**DB**"".""CRD7"" 
                                                Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""ORPC"".""CardCode"" 
                                                AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""PANNo"",
                                        (Select MAX(""TaxId11"") From ""**DB**"".""CRD7"" 
                                                Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""ORPC"".""CardCode"" 
                                                AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""TINNo"",
                                        (Select MAX(""TaxId3"") From ""**DB**"".""CRD7"" 
                                                Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""ORPC"".""CardCode"" 
                                                AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                                        (Select MAX(""TaxId1"") From ""**DB**"".""CRD7"" 
                                                Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""ORPC"".""CardCode"" 
                                                AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""CSTNo"",                   
                                                T1.""GSTRegnNo"" AS ""GST Number"",
                                        (CASE 
                                            WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' 
                                            WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' 
                                            WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
                                            WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' 
                                            WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
                                            WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                                        ""**DB**"".""ORPC"".""DocDate"" ""DocDate"",
                                        ""**DB**"".""ORPC"".""DocEntry"", 
                                        ""**DB**"".""NNM1"".""SeriesName"",
                                        (CASE 
                                            WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice'
                                            WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                                            ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                                            ORPC.""NumAtCard"" as ""CustRefNo"",
                                            ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                                            ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",
                                            -ORPC.""DocTotal"",
                                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                                            row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                                         FROM  ""**DB**"".""RPC12"" WHERE  ""**DB**"".""RPC12"".""DocEntry"" =""**DB**"".""ORPC"".""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                                        (SELECT ""FormNo"" FROM 
                                            (SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                                                row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                                            FROM  ""**DB**"".""RPC12"" WHERE  ""**DB**"".""RPC12"".""DocEntry"" =""**DB**"".""ORPC"".""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                                            -""**DB**"".""ORPC"".""RoundDif"",                      
                                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".""RPC3"" 
                                            Where ""**DB**"".""RPC3"".""DocEntry"" = ""**DB**"".""ORPC"".""DocEntry"") as ""FreightBaseSum"",
                                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".""RPC4"" T1 
                                            Where T1.""DocEntry"" = ""**DB**"".""ORPC"".""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                                            ""**DB**"".""ORPC"".""Project"",
                                        (Select ""Location"" FROM ""**DB**"".""OLCT"" T1 
                                            Where ""**DB**"".""RPC1"".""LocCode""=T1.""Code"" ) ""Loc Name"",               
                                        (Select Max(P1.""Rate"") from ""**DB**"".""RPC5"" P1 
                                            Where P1.""AbsEntry""=""**DB**"".""ORPC"".""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                                            ""**DB**"".""RPC1"".""ItemCode"",
                                            ""**DB**"".""RPC1"".""Dscription"",
                                            T3.""ItmsGrpNam"",
                                        -(CASE 
                                            WHEN 
                                                IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                                                T2.""SalUnitMsr"",
                                                -""**DB**"".""RPC1"".""Price"",
                                        -((CASE 
                                            WHEN 
                                                IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE 
                                                IFNULL(""**DB**"".""RPC1"".""Quantity"",0) END)* 
                                                IFNULL(""**DB**"".""RPC1"".""Price"",0)) AS ""BasicPrice"",
                                                -""**DB**"".""ORPC"".""DiscPrcnt"" AS ""Discount Per"",
                                                -""**DB**"".""ORPC"".""DiscSum"" AS ""Disc Amount"",
                                        (Select OCHP.""ChapterID"" from ""**DB**"".""OITM"" 
                                            Inner join ""**DB**"".""OCHP"" On ""**DB**"".""OCHP"".""AbsEntry""=""**DB**"".""OITM"".""ChapterID"" 
                                            Where ""**DB**"".""OITM"".""ItemCode"" = ""**DB**"".""RPC1"".""ItemCode"") ""ChapterID"",
                                        (Select OSAC.""ServCode"" from ""**DB**"".""OSAC"" 
                                            Where ""**DB**"".""OSAC"".""AbsEntry""=""**DB**"".""RPC1"".""SacEntry"") ""SacCode"",
                                        (CASE 
                                            WHEN T2.""GstTaxCtg""='R' THEN 'Regular' 
                                            WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' 
                                            WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                                            ""**DB**"".""RPC1"".""AcctCode"",T7.""AcctName"", 
                                           -SUM(IFNULL(""**DB**"".""RPC1"".""LineTotal"",0)) AS ""Taxable Amount"",
                                        (select MAX(T1.""StcCode"") FROM ""**DB**"".""RPC4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""RPC1"".""DocEntry"" AND T1.""LineNum""=""**DB**"".""RPC1"".""LineNum"") AS ""Tax Code"",
                                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".""RPC4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""RPC1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""RPC1"".""LineNum"") AS ""Tax Amount"",
                                        (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".""RPC4"" T1 
                                            Where T1.""DocEntry""=""**DB**"".""RPC1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""RPC1"".""LineNum"")""RCM"",
                                        (Select T1.""Rate"" FROM ""**DB**"".""RPC5"" T1 
                                            Where T1.""AbsEntry""=""**DB**"".""RPC1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""RPC1"".""LineNum"" ) ""TDS Rate"",
                                        -(Select T1.""WTAmnt"" FROM ""**DB**"".""RPC5"" T1 
                                            Where T1.""AbsEntry""=""**DB**"".""RPC1"".""DocEntry"" 
                                            AND T1.""LineNum""=""**DB**"".""RPC1"".""LineNum"" ) ""TDS Rate"",
                                        -IFNULL((SELECT 
                                                CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                                ((Case 
                                                    When ORPC.""DocCur"" = 'INR' Then  
                                                    SUM(RPC4.""TaxSum"") Else 
                                                    Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then 
                                                    SUM(RPC4.""RvsChrgTax"") Else 
                                                    Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' Then  
                                                    SUM(RPC4.""TaxSum"") Else 
                                                    Sum(RPC4.""TaxSumFrgn"") End) END 
                                                FROM ""**DB**"".""RPC4"" 
                                                    WHERE ""**DB**"".""RPC4"".""DocEntry"" = ""**DB**"".""RPC1"".""DocEntry"" 
                                                    AND ""**DB**"".""RPC4"".""staType""='-100' 
                                                    AND ""**DB**"".""RPC4"".""LineNum""=""**DB**"".""RPC1"".""LineNum"" 
                                                    AND ""**DB**"".""RPC4"".""RelateType"" = 1),0) AS CGSTAMNT , 
                                      -IFNULL((SELECT 
                                                CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                                   ((Case 
                                                        When ORPC.""DocCur"" = 'INR' Then  
                                                        SUM(RPC4.""TaxSum"") Else 
                                                        Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then 
                                                        SUM(RPC4.""RvsChrgTax"") Else 
                                                        Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' Then  
                                                        SUM(RPC4.""TaxSum"") Else 
                                                        Sum(RPC4.""TaxSumFrgn"") End) END 
                                             FROM ""**DB**"".""RPC4"" 
                                                 WHERE ""**DB**"".""RPC4"".""DocEntry"" = ""**DB**"".""RPC1"".""DocEntry"" 
                                                 AND ""**DB**"".""RPC4"".""staType"" in ( '-110','-150' ) 
                                                 AND ""**DB**"".""RPC4"".""LineNum""=""**DB**"".""RPC1"".""LineNum"" AND 
                                                 ""**DB**"".""RPC4"".""RelateType"" = 1),0) AS SGSTAMNT , 
                                    -IFNULL((SELECT 
                                            CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                                ((Case 
                                                    When ORPC.""DocCur"" = 'INR' Then  
                                                    SUM(RPC4.""TaxSum"") Else 
                                                    Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then 
                                                    SUM(RPC4.""RvsChrgTax"") Else 
                                                    Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' Then  
                                                    SUM(RPC4.""TaxSum"") Else 
                                                    Sum(RPC4.""TaxSumFrgn"") End) END 
                                            FROM ""**DB**"".""RPC4"" 
                                            WHERE ""**DB**"".""RPC4"".""DocEntry"" = ""**DB**"".""RPC1"".""DocEntry"" 
                                            AND ""**DB**"".""RPC4"".""staType"" = '-120'
                                            AND ""**DB**"".""RPC4"".""LineNum""=""**DB**"".""RPC1"".""LineNum"" 
                                            AND ""**DB**"".""RPC4"".""RelateType"" = 1),0) AS IGSTAMNT,
                                            ""**DB**"".""ORPC"".""CreateDate"" AS ""Create Date"",
                                            T4.""U_NAME"" AS ""User Name"" 
                                FROM ""**DB**"".""ORPC""  
                                     INNER JOIN ""**DB**"".""RPC1"" ON ""**DB**"".""RPC1"".""DocEntry"" =""**DB**"".""ORPC"".""DocEntry""                   
                                     LEFT OUTER join ""**DB**"".""NNM1"" on ""**DB**"".""NNM1"".""Series"" =""**DB**"".""ORPC"".""Series""
                                     LEFT OUTER JOIN ""**DB**"".""OITM"" T2 ON T2.""ItemCode""=""**DB**"".""RPC1"".""ItemCode""
                                     LEFT OUTER JOIN ""**DB**"".""OITB"" T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
                                     LEFT OUTER JOIN ""**DB**"".""CRD1"" T1 ON T1.""CardCode""=""**DB**"".""ORPC"".""CardCode"" 
                                     AND T1.""Address""=""**DB**"".""ORPC"".""PayToCode"" 
                                     AND T1.""AdresType""='B'
                                     LEFT OUTER JOIN ""**DB**"".""OUSR"" T4  ON T4.""USERID""=""**DB**"".""ORPC"".""UserSign2""
                                     LEFT OUTER JOIN ""**DB**"".""OWHS"" T5 ON T5.""WhsCode""=""**DB**"".""RPC1"".""WhsCode""
                                     LEFT OUTER JOIN ""**DB**"".""OSLP"" T6 ON ""**DB**"".""ORPC"".""SlpCode"" = T6.""SlpCode""
                                     LEFT JOIN ""**DB**"".""OACT"" T7 On T7.""AcctCode""=""**DB**"".""RPC1"".""AcctCode"" 
                                WHERE ""**DB**"".""ORPC"".""DocDate"" >= TO_DATE('{0}')
                                AND ""**DB**"".""ORPC"".""DocDate"" <=TO_DATE('{1}') and 
                                ""**DB**"".""ORPC"".""CANCELED""='N' 
                                And ""**DB**"".""ORPC"".""BPLName""= '{2}'
                                GROUP BY       
                                    ""**DB**"".""ORPC"".""TransId"",
                                    ""**DB**"".""ORPC"".""CardCode"",
                                    ""**DB**"".""ORPC"".""CardName"",
                                    ""**DB**"".""ORPC"".""Address"",
                                    ""**DB**"".""ORPC"".""DocDate"",
                                    ""**DB**"".""ORPC"".""DocEntry"",
                                    ""**DB**"".""ORPC"".""ObjType"",
                                    ""**DB**"".""NNM1"".""SeriesName"",
                                    ""**DB**"".""ORPC"".""DocNum"",   
                                    ""**DB**"".""ORPC"".""NumAtCard"",
                                    ""**DB**"".""ORPC"".""DiscPrcnt"",
                                    ""**DB**"".""ORPC"".""DiscSum"",
                                    ""**DB**"".""ORPC"".""DocTotal"",
                                    ""**DB**"".""ORPC"".""RoundDif"",
                                    ""**DB**"".""ORPC"".""Project"",
                                    ""**DB**"".""RPC1"".""LocCode"",
                                    ""**DB**"".""ORPC"".""WTSum"",
                                    ""**DB**"".""RPC1"".""ItemCode"",
                                    ""**DB**"".""RPC1"".""Dscription"",
                                    ""**DB**"".""RPC1"".""Quantity"",
                                    ""**DB**"".""RPC1"".""LineTotal"",
                                    ""**DB**"".""RPC1"".""AcctCode"",
                                    ""**DB**"".""RPC1"".""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",
                                    ""**DB**"".""RPC1"".""Price"",
                                    ""**DB**"".""RPC1"".""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                                    ""**DB**"".""ORPC"".""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",
                                    ""**DB**"".""ORPC"".""CreateDate"",
                                    ""**DB**"".""ORPC"".""DocCur"",
                                    ""**DB**"".""RPC1"".""DocEntry"",T5.""DropShip"",
                                    ""**DB**"".""ORPC"".""BPLName"",T6.""SlpName"",
                                    ""**DB**"".""RPC1"".""OcrCode"",
                                    ""**DB**"".""RPC1"".""OcrCode2"",
                                    ""**DB**"".""RPC1"".""OcrCode3"",
                                    ""**DB**"".""RPC1"".""OcrCode4"",
                                    ""**DB**"".""ORPC"".""U_EInvoice"", 
                                    ""**DB**"".""ORPC"".""U_UNE_REF_NO"" ,
                                    ""**DB**"".""ORPC"".""U_UNE_REF_DATE"",
                                    ""**DB**"".""ORPC"".""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",
                                    ""**DB**"".""RPC1"".""SacEntry"" )
                                SELECT 
                                    ROW_NUMBER() OVER (PARTITION BY ""DocEntry"" ORDER BY ""DocEntry"") AS ""RowID"",
                                    COUNT(*) OVER (PARTITION BY ""DocEntry"") AS ""GroupCount"",
                                    SUM(""CGSTAMNT"") OVER (PARTITION BY ""DocEntry"") AS ""TotalCGSTAMNT"",
                                    SUM(""SGSTAMNT"") OVER (PARTITION BY ""DocEntry"") AS ""TotalSGSTAMNT"",
                                    SUM(""Taxable Amount"") OVER (PARTITION BY ""DocEntry"") AS ""TotalTaxableAMT"",
                                    SUM(""RoundDif"") OVER (PARTITION BY ""DocEntry"") AS ""TotalRoundDif"",
                              ./      *
                                FROM TempResult;"
            ;

            string finalQuery = String.Format(sapQuery, Fromdate, Todate, Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // TDSRegisterreportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // ExportSalesBuyerWisereportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable ExportSalesBuyerWisereportData(string Companyname, string Fromdate, string Todate)
        {
            string sapQuery = $@"
                    Select A.""CardCode"", A.""CardName"", ' ' ""In %"" ,SUM(A.""DocTotalFC"") ""Value in FOB."" ,SUM(A.""DocTotal"") ""Value in RS."",A.""U_GSTIN""
                        From (
                        SELECT T0.""CardCode"", T0.""CardName"", T0.""DocTotalFC"" ,T0.""DocTotal"",T2.""U_GSTIN""
                        FROM ""**DB**"".""OINV"" T0 
                        Inner Join ""**DB**"".""INV12"" T1 On T0.""DocEntry""=T1.""DocEntry""
                        LEFT JOIN ""**DB**"".OBPL T2 ON T0.""BPLName"" = T2.""BPLName""
                        WHERE T0.""BPLName""='{Companyname}' And T0.""DocDate"" Between '{Fromdate}' And '{Todate}' And T1.""ImpORExp"" ='Y' And T0.""CANCELED""='N'
                        Union All
                        SELECT T0.""CardCode"", T0.""CardName"", -T0.""DocTotalFC"",-T0.""DocTotal"",T2.""U_GSTIN"" 
                        FROM ""**DB**"".""ORIN"" T0 
                        Inner Join ""**DB**"".""RIN12"" T1 On T0.""DocEntry""=T1.""DocEntry""
                        LEFT JOIN ""**DB**"".OBPL T2 ON T0.""BPLName"" = T2.""BPLName""
                        WHERE T0.""BPLName""='{Companyname}' And T0.""DocDate"" Between '{Fromdate}' And '{Todate}' And T1.""ImpORExp"" ='Y' And T0.""CANCELED""='N'
                        )A
                        Group By A.""CardCode"", A.""CardName"",A.""U_GSTIN""
            ";

            DataTable dt = _con.SapExecuteQryDataTable(sapQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // ExportSalesBuyerWisereportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // SupplierDayBookRCMreportData Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable SupplierDayBookRCMreportData(string Companyname, string Fromdate, string Todate)
        {

            string sapQuery = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                                    'AP Invoice' ""ItemService"", 
                                    OPCH.""TransId"",
                                    OPCH.""CardCode"",
                                    OPCH.""CardName"",
                                    replace(OPCH.""Address"",char(13),' ') As ""Address"",
                                    (SELECT V1.""Name"" FROM ""**DB**"".""PCH12"" V0 
                                        INNER JOIN ""**DB**"".""OCST"" V1 ON V1.""Code""=V0.""StateB"" 
                                        AND V1.""Country""=V0.""CountryB"" 
                                        WHERE V0.""DocEntry""=""**DB**"".""OPCH"".""DocEntry"") AS ""State"",    
                                    (SELECT V0.""CityB"" FROM ""**DB**"".""PCH12"" V0  
                                        WHERE V0.""DocEntry""=""**DB**"".""OPCH"".""DocEntry"") AS ""City"",
                                    (Select MAX(""TaxId0"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""PANNo"",
                                    (Select MAX(""TaxId11"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""TINNo"",
                                    (Select MAX(""TaxId3"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                                    (Select MAX(""TaxId1"") From ""**DB**"".""CRD7"" 
                                        Where ""**DB**"".""CRD7"".""CardCode"" =""**DB**"".""OPCH"".""CardCode"" 
                                        AND IFNULL(""**DB**"".""CRD7"".""TaxId0"",'') <> '') as ""CSTNo"",                   
                                        T1.""GSTRegnNo"" AS ""GST Number"",
                                    (CASE 
                                        WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' 
                                        WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' 
                                        WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
                                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' 
                                        WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
                                        WHEN
                                            IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                                            ""**DB**"".""OPCH"".""DocDate""  ""DocDate"",
                                            ""**DB**"".""OPCH"".""DocEntry"", 
                                            ""**DB**"".""NNM1"".""SeriesName"",
                                    (CASE 
                                        WHEN ""**DB**"".""OPCH"".""GSTTranTyp""='GA' THEN 'GST Tax Invoice' 
                                        WHEN 
                                            ""**DB**"".""OPCH"".""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                                            ""**DB**"".""OPCH"".""DocNum"" ,'PU'||' '||""**DB**"".""OPCH"".""DocNum"" AS ""Document"",
                                            ""**DB**"".""OPCH"".""NumAtCard"" as ""CustRefNo"",
                                            ""**DB**"".""OPCH"".""U_EInvoice"", 
                                            ""**DB**"".""OPCH"".""U_UNE_REF_NO"" ""Bill No"",
                                            ""**DB**"".""OPCH"".""U_UNE_REF_DATE"" ""Bill Date"",
                                            ""**DB**"".""OPCH"".""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",
                                            ""**DB**"".""OPCH"".""Comments"",
                                    (Select 
                                        Case 
                                            When P1.""TaxCode"" Like 'N%%' then 'C' Else 'NC' End From ""**DB**"".""PCH1"" P1 
                                            Where P1.""DocEntry""=""**DB**"".""PCH1"".""DocEntry"" And P1.""LineNum""=""**DB**"".""PCH1"".""LineNum"") ""GST Claim or Not"",
                                            ""**DB**"".""OPCH"".""DocTotal"",
                                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                                            row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                                     FROM  ""**DB**"".""PCH12"" WHERE  ""**DB**"".""PCH12"".""DocEntry"" =""**DB**"".""OPCH"".""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                                    row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                                    FROM  PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                                    OPCH.""RoundDif"",                      
                                    (Select sum(PCH3.""LineTotal"" ) From PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                                    (select SUM(T1.""TaxSum"") FROM PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                                       OPCH.""Project"",
                                      ( Select ""Location"" FROM OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                                      (Select Max(P1.""Rate"") from PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                                      PCH1.""ItemCode"",
                                      PCH1.""Dscription"",
                                       T3.""ItmsGrpNam"",
                                    ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                                 T2.""SalUnitMsr"",
                                  PCH1.""Price"",
                                  (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                                  OPCH.""DiscPrcnt"" AS ""Discount Per"",
                                OPCH.""DiscSum"" AS ""Disc Amount"",
                                (Select OCHP.""ChapterID"" from OITM Inner join OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                                (Select OSAC.""ServCode"" from OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                                (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                                PCH1.""AcctCode"", T7.""AcctName"",
                                SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                                (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                                (select SUM(T1.""TaxSum"") FROM PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                                 IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                       ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                       Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                                FROM PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                                PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                                  IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                       ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                       Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                                FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                                PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                                 IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                       ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                       Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                                FROM PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                                PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                                 OPCH.""CreateDate"" AS ""Create Date"",
                                T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
                         INNER JOIN PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
                        LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
                        LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
                        LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
                        LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                    WHERE OPCH.""DocDate"" >= TO_DATE(:FromDate) 
                    -- and PCH1.""DocEntry"" Not In (SELECT ""DocEntry"" FROM ""PCH4"" WHERE  ""PCH4"".""RvsChrgPrc"" >'0')
                    AND  OPCH.""DocDate"" <=TO_DATE(:ToDate)  and
                    OPCH.""CANCELED"" in ('Y','N')
                    AND OPCH.""BPLName""= :Branch  And OPCH.""BPLId"" in (Select A.""BPLId"" From USR6 A)
                    GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                    OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                    OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                    PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                    ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                    UNION ALL 
                    SELECT OPCH.""BPLName"",T6.""SlpName"",
                    'AP Invoice' ""ItemService"", 
                    OPCH.""TransId"",
                    OPCH.""CardCode"",
                    OPCH.""CardName"",
                    replace(OPCH.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM PCH12 V0 INNER JOIN OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
                                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
                                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    OPCH.""DocDate""  ""DocDate"",
                    OPCH.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                    OPCH.""NumAtCard"" as ""CustRefNo"",
                    OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                    OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                    (Select Case When P1.""TaxCode"" Like 'N%%' then 'C' Else 'NC' End From PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                    -OPCH.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                    FROM  PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                    FROM  PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    -OPCH.""RoundDif"",                      
                    -(Select sum(PCH3.""LineTotal"" ) From PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                    -(select SUM(T1.""TaxSum"") FROM PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       OPCH.""Project"",
                      ( Select ""Location"" FROM OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                      PCH1.""ItemCode"",
                      PCH1.""Dscription"",
                       T3.""ItmsGrpNam"",
                      -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                    T2.""SalUnitMsr"",
                      -PCH1.""Price"",
                      -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                      -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                    -OPCH.""DiscSum"" AS ""Disc Amount"",
                    (Select OCHP.""ChapterID"" from OITM Inner join OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                    (Select OSAC.""ServCode"" from OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                    PCH1.""AcctCode"", T7.""AcctName"",
                    -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                     (select MAX(T1.""StcCode"") FROM PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                    -(select SUM(T1.""TaxSum"") FROM PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                    -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                    -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                     OPCH.""CreateDate"" AS ""Create Date"",
                    T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                    FROM OPCH  
                                     INNER JOIN PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
                                     LEFT OUTER join NNM1 on NNM1.""Series"" =OPCH.""Series"" 
                                      LEFT OUTER JOIN OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
                                    LEFT OUTER JOIN OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
                                    LEFT OUTER JOIN CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
                                    LEFT OUTER JOIN OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
                                      LEFT OUTER JOIN OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                    LEFT OUTER JOIN OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                    LEFT JOIN OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                   LEFT JOIN PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                    WHERE OPCH.""DocDate"" >= TO_DATE(:FromDate)
                    -- and PCH1.""DocEntry"" Not In (SELECT ""DocEntry"" FROM ""PCH4"" WHERE  ""PCH4"".""RvsChrgPrc"" >'0')
                    AND  OPCH.""DocDate"" <=TO_DATE(:ToDate) and 
                    OPCH.""CANCELED""='C'
                    And OPCH.""BPLName""= :Branch  And OPCH.""BPLId"" in (Select A.""BPLId"" From USR6 A)
                    GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                    OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                    OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                    PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                    ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                    UNION ALL
                    SELECT ORPC.""BPLName"",T6.""SlpName"",
                    'AP Credit Memo' ""ItemService"",
                    ORPC.""TransId"",
                    ORPC.""CardCode"",
                    ORPC.""CardName"",
                    replace(ORPC.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM RPC12 V0 INNER JOIN OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
                                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
                                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    ORPC.""DocDate"" ""DocDate"",
                    ORPC.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                    ORPC.""NumAtCard"" as ""CustRefNo"",
                    ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                    ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                    (Select Case When P1.""TaxCode"" Like 'N%%' then 'C' Else 'NC' End From RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                    -ORPC.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                    FROM  RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                    FROM  RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    -ORPC.""RoundDif"",                      
                    -(Select sum(RPC3.""LineTotal"" ) From RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                    -(select SUM(T1.""TaxSum"") FROM RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       ORPC.""Project"",
                      ( Select ""Location"" FROM OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                      RPC1.""ItemCode"",
                      RPC1.""Dscription"",
                       T3.""ItmsGrpNam"",
                      -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                    T2.""SalUnitMsr"",
                      -RPC1.""Price"",
                      -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                      -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                    -ORPC.""DiscSum"" AS ""Disc Amount"",
                    (Select OCHP.""ChapterID"" from OITM Inner join OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                    (Select OSAC.""ServCode"" from OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                    RPC1.""AcctCode"", T7.""AcctName"",
                    -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                     (select MAX(T1.""StcCode"") FROM RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                    -(select SUM(T1.""TaxSum"") FROM RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",

                    -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                    -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                     ORPC.""CreateDate"" AS ""Create Date"",
                    T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                    FROM ORPC  
                                     INNER JOIN RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
                                     LEFT OUTER join NNM1 on NNM1.""Series"" =ORPC.""Series""
                                      LEFT OUTER JOIN OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
                                    LEFT OUTER JOIN OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
                                    LEFT OUTER JOIN CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
                                    LEFT OUTER JOIN OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
                                    LEFT OUTER JOIN OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                   LEFT OUTER JOIN OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                   LEFT JOIN OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                   LEFT JOIN PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                                        WHERE ORPC.""DocDate"" >= TO_DATE(:FromDate)
                                        ---and RPC1.""DocEntry"" Not In (SELECT ""DocEntry"" FROM ""RPC4"" WHERE  ""RPC4"".""RvsChrgPrc"" >'0')
                                        AND  ORPC.""DocDate"" <=TO_DATE(:ToDate) and 
                                        ORPC.""CANCELED""='N' 
                                        And ORPC.""BPLName""= :Branch  And ORPC.""BPLId"" in (Select A.""BPLId"" From USR6 A)
                                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" 
            ";
            string finalQuery = String.Format(sapQuery, Fromdate, Todate, Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // SupplierDayBookRCMreportData End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // GRN_InvoiceDate_Mismatch report Query Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable GRN_InvoiceDate_Mismatch()
        {
            Query = @"SELECT 
                        T3.""DocNum"" AS ""GRPO No."", 
                        T3.""DocDate"" as ""Posting Date"",
                        T3.""NumAtCard"" AS ""GRN No."", 
                        T3.""DocDate"" as ""GRN Date"", 
                        T3.""CardName"" AS ""Party Name"", 
                        T3.""U_UNE_REF_NO"" AS ""Invoice No."",
                        T3.""U_UNE_REF_DATE"" AS ""Invoice Date"",
                        T3.""DocTotal"" as ""Total Amount"",
                        T0.""DocNum"" AS ""A/P DocEntry"",
                        T0.""DocDate"" as ""A/P DocDate""
                    FROM ""**DB**"".OPCH T0
                    LEFT JOIN ""**DB**"".PCH1 T1 ON T0.""DocEntry"" = T1.""DocEntry""
                    LEFT JOIN ""**DB**"".PDN1 T2 ON T2.""DocEntry"" = T1.""BaseEntry""
                    LEFT JOIN ""**DB**"".OPDN T3 ON T2.""DocEntry"" = T3.""DocEntry""
                    WHERE NOT
                        --T0.""DocDate"" IS NOT NULL AND -- Ensure the AP Invoice exists
                     (
                            EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T0.""DocDate"")
                            AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T0.""DocDate"")
                        )
                        AND 
                    (
                            EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T3.""U_UNE_REF_DATE"")
                            AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T3.""U_UNE_REF_DATE"")
                        )
                    GROUP BY 
                        T3.""DocNum"",
                        T3.""DocDate"",
                        T3.""NumAtCard"", 
                        T3.""CardName"",
                        T3.""U_UNE_REF_DATE"", 
                        T3.""U_UNE_REF_NO"", 
                        T3.""DocTotal"",
                        T0.""DocNum"",
                        T0.""DocDate""
                    ORDER BY T3.""DocNum"";"
            ;
            finalQuery = string.Format(Query);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // GRN_InvoiceDate_Mismatch report Query End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        //34. ADVANCE ADJUSTED CHECK LIST (TDS) Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable AdvanceAdjusted_CheckList_TDS(string fromDate, string toDate, string Companyname)
        {
            Query = @$"SELECT
                        DPI.""CardCode"",
                        DPI.""CardName"",
                        AP.""DocNum"" AS ""AP Invoice No"",
                        AP.""DocDate"" AS ""AP Invoice Date"",
                        ADV.""SumApplied"" AS ""Advance Amount"",
                         IFNULL(CASE WHEN OP.""WtCode"" = 'TDS' THEN OP.""WtSum"" ELSE 0 END, 0) AS ""TDS Deducted"",
                        IFNULL(CASE WHEN OP.""WtCode"" = 'WCT' THEN OP.""WtSum"" ELSE 0 END, 0) AS ""WCT Deducted"",
                        AP.""DocTotal"" AS ""Adjusted Amount"",
                        AP1.""VatSum"" as ""TDS Deducted"",
                        TC.""Rate"" as ""TDS %"",
                        ADV.""SumApplied""-AP.""DocTotal""  as ""Balance Amount""
                    FROM ""**DB**"".DPO1
                    INNER JOIN ""**DB**"".ODPO DPI ON DPO1.""DocEntry"" = DPI.""DocEntry""
                    LEFT JOIN ""**DB**"".VPM2 ADV ON DPI.""DocEntry"" = ADV.""DocEntry""
                    LEFT JOIN ""**DB**"".OVPM OP ON OP.""DocEntry"" = ADV.""DocNum""
                    LEFT JOIN ""**DB**"".PCH1 AP1 ON DPO1.""BaseRef"" = AP1.""BaseRef""
                    LEFT JOIN ""**DB**"".OPCH AP ON AP.""DocEntry"" = AP1.""DocEntry""
                    LEFT JOIN ""**DB**"".OSTA TC ON AP1.""TaxCode"" = TC.""Code""
                    WHERE 
                    DPI.""DocDate"" BETWEEN '{fromDate}' AND '{toDate}' and DPI.""BPLName"" = '{Companyname}'
            ";
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        //34. ADVANCE ADJUSTED CHECK LIST (TDS) End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Book Register Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable BankBook_Register(string fromDate, string toDate, string Companyname)
        {
            Query = @$"Select
                         T0.""BaseRef""  as ""Voucher No."" ,
                         T0.""ObjType"" as ""TC"",
                         CASE WHEN T2.""AcctName"" IS NULL THEN  t3.""CardName"" else  T2.""AcctName"" end as ""Description"",
                         T0.""Memo"" as ""Particulars"" ,
                         T1.""U_ChequeNo"" as ""Cheque No"",
                         T1.""U_ChequeDate"" as ""Cheque Date"",
                         T1.""Debit"", T1.""Credit"" 
                        from ""**DB**"".OJDT T0
                        inner join ""**DB**"".JDT1 T1 on T0.""TransId"" =T1.""TransId""
                        left outer Join ""**DB**"".OACT T2 ON T2.""AcctCode""=T1.""ContraAct""
                        left outer join ""**DB**"".OCRD t3 on t3.""CardCode""=T1.""ContraAct""
                        left join ""**DB**"".NNM1 T4 ON T0.""Series""=T4.""Series""
                        Where
                        T0.""RefDate"" >= '{fromDate}' and T0.""RefDate"" <= '{toDate}'  AND T1.""BPLName"" = '{Companyname}'   
                        order by T0.""RefDate""
            ";
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Book Register End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Reconciliation Detail Report Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable Bank_ReconciliationDetail(string Fromdate, string Todate, string CompneyName, string AccountName)
        {
            Query = @"SELECT T8.""AcctName"", T3.""DueDate"" as ""Check Date"", T1.""CheckNum""  as ""Check No"" ,
                    T0.""DocDate"" as ""Voucher Date"", T0.""TransId"" as ""Voucher No"",T9.""U_GSTIN"",
                    CASE WHEN T9.""AddressFr"" is null THEN T9.""Building"" ELSE T9.""AddressFr"" end as ""Address"",
                    T0.""U_UNE_Narration"" as ""Narration"", 
                    T0.""DocTotal"",T3.""Memo2"" as ""Clearing Date"" ,
                    CASE WHEN T4.""MthAcctCod"" IS NULL THEN 'Pending' ELSE 'Clear' END AS ""Status""
                    FROM ""**DB**"".OVPM T0
                    LEFT JOIN ""**DB**"".VPM1 T1 ON CAST(T1.""DocNum"" AS NVARCHAR) = CAST(T0.""DocEntry"" AS NVARCHAR)
                    LEFT JOIN ""**DB**"".OJDT T2 ON T0.""TransId"" = T2.""TransId""
                    LEFT JOIN (SELECT ""OrgAccName"", ""ShortName"", ""TransId"" from ""**DB**"".JDT1 where ""ShortName"" not like 'C%' 
                    and ""ShortName"" not like 'V%' group by ""OrgAccName"", ""ShortName"", ""TransId"") T7 ON T2.""TransId"" = T7.""TransId""
                    LEFT JOIN ""**DB**"".OACT T8 ON T7.""ShortName"" = T8.""AcctCode""
                    LEFT JOIN ""**DB**"".OBNK T3 ON CAST(T1.""CheckNum"" AS NVARCHAR) = CAST(T3.""Ref"" AS NVARCHAR) 
                    LEFT JOIN ""**DB**"".OMTH T4 ON T3.""AcctCode"" = T4.""MthAcctCod"" and T3.""BankMatch"" = T4.""MatchNum""
                    LEFT JOIN ""**DB**"".OBPL T9 ON T0.""BPLName"" = T9.""BPLName"" 
                    where T0.""DocDate"" >= '[%0]' AND T0.""DocDate"" <= '[%1]'  and T0.""BPLName"" = '[%2]' and T8.""AcctName"" = '[%3]'
                    UNION
                    SELECT T8.""AcctName"", T3.""DueDate"" as ""Check Date"", T1.""CheckNum""  as ""Check No"" , 
                    T0.""DocDate"" as ""Voucher Date"", T0.""TransId"" as ""Voucher No"", T9.""U_GSTIN"",
                    CASE WHEN T9.""AddressFr"" is null THEN T9.""Building"" ELSE T9.""AddressFr"" end as ""Address"",
                    T0.""U_UNE_Narration"" as ""Narration"",  
                     T0.""DocTotal"",T3.""Memo2"" as ""Clearing Date"" ,
                    CASE WHEN T4.""MthAcctCod"" IS NULL THEN 'Pending' ELSE 'Clear' END AS ""Status"" 
                    FROM ""**DB**"".ORCT T0
                    LEFT JOIN ""**DB**"".RCT1 T1 ON CAST(T1.""DocNum"" AS NVARCHAR) = T0.""DocEntry""
                    LEFT JOIN ""**DB**"".OJDT T2 ON T0.""TransId"" = T2.""TransId""
                    LEFT JOIN (SELECT ""OrgAccName"", ""ShortName"", ""TransId"" 
                    from ""**DB**"".JDT1 where ""ShortName"" not like 'C%'
                    and ""ShortName"" not like 'V%' group by ""OrgAccName"", ""ShortName"", ""TransId"") T7 ON T2.""TransId"" = T7.""TransId""
                    LEFT JOIN ""**DB**"".OACT T8 ON T7.""ShortName"" = T8.""AcctCode""
                    LEFT JOIN ""**DB**"".OBNK T3 ON CAST(T1.""CheckNum"" AS NVARCHAR) = CAST(T3.""Ref"" AS NVARCHAR)  
                    LEFT JOIN ""**DB**"".OMTH T4 ON T3.""AcctCode"" = T4.""MthAcctCod"" and T3.""BankMatch"" = T4.""MatchNum""
                    LEFT JOIN ""**DB**"".OBPL T9 ON T0.""BPLName"" = T9.""BPLName"" 
                    where (T0.""DocDate"" >= '[%0]' AND T0.""DocDate"" <= '[%1]') and T0.""BPLName"" = '[%2]' and T8.""AcctName"" = '[%3]';
            ";
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate).Replace("[%2]", CompneyName).Replace("[%3]", AccountName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Reconciliation Detail Report End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Reconciliation Summary Report Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable BankReconciliation_Summary(string Fromdate, string Todate, string AccountName, string CompneyName)
        {
            Query = @"
                        SELECT CASE WHEN OB.""Account Code"" is not null THEN OB.""Account Code"" ELSE TR.""Account Code"" end AS ""Account Name"",
                        SUM(OB.""Opening Balance"") AS ""Opening Balance"" , 
                        SUM(TR.""Outgoing Payments"") AS ""Outgoing Payments"" , 
                        SUM(TR.""Incoming Payments"") AS ""Incoming Payments"", 
                        SUM(COALESCE(OB.""Opening Balance"", 0) + COALESCE(TR.""Current Balance"", 0)) AS ""Closing Balance"",
                        SUM(COALESCE(OB.""Opening Balance"", 0) + COALESCE(TR.""Current Balance"", 0)) AS ""New Opening Balance"", 
                        SUM(OP.""Outgoing Payments"") AS ""Issue but not cleared"",
                        SUM(IP.""Incoming Payments"") AS ""Deposit but not cleared"", 
                        SUM(COALESCE(OB.""Opening Balance"", 0) + COALESCE(TR.""Current Balance"", 0) + COALESCE(OP.""Outgoing Payments"", 0) - COALESCE(IP.""Incoming Payments"", 0)) AS ""Actual Closing Balance""
                        FROM (
                        SELECT T1.""ShortName"" AS ""Account"",
                            T1.""OrgAccName"" AS ""Account Code"", 
	                        SUM(T1.""BalDueDeb"" - T1.""BalDueCred"") AS ""Opening Balance"" 
                        FROM ""**DB**"".OJDT T0
                        LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""TransId"" = T1.""TransId""
                        WHERE T0.""TransType"" in (13,18, 24, 30, 46, 57) and T1.""ShortName"" like '1205%' AND T1.""RefDate"" <'[%0]'  AND '[%1]' is not null and T1.""OrgAccName""  = '[%2]' and T1.""BPLName"" = '[%3]'
                        GROUP BY 
                            T1.""OrgAccName"", T1.""ShortName"" 
                        ) OB
                        FULL OUTER JOIN (
                        SELECT T1.""ShortName"" AS ""Account"",
                            T1.""OrgAccName"" AS ""Account Code"", 
                            SUM(T1.""BalDueDeb"") AS ""Incoming Payments"", 
                            SUM(T1.""BalDueCred"") AS ""Outgoing Payments"", 
                            SUM(T1.""BalDueDeb"" - T1.""BalDueCred"") AS ""Current Balance"" 
                        FROM ""**DB**"".OJDT T0
                        LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""TransId"" = T1.""TransId""
                        WHERE T0.""TransType"" in (13,18, 24, 30, 46, 57) and T1.""ShortName"" like '1205%' AND T1.""RefDate"" >= '[%0]' AND T1.""RefDate"" <= '[%1]' and T1.""OrgAccName""  = '[%2]' and T1.""BPLName"" = '[%3]'
                        GROUP BY 
                            T1.""OrgAccName"", T1.""ShortName"" 
                        ) TR ON OB.""Account"" = TR.""Account""
                        FULL OUTER JOIN 
                        (SELECT T5.""ShortName"", T5.""OrgAccName"", SUM(T0.""DocTotal"") AS ""Outgoing Payments""
                        FROM ""**DB**"".OVPM T0
                        LEFT JOIN ""**DB**"".VPM1 T1 ON CAST(T1.""DocNum"" AS NVARCHAR) = CAST(T0.""DocEntry"" AS NVARCHAR)
                        LEFT JOIN ""**DB**"".OJDT T2 ON T0.""TransId"" = T2.""TransId""
                        LEFT JOIN ""**DB**"".OBNK T3 ON CAST(T1.""CheckNum"" AS NVARCHAR) = CAST(T3.""Ref"" AS NVARCHAR)
                        LEFT JOIN ""**DB**"".OMTH T4 ON T3.""AcctCode"" = T4.""MthAcctCod"" and T3.""BankMatch"" = T4.""MatchNum""
                        LEFT JOIN ""**DB**"".JDT1 T5 ON T2.""TransId"" = T5.""TransId""
                        WHERE T5.""ShortName"" LIKE '1205%' and T4.""MthAcctCod"" is null and T5.""RefDate"" < '[%1]' AND T5.""OrgAccName""  = '[%2]' and T5.""BPLName"" = '[%3]'
                        GROUP BY T5.""ShortName"",T5.""OrgAccName"") OP ON TR.""Account"" = OP.""ShortName"" OR OB.""Account"" = OP.""ShortName""  
                        FULL outer JOIN 
                        (SELECT T5.""ShortName"", T5.""OrgAccName"", SUM(T0.""DocTotal"") AS ""Incoming Payments""
                        FROM ""**DB**"".ORCT T0
                        LEFT JOIN ""**DB**"".RCT1 T1 ON CAST(T1.""DocNum"" AS NVARCHAR) = T0.""DocEntry""
                        LEFT JOIN ""**DB**"".OJDT T2 ON T0.""TransId"" = T2.""TransId""
                        LEFT JOIN ""**DB**"".OBNK T3 ON CAST(T1.""CheckNum"" AS NVARCHAR) = CAST(T3.""Ref"" AS NVARCHAR)
                        LEFT JOIN ""**DB**"".OMTH T4 ON T3.""AcctCode"" = T4.""MthAcctCod"" and T3.""BankMatch"" = T4.""MatchNum""
                        LEFT JOIN ""**DB**"".JDT1 T5 ON T2.""TransId"" = T5.""TransId""
                        WHERE T5.""ShortName"" LIKE '1205%' and T4.""MthAcctCod"" is null and T5.""RefDate"" < '[%1]' AND T5.""OrgAccName""  = '[%2]' and T5.""BPLName"" = '[%3]'
                        GROUP BY T5.""ShortName"", T5.""OrgAccName"") IP ON OP.""ShortName"" = IP.""ShortName"" or TR.""Account"" = IP.""ShortName""  
                        group by OB.""Account Code"", TR.""Account Code"", OP.""ShortName"" , IP.""ShortName"" "
            ;
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate).Replace("[%2]", AccountName).Replace("[%3]", CompneyName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // Bank Reconciliation Summary Report End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // DBK Receivable Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable DBK_Receivable(string Fromdate, string Todate, string Companyname, string Status = null, string Segments = null, string Port = null)
        {
            Query = $@"SELECT 
                    T0.""DocEntry"" as ""Voucher No"",
                    T0.""DocDate"", 
                    T0.""U_Com_Inv_No"" as ""Invoice No"", 
                    T1.""RefDate"" AS ""DBK Receive Date"",
                    T0.""CardName"" as ""Buyer"", 
                    concat(T0.""U_AMT_FC"", T0.""DocCur"") AS ""FoB Amount"", 
                    T0.""DocRate"" as ""Conv. Rate"",
                    CASE WHEN T0.""DocCur"" = 'INR' 
                         THEN T0.""DocTotal"" 
                         ELSE T0.""DocTotal""*T0.""DocRate"" 
                    END as ""FoB as per Book Sales"",                    
                    T0.""NumAtCard"" as ""GST Invoice No"",
                    T0.""U_Segments"" as ""Woven/Knitted"",
                    T0.""U_Port"" as ""Port"",
                    T0.""U_Ship_Bill_No"" as ""SB No"", 
                    T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                    T0.""U_DBK_Amt"" as ""DBK Amount"",
                    T1.""Credit"" as ""DBK Amount Received"",
                    CASE 
                        WHEN T1.""Credit"" IS NULL THEN 'Pending' 
                        ELSE 'Clear' 
                    END AS ""Status""
                FROM ""**DB**"".OINV T0
                LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""U_Com_Inv_No"" = T1.""U_Com_Inv_No""
                LEFT JOIN ""**DB**"".OJDT T2 ON T1.""TransId"" = T2.""TransId""
                WHERE T0.""DocDate"" >= '[%0]' 
                  AND T0.""DocDate"" <= '[%1]'
                  AND t0.""BPLName"" = '{Companyname}'
            ";

            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
            }
            if (!string.IsNullOrEmpty(Status) && Status.ToUpper() != "ALL")
            {
                Query += " AND (CASE WHEN T1.\"Credit\" IS NULL THEN 'Pending' ELSE 'Clear' END) = '[%3]'";
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Port\" = '[%4]'";
            }

            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate);

            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%2]", Segments.ToUpper());
            }
            if (!string.IsNullOrEmpty(Status))
            {
                finalQuery = finalQuery.Replace("[%3]", Status);
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%4]", Port);
            }

            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // DBK Receivable End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // ROSCTL Receivable Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable ROSCTL_Receivable(string Fromdate, string Todate, string Companyname, string Status = null, string Segments = null, string Port = null)
        {
            Query = $@"SELECT 
                    T0.""DocEntry"" as ""Voucher No"", 
                    T0.""DocDate"",
                    T0.""U_Com_Inv_No"" as ""Invoice No"", 
                    T1.""RefDate"" AS ""ROSCTL Receive Date"",
                    T0.""CardName"" as ""Buyer"", 
                    concat(T0.""U_AMT_FC"", T0.""DocCur"") AS ""FoB Amount"",
                    T0.""DocRate"" as ""Conv. Rate"",
                    T0.""U_AMT_FC""*T0.""DocRate"" as ""FoB as per Book Sales"",
                    T0.""NumAtCard"" as ""GST Invoice No"",
                    T0.""U_Segments"" as ""Woven/Knitted"",
                    T0.""U_Port"" as ""Port"",
                    T0.""U_Ship_Bill_No"" as ""SB No"", 
                    T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                    T0.""U_ROSCTL_Amt"" as ""ROSCTL Amount"",
                    T1.""Credit"" as ""ROSCTL Amount Received"",
                    CASE 
                        WHEN T1.""Credit"" IS NULL THEN 'Pending' 
                        ELSE 'Clear' 
                    END AS ""Status""
                FROM ""**DB**"".OINV T0
                LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""U_Com_Inv_No"" = T1.""U_Com_Inv_No""
                LEFT JOIN ""**DB**"".OJDT T2 ON T1.""TransId"" = T2.""TransId""
                WHERE T0.""DocDate"" >= '[%0]' 
                  AND T0.""DocDate"" <= '[%1]'
                  AND t0.""BPLName"" = '{Companyname}'
            ";
            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
            }
            if (!string.IsNullOrEmpty(Status) && Status.ToUpper() != "ALL")
            {
                Query += " AND (CASE WHEN T1.\"Credit\" IS NULL THEN 'Pending' ELSE 'Clear' END) = '[%3]'";
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Port\" = '[%4]'";
            }
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate);
            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%2]", Segments.ToUpper());
            }
            if (!string.IsNullOrEmpty(Status))
            {
                finalQuery = finalQuery.Replace("[%3]", Status);
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%4]", Port);
            }
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // ROSCTL Receivable End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // IGST Receivable Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable IGST_Receivable(string Fromdate, string Todate, string Companyname, string Status = null, string Segments = null, string Port = null)
        {
            Query = $@"SELECT 
                 T0.""DocEntry"" AS ""Voucher No"",
                 T0.""DocNum"",
                 T0.""U_Com_Inv_No"" AS ""Invoice No"",
                 T3.""RefDate"" AS ""IGST Receive Date"",
                 T0.""CardName"" AS ""Buyer"",
                 concat(T0.""U_AMT_FC"", T0.""DocCur"") AS ""FoB Amount"",
                 T0.""DocRate"" AS ""Conv. Rate"",
                 CASE WHEN T0.""DocCur"" = 'INR' 
                      THEN T0.""DocTotal"" 
                      ELSE T0.""DocTotal"" * T0.""DocRate"" 
                 END as ""FoB as per Book Sales"",
                 T0.""NumAtCard"" AS ""GST Invoice No"",
                 T0.""U_Segments"" AS ""Woven/Knitted"",
                 T0.""U_Port"" AS ""Port"",
                 T0.""U_Ship_Bill_No"" AS ""SB No"",
                 T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                 T2.""Debit"" AS ""IGST Amount"",
                 (CASE 
                      WHEN T0.""DocCur"" = 'USD' 
                      THEN T0.""DocTotalFC"" - T0.""VatSumFC"" + T0.""DiscSumFC"" 
                      ELSE T0.""DocTotal"" - T0.""VatSum"" + T0.""DiscSum"" 
                 END) * T0.""DocRate"" as ""Taxable Value"",
                 T0.""U_UNE_REF_DATE"" as ""Date"",
                 T3.""Credit"" AS ""IGST Amount Received"",
                 CASE 
                     WHEN T3.""Credit"" IS NULL THEN 'Pending'
                     ELSE 'Clear'
                 END AS ""Status""
                 FROM ""**DB**"".OINV T0
                 LEFT JOIN ""**DB**"".OJDT T1 ON T0.""DocNum"" = T1.""BaseRef""
                 INNER JOIN ""**DB**"".JDT1 T2 
                     ON T1.""TransId"" = T2.""TransId""
                    AND T1.""BaseRef"" = T2.""BaseRef""
                    AND T0.""ObjType"" = T2.""TransType""
                 LEFT JOIN ""**DB**"".JDT1 T3 
                     ON T0.""U_Com_Inv_No"" = T3.""U_Com_Inv_No""
                 WHERE T2.""OrgAccName"" LIKE '%IGST RECEIVABLE%'
                   AND T0.""DocDate"" >= '[%0]'
                   AND T0.""DocDate"" <= '[%1]'
                   AND t0.""BPLName"" = '{Companyname}'
            ";

            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
            }
            if (!string.IsNullOrEmpty(Status) && Status.ToUpper() != "ALL")
            {
                Query += " AND (CASE WHEN T3.\"Credit\" IS NULL THEN 'Pending' ELSE 'Clear' END) = '[%3]'";
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                Query += " AND T0.\"U_Port\" = '[%4]'";
            }
            Query += @" GROUP BY  T0.""DocEntry"",  T0.""DocNum"", T0.""U_Com_Inv_No"",  T0.""CardName"",
                 T0.""U_AMT_FC"", T0.""DocRate"", T0.""NumAtCard"", T0.""U_Segments"", T0.""U_Port"",
                 T0.""U_Ship_Bill_No"", T0.""U_Ship_Bill_DT"", T2.""Debit"", T3.""RefDate"", T3.""Credit"",
                 T0.""U_UNE_REF_DATE"", T0.""DocCur"", T0.""DocTotalFC"", T0.""VatSumFC"", T0.""DiscSumFC"",
                 T0.""DocTotal"", T0.""VatSum"", T0.""DiscSum"""
            ;
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate);
            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%2]", Segments.ToUpper());
            }
            if (!string.IsNullOrEmpty(Status))
            {
                finalQuery = finalQuery.Replace("[%3]", Status);
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                finalQuery = finalQuery.Replace("[%4]", Port);
            }
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // IGST Receivable End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // GRPO & AP Invoice Date Variation Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable GRPOAPInvoice_Variation(string Fromdate, string Todate, string Companyname)
        {
            Query = @"SELECT 
                        T3.""DocNum"" AS ""GRPO No."", 
                        T3.""DocDate"" as ""Posting Date"",
                        T3.""NumAtCard"" AS ""GRN No."", 
                        T3.""DocDate"" as ""GRN Date"", 
                        T3.""CardName"" AS ""Party Name"", 
                        T3.""U_UNE_REF_NO"" AS ""Invoice No."",
                        T3.""U_UNE_REF_DATE"" AS ""Invoice Date"",
                        T3.""DocTotal"" as ""Total Amount"",
                        T0.""DocNum"" AS ""A/P DocEntry"",
                        T0.""DocDate"" as ""A/P DocDate"" 
                    FROM ""**DB**"".OPCH T0
                    LEFT JOIN ""**DB**"".PCH1 T1 ON T0.""DocEntry"" = T1.""DocEntry""
                    LEFT JOIN ""**DB**"".PDN1 T2 ON T2.""DocEntry"" = T1.""BaseEntry""
                    LEFT JOIN ""**DB**"".OPDN T3 ON T2.""DocEntry"" = T3.""DocEntry""
                    WHERE NOT
                        --T0.""DocDate"" IS NOT NULL AND -- Ensure the AP Invoice exists
                     (
                            EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T0.""DocDate"")
                            AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T0.""DocDate"")
                        )
                        AND 
                    (
                            EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T3.""U_UNE_REF_DATE"")
                            AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T3.""U_UNE_REF_DATE"")
                        ) and T0.""DocDate"" >= '[%0]' and T0.""DocDate"" <= '[%1]' and (T0.""BPLName"" = '[%2]' or '[%2]' = 'All')

                    GROUP BY 
                        T3.""DocNum"",
                        T3.""DocDate"",
                        T3.""NumAtCard"", 
                        T3.""CardName"",
                        T3.""U_UNE_REF_DATE"", 
                        T3.""U_UNE_REF_NO"", 
                        T3.""DocTotal"",
                        T0.""DocNum"",
                        T0.""DocDate""
                          ORDER BY T3.""DocNum"";
            ";
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        // GRPO & AP Invoice Date Variation End

        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        //GRPO & UDF Month Variation Start
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        public DataTable GRPoUDF_Variation(string Fromdate, string Todate, string Companyname)
        {
            Query = @"SELECT 
                        T3.""DocNum"" AS ""GRPO No."", 
                        T3.""DocDate"" as ""Posting Date"",
                        T3.""NumAtCard"" AS ""GRN No."", 
                        T3.""DocDate"" as ""GRN Date"", 
                        T3.""CardName"" AS ""Party Name"", 
                        T3.""U_UNE_REF_NO"" AS ""Invoice No."",
                        T3.""U_UNE_REF_DATE"" AS ""Invoice Date"",
                        T3.""DocTotal"" as ""Total Amount"",
                        T0.""DocNum"" AS ""A/P DocEntry"",
                        T0.""DocDate"" as ""A/P DocDate"",
                    T0.""BPLName"" 
                    FROM ""**DB**"".OPCH T0
                    LEFT JOIN ""**DB**"".PCH1 T1 ON T0.""DocEntry"" = T1.""DocEntry""
                    LEFT JOIN ""**DB**"".PDN1 T2 ON T2.""DocEntry"" = T1.""BaseEntry""
                    LEFT JOIN ""**DB**"".OPDN T3 ON T2.""DocEntry"" = T3.""DocEntry""
                    WHERE NOT 
                           (
                              EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T3.""U_UNE_REF_DATE"")
                               AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T3.""U_UNE_REF_DATE"")
                            ) AND 
                         (
                            EXTRACT(YEAR FROM T3.""DocDate"") = EXTRACT(YEAR FROM T0.""DocDate"")
                            AND EXTRACT(MONTH FROM T3.""DocDate"") = EXTRACT(MONTH FROM T0.""DocDate"")
                        )  and T0.""DocDate"" >= '[%0]' and T0.""DocDate"" <= '[%1]' and (T0.""BPLName"" = '[%2]' or '[%2]' = 'All')

                    GROUP BY 
                        T3.""DocNum"",
                        T3.""DocDate"",
                        T3.""NumAtCard"", 
                        T3.""CardName"",
                        T3.""U_UNE_REF_DATE"", 
                        T3.""U_UNE_REF_NO"", 
                        T3.""DocTotal"",
                        T0.""DocNum"",
                        T0.""DocDate"",
                    T0.""BPLName"" 
                    ORDER BY T3.""DocNum"";
            ";
            finalQuery = Query.Replace("[%0]", Fromdate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________
        //GRPO & UDF Date Variation End
        //________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________

        // -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 3. TRIAL BALANCE REPORT   Start
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable TrailBalance_Report(string FromDate, string Todate, string Companyname)
        {
            Query += $@"SELECT 
                        T1.""ShortName"",
                        CASE WHEN t3.""AcctName"" IS NULL THEN T4.""CardName"" ELSE t3.""AcctName"" END AS ""AcctName"" ,
                        SUM(T1.""Debit"") AS ""Total Debit"", 
                        SUM(T1.""Credit"") AS ""Total Credit"", 
                        SUM(T1.""Debit"" - T1.""Debit"") AS ""Current Balance"",
                        MAX(CASE WHEN T0.""TransType"" = '24' THEN T5.""U_CHCLEARDT""
                                 WHEN T0.""TransType"" = '46' THEN T6.""U_CHCLEARDT""
                                 ELSE NULL END) AS ""Clearing Date"", T7.""U_GSTIN""
                    FROM ""**DB**"".OJDT T0
                   INNER JOIN ""**DB**"".JDT1 T1 ON T0.""TransId"" = T1.""TransId""
                    LEFT JOIN ""**DB**"".ORCT T5 ON T5.""TransId"" = T0.""TransId""
                    LEFT JOIN ""**DB**"".OVPM T6 ON T6.""TransId"" = T0.""TransId""
                    LEFT JOIN ""**DB**"".OCRD T4 ON T1.""ShortName"" = T4.""CardCode""
                    LEFT JOIN ""**DB**"".OACT T3 ON T1.""ShortName"" = T3.""AcctCode""
                    LEFT JOIN ""**DB**"".OBPL T7 ON T1.""BPLName"" = T7.""BPLName""
                        WHERE  
                                (t3.""LocManTran"" <> 'Y' OR T1.""ShortName"" NOT LIKE 'C%' OR T1.""ShortName"" NOT like 'V%' )
                                AND T1.""ShortName"" NOT LIKE '3211001' 
                                AND T0.""RefDate"" >= '{FromDate}' 
                                AND T0.""RefDate""  <= '{Todate}' 
                                AND T7.""BPLName"" = '{Companyname}'
                  GROUP BY 
                        T1.""ShortName"", T7.""U_GSTIN"",T3.""AcctName"",T4.""CardName""
                ORDER BY T1.""ShortName""
            ";

            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        // -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 3. TRIAL BALANCE REPORT   End
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //14. JOURNAL ENTRY REGISTER  start
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable JournalEntry(string FromDate, string Todate, string Companyname)
        {
            Query = $@"Select
                    T0.""RefDate"" AS  ""Voucher Date"" , 
                    T0.""BaseRef""  AS ""Voucher No."" ,T0.""TransType""  AS ""TC"", 
                    CASE WHEN T2.""AcctName"" IS NULL THEN  t3.""CardName"" ELSE  T2.""AcctName"" END AS ""Description"",
                    T0.""Memo"" AS ""Particulars"" ,T1.""U_InvoiceNo"" AS ""Invoice No"",T1.""U_InvoiceDate"" AS ""Invoice Date"",
                    T1.""U_ChequeNo"" AS ""Cheque No"", T1.""U_ChequeDate"" AS ""Cheque Date"",T1.""Debit"", T1.""Credit"",
                    T1.""Credit""-T1.""Debit"" AS ""Running Balance"",
                    T5.""U_GSTIN""
                    FROM ""**DB**"".OJDT T0 
                    INNER JOIN ""**DB**"".JDT1 T1 on T0.""TransId"" =T1.""TransId""
                    LEFT OUTER JOIN ""**DB**"".OACT T2 ON T2.""AcctCode""=T1.""ContraAct""
                    LEFT OUTER JOIN ""**DB**"".OCRD t3 ON t3.""CardCode""=T1.""ContraAct""
                    LEFT JOIN ""**DB**"".NNM1 T4 ON T0.""Series""=T4.""Series""
                    LEFT JOIN ""**DB**"".OBPL T5 ON T1.""BPLName"" = T5.""BPLName"" 
                    WHERE
                    T0.""RefDate"" >= '{FromDate}' AND T0.""RefDate"" <= '{Todate}' AND T1.""BPLName"" = '{Companyname}'
                    ORDER BY T0.""RefDate"",T0.""BaseRef"""
            ;
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //14. JOURNAL ENTRY REGISTER End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //16. CASH BOOK (GST) REGISTER Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable CashBookGST(string FromDate, string Todate, string Companyname, string UserSign)
        {
            Query = @"SELECT 
                        T0.""DocNum"" AS ""Ref. No"",
                        T2.""ChapterID"" as ""HSN Code"",T4.""ServCode"" as ""SAC Code"",
                        T0.""TaxInvNo"" AS ""Invoice No"" ,T1.""Price"" as ""Taxable Value"",
                        T0.""DocDate"" as ""Date"",T0.""CardName"" as ""Name of Party"",
                        T3.""Code"" as ""Tax Code"", T3.""Name"" as ""Tax Name"", T3.""Rate"" as ""%"",
                        T1.""VatSum"" as ""Value"", 
                        T1.""ItmTaxType"" as ""GST Type"",  
                        '' as ""GST Summary"",
                        CASE WHEN T0.""Rounding""='Y' THEN T0.""RoundDif"" ELSE 0 END as ""Round Off"",
                        T1.""PriceAfVAT"" AS ""Bill Amount""
                        FROM ""**DB**"".OPCH T0
                        LEFT JOIN ""**DB**"".PCH1 T1 ON T0.""DocEntry"" = T1.""DocEntry""
                        LEFT JOIN ""**DB**"".OCHP T2 ON T1.""HsnEntry"" = T2.""AbsEntry""
                        LEFT JOIN ""**DB**"".OSTC T3 ON T1.""TaxCode"" = T3.""Code""
                        LEFT JOIN ""**DB**"".OSAC T4 ON T1.""SacEntry"" = T4.""AbsEntry""
                        WHERE T0.""DocDate"">='[%0]' and T0.""DocDate""<= '[%1]' and T0.""BPLName"" = '[%2]' and T0.""UserSign"" = '[%3]'
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname).Replace("[%3]", UserSign);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //16. CASH BOOK (GST) REGISTER End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //17. CASH BOOK REGISTER Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable CashBook(string FromDate, string Todate, string Companyname, string AccountName)
        {
            Query = @"
                    SELECT
                        T0.""BaseRef"" AS ""Voucher No."",
                        T0.""TransType"" AS ""TC"",
                        CASE 
                            WHEN T2.""AcctName"" IS NULL THEN T3.""CardName"" 
                            ELSE T2.""AcctName"" 
                        END AS ""Description"",
                        T0.""Memo"" AS ""Particulars"",
                        T1.""Debit"",
                        T1.""Credit""
                    FROM ""**DB**"".""OJDT"" T0
                    INNER JOIN ""**DB**"".""JDT1"" T1 ON T0.""TransId"" = T1.""TransId""
                    LEFT OUTER JOIN ""**DB**"".""OACT"" T2 ON T2.""AcctCode"" = T1.""ContraAct""
                    LEFT OUTER JOIN ""**DB**"".""OCRD"" T3 ON T3.""CardCode"" = T1.""ContraAct""
                    LEFT JOIN ""**DB**"".""NNM1"" T4 ON T0.""Series"" = T4.""Series""
                    WHERE
                        T0.""RefDate"" >= '[%0]' AND 
                        T0.""RefDate"" <= '[%1]' AND 
                        T1.""BPLName"" = '[%2]' AND 
                        T2.""AcctName"" = '[%3]'
                            ORDER BY T0.""RefDate""
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname).Replace("[%3]", AccountName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //17. CASH BOOK REGISTER End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //18. CREDIT NOTE BOOK Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable CreditNote(string FromDate, string Todate, string Companyname, string UserSign, string CardName)
        {
            Query = $@"
                SELECT 
                    T0.""DocEntry"" as ""Credit Note No"", 
                    T4.""DocNum"" as ""Challan Number"", 
                    T4.""DocDate"" as ""Challan Date"",
                    T0.""DocNum"" as ""Voucher No"", 
                    T0.""DocDate"" as ""Voucher Date"", 
                    T1.""TransType"" as ""TC"",
                    T0.""CardName"" as ""Description"", 
                    T0.""JrnlMemo"" as ""Particulars"",
                    T0.""Comments"" as ""Comments"",
                    T2.""Debit"" as ""Debit Amt."",
                    T2.""Credit"" as ""Credit Amt"", 
                    T5.""U_GSTIN"" AS ""GST No""   
                FROM ""**DB**"".ORIN T0
                INNER JOIN ""**DB**"".OJDT T1 ON T1.""BaseRef"" = T0.""DocNum""
                INNER JOIN ""**DB**"".JDT1 T2 ON T1.""TransId"" = T2.""TransId""
                LEFT JOIN ""**DB**"".INV1 T3 ON T0.""DocEntry"" = T3.""TrgetEntry""
                LEFT JOIN ""**DB**"".OINV T4 ON T4.""DocEntry"" = T3.""DocEntry""
                LEFT JOIN ""**DB**"".OBPL T5 ON T0.""BPLName"" = T5.""BPLName""
                WHERE T1.""TransType"" = '14' 
                  AND T1.""RefDate"" >= '{FromDate}' 
                  AND T1.""RefDate"" <= '{Todate}'
                  AND T0.""BPLName"" = '{Companyname}' 
                  AND T0.""UserSign"" = '{UserSign}' 
                  AND T0.""CardName"" = '{CardName}'
                GROUP BY 
                    T0.""NumAtCard"",T4.""DocNum"", T4.""DocDate"",T0.""DocNum"", T0.""DocDate"", 
                    T1.""TransType"", T0.""CardName"", T0.""JrnlMemo"",T2.""Debit"",T2.""Credit"",
                    T2.""U_InvoiceNo"", T2.""U_InvoiceDate"",T0.""Comments"",T1.""Ref2"",
                    T0.""DocEntry"", T5.""U_GSTIN""
                ORDER BY T0.""DocNum"";"
            ;

            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //18. CREDIT NOTE BOOK End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //19. DEBIT NOTE BOOK Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable DebitNote(string FromDate, string Todate, string Companyname, string UserSign, string CardName)
        {
            Query = $@"SELECT 
                    T0.""DocEntry"" AS ""Debit Note No"", 
                    T4.""DocNum"" AS ""Challan No"",
                    T4.""DocDate"" AS ""Challan Date"",
                    T0.""DocNum"" AS ""Voucher No"", 
                    T0.""DocDate"" AS ""Voucher Date"", 
                    T1.""TransType"" AS ""TC"",
                    T0.""CardName"" AS ""Description"", 
                    T0.""JrnlMemo"" AS ""Particulars"",
                    T2.""Debit"" AS ""Debit Amt."",
                    T2.""Credit"" AS ""Credit Amt."", T5.""U_GSTIN"" 
                FROM ""**DB**"".ORPC T0
                INNER JOIN ""**DB**"".OJDT T1 ON T1.""BaseRef"" = T0.""DocNum""
                INNER JOIN ""**DB**"".JDT1 T2 ON T1.""TransId"" = T2.""TransId""
                LEFT JOIN ""**DB**"".PCH1 T3 ON T0.""DocEntry"" = T3.""TrgetEntry"" 
                LEFT JOIN ""**DB**"".OPCH T4 ON T3.""DocEntry"" = T4.""DocEntry"" 
                LEFT JOIN ""**DB**"".OBPL T5 ON T0.""BPLName"" = T5.""BPLName"" 
                WHERE 
                    T1.""TransType"" = '19' 
	                and T1.""RefDate"" >= '{FromDate}' 
	                and T1.""RefDate"" <= '{Todate}' 
	                and T0.""BPLName"" = '{Companyname}' 
	                and T0.""UserSign"" = '{UserSign}' 
	                and T0.""CardName"" = '{CardName}'
                GROUP BY 
                    T0.""GSTTranTyp"",T0.""NumAtCard"", T4.""DocNum"", T4.""DocDate"", T0.""DocNum"", T0.""DocDate"", 
                    T1.""TransType"", T0.""CardName"", T0.""JrnlMemo"", T2.""Debit"", T2.""Credit"", 
                    T2.""U_InvoiceNo"", T2.""U_InvoiceDate"", T0.""Comments"", T0.""RevRefNo"",T0.""DocEntry"", T5.""U_GSTIN""
                ORDER BY 
                    T0.""DocNum"", T4.""DocNum"";"
            ;
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //19. DEBIT NOTE BOOK End
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //28. EXPORT SALE - (CLEAR & PENDING DOBTORS) Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable ExportSale(string FromDate, string Todate, string CompneyName, string Status, string Segments = null, string Port = null)
        {
            if (Port == "--Select Port--")
            {
                Port = "";
            }
            Query = @$"
                SELECT 
                    T0.""DocEntry"" AS ""Voucher No"", 
                    T0.""U_Com_Inv_No"" AS ""Invoice No"",
                    T2.""DocDate"" AS ""Payment Date"",  
                    T3.""U_Buyer"" AS ""Buyer"",
                    T0.""DocCur"" AS""Currency"",
                    T0.""DocTotal"" AS ""FoB Amount"",
                    T0.""DocRate"" AS ""Conv. Rate"", 
                    CASE WHEN T0.""DocCur"" = 'INR' THEN T0.""DocTotal"" ELSE T0.""DocTotal""*T0.""DocRate"" END AS ""FoB as per Book Sales"",
                    CASE WHEN T0.""DocCur"" = 'INR' THEN T0.""DocTotal"" ELSE T0.""DocTotal""*T0.""DocRate"" END AS ""Total Amount"", 
                    T0.""NumAtCard"" AS ""GST Invoice No"",
                    T3.""U_ITMDESPN"" AS ""Description"",
                    T3.""Quantity"",
                    T0.""U_Segments"" AS ""Woven/Knitted"",
                    T0.""U_Port"" AS ""Port"",
                    T0.""U_Ship_Bill_No"" AS ""SB No"", 
                    T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                    T0.""U_DBK_Amt"" AS ""DBK Amount"",
                    T0.""U_ROSCTL_Amt"" AS ""ROSCTL Amount"", 
                    T4.""U_GSTIN"", 
                    ROUND(CASE WHEN T0.""DocCur"" = 'INR' THEN T0.""DocTotal"" ELSE T0.""DocTotal""*T0.""DocRate"" END , 0) AS ""Taxable Value"",
                    T3.""IGST Amount"",
                    CASE WHEN T2.""DocDate"" IS NULL THEN 'Pending' ELSE 'Clear' END AS ""Status""
                FROM ""**DB**"".OINV T0
                LEFT JOIN ""**DB**"".RCT2 T1 ON T1.""DocEntry"" = T0.""DocEntry""
                LEFT JOIN ""**DB**"".ORCT T2 ON T1.""DocNum"" = T2.""DocEntry""
                LEFT JOIN (
                    SELECT 
                        T5.""DocEntry"", 
                        T5.""U_Buyer"", 
                        T5.""U_Style"", 
                        T5.""U_ITMDESPN"", 
                        SUM(T5.""Quantity"") AS ""Quantity"",
                        T5.""TaxCode"", 
                        SUM(T5.""LineTotal""),
                        SUM((T5.""LineTotal"" * T6.""Rate"")/100) AS ""IGST Amount""
                    FROM ""**DB**"".INV1 T5
                    LEFT JOIN ""**DB**"".OSTC T6 ON T5.""TaxCode"" = T6.""Code""
                    GROUP BY 
                        T5.""DocEntry"", 
                        T5.""U_Buyer"", 
                        T5.""U_Style"", 
                        T5.""U_ITMDESPN"", 
                        T5.""TaxCode""
                ) T3 ON T0.""DocEntry"" = T3.""DocEntry""
                LEFT JOIN ""**DB**"".OBPL T4 ON T0.""BPLName"" = T4.""BPLName"" 
                WHERE T0.""DocDate"" >= '{FromDate}' 
                  AND T0.""DocDate"" <= '{Todate}'
                  AND T0.""BPLName"" = '{CompneyName}'
            ";
            if (!string.IsNullOrEmpty(Segments) && Segments.ToUpper() != "ALL")
            {
                Query += $" AND T0.\"U_Segments\" = '{Segments.ToUpper()}'";
            }
            if (!string.IsNullOrEmpty(Port) && Port.ToUpper() != "ALL")
            {
                Query += $" AND T0.\"U_Port\" = '{Port.ToUpper()}'";
            }
            if (!string.IsNullOrEmpty(Status) && Status.ToUpper() != "ALL")
            {
                Query += $"AND (CASE WHEN T2.\"DocDate\" IS NULL THEN 'Pending' ELSE 'Clear' END) = '{Status}'";
            }
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //28. EXPORT SALE - (CLEAR & PENDING DOBTORS) End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //36. VOUCHER SUMMARY  Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable VoucherSummary(string FromDate, string Todate)
        {
            Query = @"
                    SELECT 'AR Invoice' AS ""Voucher Type"", COUNT(*) AS ""Voucher Count"" FROM ""**DB**"".OINV WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'AR Credit Memo'     AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".ORIN WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'AP Invoice'         AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".OPCH WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'AP Credit Memo'     AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".ORPC WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Sales Order'        AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".ORDR WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Purchase Order'     AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".OPOR WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Goods Receipt PO'   AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".OPDN WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Incoming Payment'   AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".ORCT WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Outgoing Payment'   AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".OVPM WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
                    UNION ALL SELECT 'Journal Entry'      AS ""Voucher Type"", COUNT(*) FROM ""**DB**"".OJDT WHERE ""CreateDate"" BETWEEN '[%0]' AND '[%1]'
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //36. VOUCHER SUMMARY  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //29. FINISHED GOODS SALE (MONTH WISE & PARTY WISE) Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable FinishedGoods(string FromDate, string Todate, string CompneyName)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OPCH.""RoundDif"",                      
                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          PCH1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                        (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                        AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                         OPCH.""CANCELED"" in ('Y','N')
                        AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A )
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL 
                        SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        -OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -OPCH.""RoundDif"",                      
                        -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -PCH1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        -OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                          LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                        LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                        LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')
                         AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                        OPCH.""CANCELED""='C'
                        And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL
                        SELECT ORPC.""BPLName"",T6.""SlpName"",
                        'AP Credit Memo' ""ItemService"",
                        ORPC.""TransId"",
                        ORPC.""CardCode"",
                        ORPC.""CardName"",
                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        ORPC.""DocDate"" ""DocDate"",
                        ORPC.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                        ORPC.""NumAtCard"" as ""CustRefNo"",
                        ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                        ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                        -ORPC.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORPC.""RoundDif"",                      
                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORPC.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                          RPC1.""ItemCode"",
                          RPC1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RPC1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                          -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                        -ORPC.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RPC1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORPC.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".ORPC  
	                         INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                        WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                        AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                        ORPC.""CANCELED""='N' 
                        And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A )
                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", CompneyName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //29. FINISHED GOODS SALE (MONTH WISE & PARTY WISE) End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //30. OTHER SALES (MONTH WISE & PARTY WISE) Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable OtherSales(string FromDate, string Todate, string CompneyName)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OPCH.""RoundDif"",                      
                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          PCH1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                        (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                        AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                         OPCH.""CANCELED"" in ('Y','N')
                        AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL 
                        SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        -OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -OPCH.""RoundDif"",                      
                        -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -PCH1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        -OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                          LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                        LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                        LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                         AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                        OPCH.""CANCELED""='C'
                        And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL
                        SELECT ORPC.""BPLName"",T6.""SlpName"",
                        'AP Credit Memo' ""ItemService"",
                        ORPC.""TransId"",
                        ORPC.""CardCode"",
                        ORPC.""CardName"",
                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        ORPC.""DocDate"" ""DocDate"",
                        ORPC.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                        ORPC.""NumAtCard"" as ""CustRefNo"",
                        ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                        ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                        -ORPC.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORPC.""RoundDif"",                      
                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORPC.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                          RPC1.""ItemCode"",
                          RPC1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RPC1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                          -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                        -ORPC.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RPC1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORPC.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".ORPC  
	                         INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                        WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                         AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                        ORPC.""CANCELED""='N' 
                        And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", CompneyName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //30. OTHER SALES (MONTH WISE & PARTY WISE) End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 7. DAILY CHECK LIST Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable DailyCheckList(string FromDate, string Todate, string CompneyName)
        {
            Query = @" 
                    SELECT OPCH.""BPLName"",T6.""SlpName"",
                    'AP Invoice' ""ItemService"", 
                    OPCH.""TransId"",
                    OPCH.""CardCode"",
                    OPCH.""CardName"",
                    replace(OPCH.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    OPCH.""DocDate""  ""DocDate"",
                    OPCH.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                    OPCH.""NumAtCard"" as ""CustRefNo"",
                    OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                    OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                    (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                    OPCH.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    OPCH.""RoundDif"",                      
                    (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                    (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       OPCH.""Project"",
                      ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                      PCH1.""ItemCode"",
                      PCH1.""Dscription"",
                       T3.""ItmsGrpNam"",
                    ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                     T2.""SalUnitMsr"",
                      PCH1.""Price"",
                      (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                      OPCH.""DiscPrcnt"" AS ""Discount Per"",
                    OPCH.""DiscSum"" AS ""Disc Amount"",
                     (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                     (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                     PCH1.""AcctCode"", T7.""AcctName"",
                     SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                    (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                    (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                     IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                     IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                     OPCH.""CreateDate"" AS ""Create Date"",
                     T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                    FROM ""**DB**"".OPCH  
	                     INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                     LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                      LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                     LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                     LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                     LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                     LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                   LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                   LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                   LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                    WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                    AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                     OPCH.""CANCELED"" in ('Y','N')
                    AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A )
                    GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                    OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                    OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                    PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                    ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                    UNION ALL 
                    SELECT OPCH.""BPLName"",T6.""SlpName"",
                    'AP Invoice' ""ItemService"", 
                    OPCH.""TransId"",
                    OPCH.""CardCode"",
                    OPCH.""CardName"",
                    replace(OPCH.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    OPCH.""DocDate""  ""DocDate"",
                    OPCH.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                    OPCH.""NumAtCard"" as ""CustRefNo"",
                    OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                    OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                    (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                    -OPCH.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    -OPCH.""RoundDif"",                      
                    -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       OPCH.""Project"",
                      ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                      PCH1.""ItemCode"",
                      PCH1.""Dscription"",
                       T3.""ItmsGrpNam"",
                      -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                     T2.""SalUnitMsr"",
                      -PCH1.""Price"",
                      -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                      -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                    -OPCH.""DiscSum"" AS ""Disc Amount"",
                     (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                     (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                     PCH1.""AcctCode"", T7.""AcctName"",
                     -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                     (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                     -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                     -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                     OPCH.""CreateDate"" AS ""Create Date"",
                     T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                    FROM ""**DB**"".OPCH  
	                     INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                     LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                      LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                     LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                     LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                     LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                      LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                    LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                    LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                   LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                    WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                     AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                    OPCH.""CANCELED""='C'
                    And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                    GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                    OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                    OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                    PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                    ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                    UNION ALL
                    SELECT ORPC.""BPLName"",T6.""SlpName"",
                    'AP Credit Memo' ""ItemService"",
                    ORPC.""TransId"",
                    ORPC.""CardCode"",
                    ORPC.""CardName"",
                    replace(ORPC.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    ORPC.""DocDate"" ""DocDate"",
                    ORPC.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                    ORPC.""NumAtCard"" as ""CustRefNo"",
                    ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                    ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                    (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                    -ORPC.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                    FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                    FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    -ORPC.""RoundDif"",                      
                    -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       ORPC.""Project"",
                      ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                      RPC1.""ItemCode"",
                      RPC1.""Dscription"",
                       T3.""ItmsGrpNam"",
                      -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                     T2.""SalUnitMsr"",
                      -RPC1.""Price"",
                      -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                      -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                    -ORPC.""DiscSum"" AS ""Disc Amount"",
                     (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                     (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                     RPC1.""AcctCode"", T7.""AcctName"",
                     -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                     (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                     -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                     -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                     ORPC.""CreateDate"" AS ""Create Date"",
                     T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                    FROM ""**DB**"".ORPC  
	                     INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                     LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                      LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                     LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                     LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                     LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                     LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                   LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                   LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                   LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                    WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                     AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                    ORPC.""CANCELED""='N' 
                    And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                    GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                    ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                    ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                    RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                    ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", CompneyName);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 7. DAILY CHECK LIST End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //6. EXPORT SALE BUYER WISE REPORT  Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable ExportSaleBuyer(string FromDate, string Todate)
        {
            Query = @"
                        Select 
                                A.""CardCode"",
                                A.""CardName"", 
                                ' ' ""In %"" ,
                                SUM(A.""DocTotalFC"") ""Value in FOB."" ,
                                SUM(A.""DocTotal"") ""Value in RS."",
                                A.""U_GSTIN""
                        From (
                               SELECT 
                                     T0.""CardCode"",
                                     T0.""CardName"",
                                     T0.""DocTotalFC"" ,
                                     T0.""DocTotal"",
                                     T2.""U_GSTIN""
                                       FROM ""**DB**"".OINV T0 
                                        Inner Join ""**DB**"".INV12 T1 On T0.""DocEntry""=T1.""DocEntry""
                                            WHERE T0.""BPLName""='[%0]' And T0.""DocDate"" Between '[%1]' And '[%2]' And T1.""ImpORExp"" ='Y' And T0.""CANCELED""='N'
                                    Union All
                                        SELECT 
                                            T0.""CardCode"",
                                            T0.""CardName"",
                                            -T0.""DocTotalFC"",
                                            -T0.""DocTotal"" ,
                                             T2.""U_GSTIN""
                        FROM ""**DB**"".ORIN T0 
                        Inner Join ""**DB**"".RIN12 T1 On T0.""DocEntry""=T1.""DocEntry""
                        WHERE T0.""BPLName""='[%0]' And T0.""DocDate"" Between '[%1]' And '[%2]' And T1.""ImpORExp"" ='Y' And T0.""CANCELED""='N'
                        )A
                        Group By A.""CardCode"", A.""CardName"",A.""U_GSTIN""
            ";
            finalQuery = Query.Replace("[%1]", FromDate).Replace("[%2]", Todate);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 6. EXPORT SALE BUYER WISE REPORT  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //6. EXPORT SALE BUYER WISE REPORT  Start
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable TdsRegisterJob(string FromDate, string Todate, string Companyname)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",
                        OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OPCH.""RoundDif"",                      
                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          PCH1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"",T7.""AcctName"", 
                         SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                        (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                        (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"")""RCM"",
                        (Select T1.""Rate"" FROM ""**DB**"".PCH5 T1 Where T1.""AbsEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"" ) ""TDS Rate"",
                        (Select T1.""WTAmnt"" FROM ""**DB**"".PCH5 T1 Where T1.""AbsEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"" ) ""TDS Rate"",
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name""
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode"" 
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                        AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                         OPCH.""CANCELED"" ='N'
                        AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A )
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",PCH1.""SacEntry""
                        Union All
                        SELECT ORPC.""BPLName"",T6.""SlpName"",
                        'AP Credit Memo' ""ItemService"",
                        ORPC.""TransId"",
                        ORPC.""CardCode"",
                        ORPC.""CardName"",
                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        ORPC.""DocDate"" ""DocDate"",
                        ORPC.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                        ORPC.""NumAtCard"" as ""CustRefNo"",
                        ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                        ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",
                        -ORPC.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORPC.""RoundDif"",                      
                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORPC.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                          RPC1.""ItemCode"",
                          RPC1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RPC1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                          -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                        -ORPC.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                        (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RPC1.""AcctCode"",T7.""AcctName"", 
                         -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                        (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"")""RCM"",
                        (Select T1.""Rate"" FROM ""**DB**"".RPC5 T1 Where T1.""AbsEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"" ) ""TDS Rate"",
                        -(Select T1.""WTAmnt"" FROM ""**DB**"".RPC5 T1 Where T1.""AbsEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"" ) ""TDS Rate"",
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORPC.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"" 
                        FROM ""**DB**"".ORPC  
	                         INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode"" 
                        WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                         AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                        ORPC.""CANCELED""='N' 
                        And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",RPC1.""SacEntry"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 6. EXPORT SALE BUYER WISE REPORT  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //9. TDS REGISTER (RCM) REGISTER   Start  
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable TDSRegister_RCM(string FromDate, string Todate, string Companyname)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                    'AP Invoice' ""ItemService"", 
                    OPCH.""TransId"",
                    OPCH.""CardCode"",
                    OPCH.""CardName"",
                    replace(OPCH.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    OPCH.""DocDate""  ""DocDate"",
                    OPCH.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                    OPCH.""NumAtCard"" as ""CustRefNo"",
                    OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                    OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",
                    OPCH.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                    FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    OPCH.""RoundDif"",                      
                    (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                    (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       OPCH.""Project"",
                      ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                      PCH1.""ItemCode"",
                      PCH1.""Dscription"",
                       T3.""ItmsGrpNam"",
                    ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                     T2.""SalUnitMsr"",
                      PCH1.""Price"",
                      (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                      OPCH.""DiscPrcnt"" AS ""Discount Per"",
                    OPCH.""DiscSum"" AS ""Disc Amount"",
                     (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                     (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                     PCH1.""AcctCode"",T7.""AcctName"", 
                     SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                    (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                    (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                    (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"")""RCM"",
                    (Select T1.""Rate"" FROM ""**DB**"".PCH5 T1 Where T1.""AbsEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"" ) ""TDS Rate"",
                    (Select T1.""WTAmnt"" FROM ""**DB**"".PCH5 T1 Where T1.""AbsEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"" ) ""TDS Rate"",
                     IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                     IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                           Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                    PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                     OPCH.""CreateDate"" AS ""Create Date"",
                     T4.""U_NAME"" AS ""User Name""
                    FROM ""**DB**"".OPCH  
	                     INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                     LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                      LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                     LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                     LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                     LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                     LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                   LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                   LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode"" 
                    WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                    AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                     OPCH.""CANCELED"" ='N'
                    AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A )
                    GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                    OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                    OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                    PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                    ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",PCH1.""SacEntry""
                    Union All
                    SELECT ORPC.""BPLName"",T6.""SlpName"",
                    'AP Credit Memo' ""ItemService"",
                    ORPC.""TransId"",
                    ORPC.""CardCode"",
                    ORPC.""CardName"",
                    replace(ORPC.""Address"",char(13),' ') As ""Address"",
                    (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                    (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                    (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                    (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                    (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                    (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                    T1.""GSTRegnNo"" AS ""GST Number"",
                         (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                    WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                    WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                    ORPC.""DocDate"" ""DocDate"",
                    ORPC.""DocEntry"", 
                    NNM1.""SeriesName"",
                    (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                    ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                    ORPC.""NumAtCard"" as ""CustRefNo"",
                    ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                    ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",
                    -ORPC.""DocTotal"",
                    (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                    FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                    (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                    row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                    FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                    -ORPC.""RoundDif"",                      
                    -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                       ORPC.""Project"",
                      ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                      (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                      RPC1.""ItemCode"",
                      RPC1.""Dscription"",
                       T3.""ItmsGrpNam"",
                      -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                     T2.""SalUnitMsr"",
                      -RPC1.""Price"",
                      -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                      -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                    -ORPC.""DiscSum"" AS ""Disc Amount"",
                     (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                    (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                    (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                     RPC1.""AcctCode"",T7.""AcctName"", 
                     -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                     (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                    -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                    (Select Case When MAX(T1.""RvsChrgPrc"") >0 then 'Yes' else 'No' End From ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"")""RCM"",
                    (Select T1.""Rate"" FROM ""**DB**"".RPC5 T1 Where T1.""AbsEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"" ) ""TDS Rate"",
                    -(Select T1.""WTAmnt"" FROM ""**DB**"".RPC5 T1 Where T1.""AbsEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"" ) ""TDS Rate"",
                     -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                      -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                     -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                           ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                           Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                    FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                    RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                     ORPC.""CreateDate"" AS ""Create Date"",
                     T4.""U_NAME"" AS ""User Name"" 
                    FROM ""**DB**"".ORPC  
	                     INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                     LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                      LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                     LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                     LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                     LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                     LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                   LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                   LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode"" 
                    WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                     AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                    ORPC.""CANCELED""='N' 
                    And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                    GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                    ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                    ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                    RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                    ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                    ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",T7.""AcctName"",RPC1.""SacEntry"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        // 9. TDS REGISTER (RCM) REGISTER  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //10. SUPPLIER DAY BOOK (RCM) REGISTER   Start  
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable SupplierDayBook(string FromDate, string Todate, string Companyname)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                            'AP Invoice' ""ItemService"", 
                            OPCH.""TransId"",
                            OPCH.""CardCode"",
                            OPCH.""CardName"",
                            replace(OPCH.""Address"",char(13),' ') As ""Address"",
                            (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                            (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                            (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                            (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                            (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                            (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                            T1.""GSTRegnNo"" AS ""GST Number"",
                                 (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                            WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                            WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                            OPCH.""DocDate""  ""DocDate"",
                            OPCH.""DocEntry"", 
                            NNM1.""SeriesName"",
                            (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                            OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                            OPCH.""NumAtCard"" as ""CustRefNo"",
                            OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                            OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                            (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                            OPCH.""DocTotal"",
                            (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                            row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                            FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                            (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                            row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                            FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                            OPCH.""RoundDif"",                      
                            (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                            (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                               OPCH.""Project"",
                              ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                              (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                              PCH1.""ItemCode"",
                              PCH1.""Dscription"",
                               T3.""ItmsGrpNam"",
                            ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                             T2.""SalUnitMsr"",
                              PCH1.""Price"",
                              (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                              OPCH.""DiscPrcnt"" AS ""Discount Per"",
                            OPCH.""DiscSum"" AS ""Disc Amount"",
                             (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                             (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                            (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                             PCH1.""AcctCode"", T7.""AcctName"",
                             SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                            (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                            (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                             IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                              IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                             IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                             OPCH.""CreateDate"" AS ""Create Date"",
                             T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                            FROM ""**DB**"".OPCH  
	                             INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                             LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                              LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                             LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                             LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                             LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                             LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                           LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                           LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                           LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                            WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                            AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                             OPCH.""CANCELED"" in ('Y','N')
                            AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                            GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                            OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                            OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                            PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                            OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                            ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                            UNION ALL 
                            SELECT ""**DB**"".OPCH.""BPLName"",T6.""SlpName"",
                            'AP Invoice' ""ItemService"", 
                            OPCH.""TransId"",
                            OPCH.""CardCode"",
                            OPCH.""CardName"",
                            replace(OPCH.""Address"",char(13),' ') As ""Address"",
                            (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                            (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                            (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                            (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                            (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                            (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                            T1.""GSTRegnNo"" AS ""GST Number"",
                                 (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                            WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                            WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                            OPCH.""DocDate""  ""DocDate"",
                            OPCH.""DocEntry"", 
                            NNM1.""SeriesName"",
                            (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                            OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                            OPCH.""NumAtCard"" as ""CustRefNo"",
                            OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                            OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                            (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                            -OPCH.""DocTotal"",
                            (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                            row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                            FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                            (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                            row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                            FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                            -OPCH.""RoundDif"",                      
                            -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                            -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                               OPCH.""Project"",
                              ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                              (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                              PCH1.""ItemCode"",
                              PCH1.""Dscription"",
                               T3.""ItmsGrpNam"",
                              -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                             T2.""SalUnitMsr"",
                              -PCH1.""Price"",
                              -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                              -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                            -OPCH.""DiscSum"" AS ""Disc Amount"",
                             (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                             (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                            (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                             PCH1.""AcctCode"", T7.""AcctName"",
                             -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                             (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                            -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                             -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                              -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                             -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                                   Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                            PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                             OPCH.""CreateDate"" AS ""Create Date"",
                             T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                            FROM ""**DB**"".OPCH  
	                             INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                             LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                              LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                             LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                             LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                             LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                              LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                            LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                            LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                           LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                            WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                             AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                            OPCH.""CANCELED""='C'
                            And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                            GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                            OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                            OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                            PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                            OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                            ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                            UNION ALL
                            SELECT ORPC.""BPLName"",T6.""SlpName"",
                            'AP Credit Memo' ""ItemService"",
                            ORPC.""TransId"",
                            ORPC.""CardCode"",
                            ORPC.""CardName"",
                            replace(ORPC.""Address"",char(13),' ') As ""Address"",
                            (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                            (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                            (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                            (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                            (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                            (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                            T1.""GSTRegnNo"" AS ""GST Number"",
                                 (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                            WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                            WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                            ORPC.""DocDate"" ""DocDate"",
                            ORPC.""DocEntry"", 
                            NNM1.""SeriesName"",
                            (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                            ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                            ORPC.""NumAtCard"" as ""CustRefNo"",
                            ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                            ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                            (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                            -ORPC.""DocTotal"",
                            (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                            row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                            FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                            (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                            row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                            FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                            -ORPC.""RoundDif"",                      
                            -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                            -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                               ORPC.""Project"",
                              ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                              (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                              RPC1.""ItemCode"",
                              RPC1.""Dscription"",
                               T3.""ItmsGrpNam"",
                              -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                             T2.""SalUnitMsr"",
                              -RPC1.""Price"",
                              -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                              -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                            -ORPC.""DiscSum"" AS ""Disc Amount"",
                             (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                             (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                            (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                             RPC1.""AcctCode"", T7.""AcctName"",
                             -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                             (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                            -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                             -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                                   Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                            RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                              -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                                   Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                            RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                             -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                                   ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                                   Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                            FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                            RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                             ORPC.""CreateDate"" AS ""Create Date"",
                             T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                            FROM ""**DB**"".ORPC  
	                             INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                             LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                              LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                             LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                             LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                             LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                             LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                           LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                           LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                           LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                            WHERE ORPC.""DocDate"" >= TO_DATE('[%0]')
                             ---and RPC1.""DocEntry"" Not In (SELECT ""DocEntry"" FROM ""**DB**"".""RPC4"" WHERE  ""RPC4"".""RvsChrgPrc"" >'0')
                             AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                            ORPC.""CANCELED""='N' 
                            And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                            GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                            ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                            ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                            RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                            ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                            ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //10. SUPPLIER DAY BOOK (RCM) REGISTER  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //11. SUPPLIER DAY BOOK (FABRIC) REGISTER   Start  
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable SupplierDayBook_Fabric(string FromDate, string Todate, string Companyname)
        {
            Query = @" SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OPCH.""RoundDif"",                      
                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          PCH1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                        (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]')  
                        AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                         OPCH.""CANCELED"" in ('Y','N')
                        AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL 
                        SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        -OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -OPCH.""RoundDif"",                      
                        -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -PCH1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        -OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                          LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                        LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                        LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                         AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                        OPCH.""CANCELED""='C'
                        And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL
                        SELECT ORPC.""BPLName"",T6.""SlpName"",
                        'AP Credit Memo' ""ItemService"",
                        ORPC.""TransId"",
                        ORPC.""CardCode"",
                        ORPC.""CardName"",
                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        ORPC.""DocDate"" ""DocDate"",
                        ORPC.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                        ORPC.""NumAtCard"" as ""CustRefNo"",
                        ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                        ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                        -ORPC.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORPC.""RoundDif"",                      
                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORPC.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                          RPC1.""ItemCode"",
                          RPC1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RPC1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                          -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                        -ORPC.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RPC1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORPC.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".ORPC  
	                         INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                        WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                         AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                        ORPC.""CANCELED""='N' 
                        And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //11. SUPPLIER DAY BOOK (FABRIC) REGISTER   End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //12. SUPPLIER DAY BOOK (TRIMS/OTHERS) REGISTER    Start    
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable SupplierDayBook_Trims(string FromDate, string Todate, string Companyname)
        {
            Query = @"SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OPCH.""RoundDif"",                      
                        (Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          PCH1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) * IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                        (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                        AND  OPCH.""DocDate"" <=TO_DATE('[%1]')  and
                         OPCH.""CANCELED"" in ('Y','N')
                        AND OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL 
                        SELECT OPCH.""BPLName"",T6.""SlpName"",
                        'AP Invoice' ""ItemService"", 
                        OPCH.""TransId"",
                        OPCH.""CardCode"",
                        OPCH.""CardName"",
                        replace(OPCH.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".PCH12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".PCH12 V0  WHERE V0.""DocEntry""=OPCH.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OPCH.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        OPCH.""DocDate""  ""DocDate"",
                        OPCH.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OPCH.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OPCH.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OPCH.""DocNum"" ,'PU'||' '||OPCH.""DocNum"" AS ""Document"",
                        OPCH.""NumAtCard"" as ""CustRefNo"",
                        OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ""Bill No"",OPCH.""U_UNE_REF_DATE"" ""Bill Date"",
                        OPCH.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".PCH1 P1 Where P1.""DocEntry""=PCH1.""DocEntry"" And P1.""LineNum""=PCH1.""LineNum"") ""GST Claim or Not"",
                        -OPCH.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(PCH12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(PCH12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(PCH12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".PCH12 WHERE  PCH12.""DocEntry"" =OPCH.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -OPCH.""RoundDif"",                      
                        -(Select sum(PCH3.""LineTotal"" ) From ""**DB**"".PCH3 Where PCH3.""DocEntry"" = OPCH.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry"" = OPCH.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OPCH.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where PCH1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".PCH5 P1 Where P1.""AbsEntry""=OPCH.""DocEntry"") ""TDS Rate"",OPCH.""WTSum"" ""TDSSum"",
                          PCH1.""ItemCode"",
                          PCH1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -PCH1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(PCH1.""Quantity"",0) END)* IFNULL(PCH1.""Price"",0)) AS ""BasicPrice"",
                          -OPCH.""DiscPrcnt"" AS ""Discount Per"",
                        -OPCH.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = PCH1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=PCH1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         PCH1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(PCH1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".PCH4 T1 Where T1.""DocEntry""=PCH1.""DocEntry"" AND T1.""LineNum""=PCH1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType""='-100' AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" in ( '-110','-150' )AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(PCH4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OPCH.""DocCur"" = 'INR' Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) - (Case When OPCH.""DocCur"" = 'INR' Then SUM(PCH4.""RvsChrgTax"") Else Sum(PCH4.""RvsChrgFC"") End)) ELSE (Case When OPCH.""DocCur"" = 'INR' 
                               Then  SUM(PCH4.""TaxSum"") Else Sum(PCH4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".PCH4 WHERE PCH4.""DocEntry"" = PCH1.""DocEntry"" AND   PCH4.""staType"" = '-120'AND PCH4.""LineNum""=PCH1.""LineNum"" AND 
                        PCH4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         OPCH.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",PCH1.""OcrCode"" ""Department"",PCH1.""OcrCode2"" ""Painting Sites"", PCH1.""OcrCode3"" ""Assets"", PCH1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OPCH  
	                         INNER JOIN ""**DB**"".PCH1 ON PCH1.""DocEntry"" =OPCH.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OPCH.""Series"" 
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=PCH1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OPCH.""CardCode"" AND T1.""Address""=OPCH.""ShipToCode"" AND T1.""AdresType""='S'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OPCH.""UserSign2""
	                          LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=PCH1.""WhsCode""
                                        LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OPCH.""SlpCode"" = T6.""SlpCode""
                                        LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=PCH1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=OPCH.""DocEntry""
                        WHERE OPCH.""DocDate"" >= TO_DATE('[%0]') 
                         AND  OPCH.""DocDate"" <=TO_DATE('[%1]') and 
                        OPCH.""CANCELED""='C'
                        And OPCH.""BPLName""= '[%2]'  And OPCH.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY OPCH.""TransId"",OPCH.""CardCode"",OPCH.""CardName"",
                        OPCH.""Address"",OPCH.""DocDate"",OPCH.""DocEntry"",OPCH.""ObjType"",NNM1.""SeriesName"",OPCH.""DocNum"",OPCH.""NumAtCard"",OPCH.""DiscPrcnt"",OPCH.""DiscSum"",
                        OPCH.""DocTotal"",OPCH.""RoundDif"",OPCH.""Project"",PCH1.""LocCode"",OPCH.""WTSum"",PCH1.""ItemCode"",PCH1.""Dscription"",
                        PCH1.""Quantity"",PCH1.""LineTotal"",PCH1.""AcctCode"",T7.""AcctName"",PCH1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",PCH1.""Price"",PCH1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OPCH.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OPCH.""CreateDate"",OPCH.""DocCur"",PCH1.""DocEntry"",T5.""DropShip"",OPCH.""BPLName"",T6.""SlpName"",PCH1.""OcrCode"",PCH1.""OcrCode2"",PCH1.""OcrCode3"",PCH1.""OcrCode4""
                        ,OPCH.""U_EInvoice"", OPCH.""U_UNE_REF_NO"" ,OPCH.""U_UNE_REF_DATE"",OPCH.""U_ErpDocNo"",T2.""U_Purchase_Type"",PCH1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",OPCH.""Comments""
                        UNION ALL
                        SELECT ORPC.""BPLName"",T6.""SlpName"",
                        'AP Credit Memo' ""ItemService"",
                        ORPC.""TransId"",
                        ORPC.""CardCode"",
                        ORPC.""CardName"",
                        replace(ORPC.""Address"",char(13),' ') As ""Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RPC12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RPC12 V0  WHERE V0.""DocEntry""=ORPC.""DocEntry"") AS ""City"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORPC.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                   
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        ORPC.""DocDate"" ""DocDate"",
                        ORPC.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORPC.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORPC.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORPC.""DocNum"" ,'PC'||' '||ORPC.""DocNum"" AS ""Document"",
                        ORPC.""NumAtCard"" as ""CustRefNo"",
                        ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ""Bill No"",ORPC.""U_UNE_REF_DATE"" ""Bill Date"",
                        ORPC.""U_ErpDocNo"" ""GRN NO"",T2.""U_Purchase_Type"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"",
                        (Select Case When P1.""TaxCode"" Like 'N%%' then 'NC' Else 'C' End From ""**DB**"".RPC1 P1 Where P1.""DocEntry""=RPC1.""DocEntry"" And P1.""LineNum""=RPC1.""LineNum"") ""GST Claim or Not"",
                        -ORPC.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RPC12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RPC12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RPC12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RPC12 WHERE  RPC12.""DocEntry"" =ORPC.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORPC.""RoundDif"",                      
                        -(Select sum(RPC3.""LineTotal"" ) From ""**DB**"".RPC3 Where RPC3.""DocEntry"" = ORPC.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry"" = ORPC.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORPC.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RPC1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          (Select Max(P1.""Rate"") from ""**DB**"".RPC5 P1 Where P1.""AbsEntry""=ORPC.""DocEntry"") ""TDS Rate"",ORPC.""WTSum"" ""TDSSum"",
                          RPC1.""ItemCode"",
                          RPC1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RPC1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RPC1.""Quantity"",0) END)* IFNULL(RPC1.""Price"",0)) AS ""BasicPrice"",
                          -ORPC.""DiscPrcnt"" AS ""Discount Per"",
                        -ORPC.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RPC1.""ItemCode"") ""ChapterID"",
                         (Select OSAC.""ServCode"" from ""**DB**"".OSAC Where OSAC.""AbsEntry""=RPC1.""SacEntry"") ""SacCode"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RPC1.""AcctCode"", T7.""AcctName"",
                         -SUM(IFNULL(RPC1.""LineTotal"",0)) AS ""Taxable Amount"",
                         (select MAX(T1.""StcCode"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Code"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RPC4 T1 Where T1.""DocEntry""=RPC1.""DocEntry"" AND T1.""LineNum""=RPC1.""LineNum"") AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType""='-100' AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" in ( '-110','-150' ) AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RPC4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORPC.""DocCur"" = 'INR' Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) - (Case When ORPC.""DocCur"" = 'INR' Then SUM(RPC4.""RvsChrgTax"") Else Sum(RPC4.""RvsChrgFC"") End)) ELSE (Case When ORPC.""DocCur"" = 'INR' 
                               Then  SUM(RPC4.""TaxSum"") Else Sum(RPC4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RPC4 WHERE RPC4.""DocEntry"" = RPC1.""DocEntry"" AND   RPC4.""staType"" = '-120'AND RPC4.""LineNum""=RPC1.""LineNum"" AND 
                        RPC4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORPC.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"" ,RPC1.""OcrCode"" ""Department"",RPC1.""OcrCode2"" ""Painting Sites"", RPC1.""OcrCode3"" ""Assets"", RPC1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".ORPC  
	                         INNER JOIN ""**DB**"".RPC1 ON RPC1.""DocEntry"" =ORPC.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORPC.""Series""
	                          LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RPC1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORPC.""CardCode"" AND T1.""Address""=ORPC.""PayToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORPC.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RPC1.""WhsCode""
                                       LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORPC.""SlpCode"" = T6.""SlpCode""
                                       LEFT JOIN ""**DB**"".OACT T7 On T7.""AcctCode""=RPC1.""AcctCode""
                                       LEFT JOIN ""**DB**"".PCH12 T8 On T8.""DocEntry""=ORPC.""DocEntry""
                        WHERE ORPC.""DocDate"" >= TO_DATE('[%0]') 
                         AND  ORPC.""DocDate"" <=TO_DATE('[%1]') and 
                        ORPC.""CANCELED""='N' 
                        And ORPC.""BPLName""= '[%2]'  And ORPC.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
                        GROUP BY ORPC.""TransId"",ORPC.""CardCode"",ORPC.""CardName"",
                        ORPC.""Address"",ORPC.""DocDate"",ORPC.""DocEntry"",ORPC.""ObjType"",NNM1.""SeriesName"",ORPC.""DocNum"",ORPC.""NumAtCard"",ORPC.""DiscPrcnt"",ORPC.""DiscSum"",
                        ORPC.""DocTotal"",ORPC.""RoundDif"",ORPC.""Project"",RPC1.""LocCode"",ORPC.""WTSum"",RPC1.""ItemCode"",RPC1.""Dscription"",
                        RPC1.""Quantity"",RPC1.""LineTotal"",RPC1.""AcctCode"",T7.""AcctName"",RPC1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RPC1.""Price"",RPC1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORPC.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORPC.""CreateDate"",ORPC.""DocCur"",RPC1.""DocEntry"",T5.""DropShip"",ORPC.""BPLName"",T6.""SlpName"",RPC1.""OcrCode"",RPC1.""OcrCode2"",RPC1.""OcrCode3"",RPC1.""OcrCode4""
                        ,ORPC.""U_EInvoice"", ORPC.""U_UNE_REF_NO"" ,ORPC.""U_UNE_REF_DATE"",ORPC.""U_ErpDocNo"",T2.""U_Purchase_Type"",RPC1.""SacEntry"",T8.""PortCode"", T8.""ImpExpNo"", T8.""ImpExpDate"",ORPC.""Comments"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //12. SUPPLIER DAY BOOK (TRIMS/OTHERS) REGISTER  End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //13. OTHERS SALES BOOK REGISTER  Start     
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable OthersSales_Book(string FromDate, string Todate, string Companyname)
        {
            Query = @"SELECT OINV.""BPLName"",T6.""SlpName"",
                        'Ar Invoice' ""ItemService"", 
                        OINV.""TransId"",
                        OINV.""CardCode"",
                        OINV.""CardName"",
                        replace(OINV.""Address"",char(13),' ') As ""Billing Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".INV12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OINV.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".INV12 V0  WHERE V0.""DocEntry""=OINV.""DocEntry"") AS ""City"",
                        replace(OINV.""Address2"",char(13),' ') As ""Shipping Address"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                  
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        CAST(OINV.""DocDate"" AS NVARCHAR) AS ""DocDate"",
                        OINV.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OINV.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OINV.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OINV.""DocNum"" ,
                        OINV.""NumAtCard"" as ""GST Invoice No."", 
                        OINV.""U_Com_Inv_No"",OINV.""U_Com_Inv_Dt"",OINV.""PaidToDate"" ,
                        (SELECT  MAX(ORCT.""DocDate"") FROM ""**DB**"".OINV P JOIN ""**DB**"".RCT2 ON P.""DocEntry"" = RCT2.""DocEntry"" AND RCT2.""InvType"" = 13  JOIN ""**DB**"".ORCT ON RCT2.""DocNum"" = ORCT.""DocEntry"" Where P.""DocEntry""=OINV.""DocEntry"") ""LastPaymentDate"",
                        OINV.""U_AMT_FC"",OINV.""DocRate"",OINV.""DocCur"" ""Invoice Currency"",INV1.""U_Style"",
                        OINV.""U_Segments"",OINV.""U_DBK_Amt"",OINV.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"" ""Shipping Bill No"",
                        T7.""ImpExpDate"" ""Shipping Bill Date"",
                        OINV.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(INV12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(INV12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".INV12 WHERE  INV12.""DocEntry"" =OINV.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(INV12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(INV12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".INV12 WHERE  INV12.""DocEntry"" =OINV.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        OINV.""RoundDif"",                      
                        (Select sum(INV3.""LineTotal"" ) From ""**DB**"".INV3 Where INV3.""DocEntry"" = OINV.""DocEntry"") as ""FreightBaseSum"",
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".INV4 T1 Where T1.""DocEntry"" = OINV.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OINV.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where INV1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          OINV.""WTSum"",
                          INV1.""ItemCode"",
                          INV1.""Dscription"",
                           T3.""ItmsGrpNam"",
                        ( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(INV1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          INV1.""Price"",
                          (( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(INV1.""Quantity"",0) END) * IFNULL(INV1.""Price"",0)) AS ""BasicPrice"",
                          OINV.""DiscPrcnt"" AS ""Discount Per"",
                        OINV.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = INV1.""ItemCode"") ""ChapterID"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         INV1.""AcctCode"", 
                         SUM(IFNULL(INV1.""LineTotal"",0)-IFNULL(INV1.""LineTotal"",0)*OINV.""DiscPrcnt""/100) AS ""Taxable Amount"",
                         INV1.""TaxCode"" AS ""Tax Code"", 
                        (select SUM(T1.""TaxSum"") FROM ""**DB**"".INV4 T1 Where T1.""DocEntry""=INV1.""DocEntry"" AND T1.""LineNum""=INV1.""LineNum"" AND T1.""ExpnsCode""='-1') AS ""Tax Amount"",
                         IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType""='-100' AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType"" in ( '-110','-150' )AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType"" = '-120'AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS IGSTAMNT,  
                         OINV.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",INV1.""OcrCode"" ""Department"",INV1.""OcrCode2"" ""Painting Sites"", INV1.""OcrCode3"" ""Assets"", INV1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OINV  
	                         INNER JOIN ""**DB**"".INV1 ON INV1.""DocEntry"" =OINV.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OINV.""Series"" 
	                         LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=INV1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OINV.""CardCode"" AND T1.""Address""=OINV.""ShipToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OINV.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=INV1.""WhsCode""
                             LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OINV.""SlpCode"" = T6.""SlpCode""
                             LEFT OUTER JOIN ""**DB**"".INV12 T7 ON T7.""DocEntry""=OINV.""DocEntry"" 
                        WHERE OINV.""DocDate"" >= TO_DATE('[%0]') AND  OINV.""DocDate"" <=TO_DATE('[%1]')  and OINV.""CANCELED"" in ('Y','N')
                        And OINV.""BPLName""= '[%2]'  And OINV.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)		
                        GROUP BY OINV.""TransId"",OINV.""CardCode"",OINV.""CardName"",
                        OINV.""Address"",OINV.""Address2"",OINV.""DocDate"",OINV.""DocEntry"",OINV.""ObjType"",NNM1.""SeriesName"",OINV.""DocNum"",OINV.""NumAtCard"",OINV.""DiscPrcnt"",OINV.""DiscSum"",
                        OINV.""DocTotal"",OINV.""RoundDif"",OINV.""Project"",INV1.""LocCode"",OINV.""WTSum"",INV1.""ItemCode"",INV1.""Dscription"",
                        INV1.""Quantity"",INV1.""LineTotal"",INV1.""AcctCode"",INV1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",INV1.""Price"",INV1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OINV.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OINV.""CreateDate"",OINV.""DocCur"",INV1.""DocEntry"",T5.""DropShip"", INV1.""TaxCode"",OINV.""BPLName"",T6.""SlpName"",INV1.""OcrCode"",INV1.""OcrCode2"",INV1.""OcrCode3"",INV1.""OcrCode4""
                        ,OINV.""U_Com_Inv_No"",OINV.""U_Com_Inv_Dt"",OINV.""PaidToDate"",OINV.""U_AMT_FC"",OINV.""DocRate"",OINV.""DocCur"" ,INV1.""U_Style"",
                        OINV.""U_Segments"",OINV.""U_DBK_Amt"",OINV.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"",T7.""ImpExpDate""
                        UNION ALL 
                        SELECT OINV.""BPLName"",T6.""SlpName"",
                        'Ar Invoice' ""ItemService"", 
                        OINV.""TransId"",
                        OINV.""CardCode"",
                        OINV.""CardName"",
                        replace(OINV.""Address"",char(13),' ') As ""Billing Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".INV12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=OINV.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".INV12 V0  WHERE V0.""DocEntry""=OINV.""DocEntry"") AS ""City"",
                        replace(OINV.""Address2"",char(13),' ') As ""Shipping Address"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =OINV.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",                  
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        CAST(OINV.""DocDate"" AS NVARCHAR) AS ""DocDate"",
                        OINV.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN OINV.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN OINV.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        OINV.""DocNum"" ,
                        OINV.""NumAtCard"" as ""GST Invoice No."", 
                        OINV.""U_Com_Inv_No"",OINV.""U_Com_Inv_Dt"",-OINV.""PaidToDate"",
                        (SELECT  MAX(ORCT.""DocDate"") FROM ""**DB**"".OINV P JOIN ""**DB**"".RCT2 ON P.""DocEntry"" = RCT2.""DocEntry"" AND RCT2.""InvType"" = 13  JOIN ""**DB**"".ORCT ON RCT2.""DocNum"" = ORCT.""DocEntry"" Where P.""DocEntry""=OINV.""DocEntry"") ""LastPaymentDate"",
                        -OINV.""U_AMT_FC"",OINV.""DocRate"",OINV.""DocCur"" ""Invoice Currency"",INV1.""U_Style"",
                        OINV.""U_Segments"",-OINV.""U_DBK_Amt"",-OINV.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"" ""Shipping Bill No"",
                        T7.""ImpExpDate"" ""Shipping Bill Date"",
                        -OINV.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(INV12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(INV12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".INV12 WHERE  INV12.""DocEntry"" =OINV.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(INV12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(INV12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".INV12 WHERE  INV12.""DocEntry"" =OINV.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -OINV.""RoundDif"",                      
                        -(Select sum(INV3.""LineTotal"" ) From ""**DB**"".INV3 Where INV3.""DocEntry"" = OINV.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".INV4 T1 Where T1.""DocEntry"" = OINV.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           OINV.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where INV1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          OINV.""WTSum"",
                          INV1.""ItemCode"",
                          INV1.""Dscription"",
                           T3.""ItmsGrpNam"",
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(INV1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -INV1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(INV1.""Quantity"",0) END)* IFNULL(INV1.""Price"",0)) AS ""BasicPrice"",
                          -OINV.""DiscPrcnt"" AS ""Discount Per"",
                        -OINV.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = INV1.""ItemCode"") ""ChapterID"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         INV1.""AcctCode"", 
                         -SUM(IFNULL(INV1.""LineTotal"",0)-IFNULL(INV1.""LineTotal"",0)*OINV.""DiscPrcnt""/100) AS ""Taxable Amount"",
                         INV1.""TaxCode"" AS ""Tax Code"", 
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".INV4 T1 Where T1.""DocEntry""=INV1.""DocEntry"" AND T1.""LineNum""=INV1.""LineNum"" AND T1.""ExpnsCode""='-1') AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType""='-100' AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType"" in ( '-110','-150' )AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(INV4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When OINV.""DocCur"" = 'INR' Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) - (Case When OINV.""DocCur"" = 'INR' Then SUM(INV4.""RvsChrgTax"") Else Sum(INV4.""RvsChrgFC"") End)) ELSE (Case When OINV.""DocCur"" = 'INR' 
                               Then  SUM(INV4.""TaxSum"") Else Sum(INV4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".INV4 WHERE INV4.""DocEntry"" = INV1.""DocEntry"" AND   INV4.""staType"" = '-120'AND INV4.""LineNum""=INV1.""LineNum"" AND 
                        INV4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         OINV.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",INV1.""OcrCode"" ""Department"",INV1.""OcrCode2"" ""Painting Sites"", INV1.""OcrCode3"" ""Assets"", INV1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".OINV  
	                         INNER JOIN ""**DB**"".INV1 ON INV1.""DocEntry"" =OINV.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =OINV.""Series"" 
	                         LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=INV1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=OINV.""CardCode"" AND T1.""Address""=OINV.""ShipToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=OINV.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=INV1.""WhsCode""
                             LEFT OUTER JOIN ""**DB**"".OSLP T6 ON OINV.""SlpCode"" = T6.""SlpCode""
                             LEFT OUTER JOIN ""**DB**"".INV12 T7 ON T7.""DocEntry""=OINV.""DocEntry""
                        WHERE OINV.""DocDate"" >= TO_DATE('[%0]') AND  OINV.""DocDate"" <=TO_DATE('[%1]')  and OINV.""CANCELED""='C'
                        And OINV.""BPLName""= '[%2]'  And OINV.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A)
  		                        GROUP BY OINV.""TransId"",OINV.""CardCode"",OINV.""CardName"",
                        OINV.""Address"",OINV.""Address2"",OINV.""DocDate"",OINV.""DocEntry"",OINV.""ObjType"",NNM1.""SeriesName"",OINV.""DocNum"",OINV.""NumAtCard"",OINV.""DiscPrcnt"",OINV.""DiscSum"",
                        OINV.""DocTotal"",OINV.""RoundDif"",OINV.""Project"",INV1.""LocCode"",OINV.""WTSum"",INV1.""ItemCode"",INV1.""Dscription"",
                        INV1.""Quantity"",INV1.""LineTotal"",INV1.""AcctCode"",INV1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",INV1.""Price"",INV1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        OINV.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",OINV.""CreateDate"",OINV.""DocCur"",INV1.""DocEntry"",T5.""DropShip"", INV1.""TaxCode"",OINV.""BPLName"",T6.""SlpName"",INV1.""OcrCode"",INV1.""OcrCode2"",INV1.""OcrCode3"",INV1.""OcrCode4""
                        ,OINV.""U_Com_Inv_No"",OINV.""U_Com_Inv_Dt"",OINV.""PaidToDate"",OINV.""U_AMT_FC"",OINV.""DocRate"",OINV.""DocCur"" ,INV1.""U_Style"",
                        OINV.""U_Segments"",OINV.""U_DBK_Amt"",OINV.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"",T7.""ImpExpDate""
                        UNION ALL
                        SELECT  ORIN.""BPLName"",T6.""SlpName"",
                        'Ar Credit Memo' ""ItemService"",
                        ORIN.""TransId"",
                        ORIN.""CardCode"",
                        ORIN.""CardName"",
                        replace(ORIN.""Address"",char(13),' ') As ""Billing Address"",
                        (SELECT V1.""Name"" FROM ""**DB**"".RIN12 V0 INNER JOIN ""**DB**"".OCST V1 ON V1.""Code""=V0.""StateB"" AND V1.""Country""=V0.""CountryB"" WHERE V0.""DocEntry""=ORIN.""DocEntry"") AS ""State"",    
                        (SELECT V0.""CityB"" FROM ""**DB**"".RIN12 V0  WHERE V0.""DocEntry""=ORIN.""DocEntry"") AS ""City"",
                        replace(ORIN.""Address2"",char(13),' ') As ""Shipping Address"",
                        (Select MAX(""TaxId0"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORIN.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""PANNo"",
                        (Select MAX(""TaxId11"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORIN.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""TINNo"",
                        (Select MAX(""TaxId3"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORIN.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""ServiceTaxNo"",
                        (Select MAX(""TaxId1"") From ""**DB**"".CRD7 Where CRD7.""CardCode"" =ORIN.""CardCode"" and IFNULL(CRD7.""TaxId0"",'') <> '') as ""CSTNo"",
                        T1.""GSTRegnNo"" AS ""GST Number"",
                             (CASE WHEN IFNULL(T1.""GSTType"",0)=1 THEN 'Regular/TDS/ISD' WHEN IFNULL(T1.""GSTType"",0)=2 THEN 'Casual Taxable Person' WHEN IFNULL(T1.""GSTType"",0)=3 THEN 'Composition Levy' 
	                        WHEN IFNULL(T1.""GSTType"",0)=4  THEN 'Government Department or PSU' WHEN IFNULL(T1.""GSTType"",0)=5 THEN 'Non Resident Taxable Person'
	                        WHEN IFNULL(T1.""GSTType"",0)=6  THEN 'UN Agency or Embassy' ELSE '' END)  AS ""GST Type"", 
                        CAST(ORIN.""DocDate"" AS NVARCHAR) AS ""DocDate"",
                        ORIN.""DocEntry"", 
                        NNM1.""SeriesName"",
                        (CASE WHEN ORIN.""GSTTranTyp""='GA' THEN 'GST Tax Invoice' WHEN ORIN.""GSTTranTyp""='GD' THEN 'GST Debit Memo' ELSE 'Bill Of Supply' END) AS  ""Document Type"",
                        ORIN.""DocNum"" ,
                        ORIN.""NumAtCard"" as ""GST Credit No."", 
                        ORIN.""U_Com_Inv_No"",ORIN.""U_Com_Inv_Dt"",-ORIN.""PaidToDate"",
                        (SELECT  MAX(ORCT.""DocDate"") FROM ""**DB**"".ORIN P JOIN ""**DB**"".RCT2 ON P.""DocEntry"" = RCT2.""DocEntry"" AND RCT2.""InvType"" = 14  JOIN ""**DB**"".ORCT ON RCT2.""DocNum"" = ORCT.""DocEntry"" Where P.""DocEntry""=ORIN.""DocEntry"") ""LastPaymentDate"",
                        -ORIN.""U_AMT_FC"",ORIN.""DocRate"",ORIN.""DocCur"" ""Invoice Currency"",RIN1.""U_Style"",
                        ORIN.""U_Segments"",-ORIN.""U_DBK_Amt"",-ORIN.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"" ""Shipping Bill No"",
                        T7.""ImpExpDate"" ""Shipping Bill Date"",
                        -ORIN.""DocTotal"",
                        (SELECT ""TransCat"" FROM (SELECT DISTINCT IFNULL(RIN12.""TransCat"",'') AS ""TransCat"" ,
                        row_number() OVER (ORDER BY IFNULL(RIN12.""TransCat"",'') )AS ""No""
                        FROM  ""**DB**"".RIN12 WHERE  RIN12.""DocEntry"" =ORIN.""DocEntry"" ) WHERE ""No""=1) ""TransCat"", 
                        (SELECT ""FormNo"" FROM ( SELECT DISTINCT IFNULL(RIN12.""FormNo"",'') AS ""FormNo"" ,
                        row_number() OVER (ORDER BY IFNULL(RIN12.""FormNo"",'') )AS ""No""
                        FROM  ""**DB**"".RIN12 WHERE  RIN12.""DocEntry"" =ORIN.""DocEntry"" ) WHERE ""No""=1) ""fromno"",
                        -ORIN.""RoundDif"",                      
                        -(Select sum(RIN3.""LineTotal"" ) From ""**DB**"".RIN3 Where RIN3.""DocEntry"" = ORIN.""DocEntry"") as ""FreightBaseSum"",
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RIN4 T1 Where T1.""DocEntry"" = ORIN.""DocEntry"" AND T1.""ExpnsCode""<> '-1') AS ""Freight Tax Amount"",
                           ORIN.""Project"",
                          ( Select ""Location"" FROM ""**DB**"".OLCT T1 Where RIN1.""LocCode""=T1.""Code"" ) ""Loc Name"",               
                          ORIN.""WTSum"",
                          RIN1.""ItemCode"",
                          RIN1.""Dscription"",
                           T3.""ItmsGrpNam"", 
                          -( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RIN1.""Quantity"",0) END) ""Quantity"",
                         T2.""SalUnitMsr"",
                          -RIN1.""Price"",
                          -(( CASE WHEN IFNULL(T5.""DropShip"",'N')='Y' THEN 0 ELSE IFNULL(RIN1.""Quantity"",0) END)* IFNULL(RIN1.""Price"",0)) AS ""BasicPrice"",
                          -ORIN.""DiscPrcnt"" AS ""Discount Per"",
                        -ORIN.""DiscSum"" AS ""Disc Amount"",
                         (Select OCHP.""ChapterID"" from ""**DB**"".OITM Inner join ""**DB**"".OCHP On OCHP.""AbsEntry""=oitm.""ChapterID"" Where OITM.""ItemCode"" = RIN1.""ItemCode"") ""ChapterID"",
                        (CASE WHEN T2.""GstTaxCtg""='R' THEN 'Regular' WHEN T2.""GstTaxCtg""='E' THEN 'Exempt' WHEN T2.""GstTaxCtg""='N' THEN 'Nil Rated' ELSE ' 'END) AS ""Tax Category"",
                         RIN1.""AcctCode"", 
                         -SUM(IFNULL(RIN1.""LineTotal"",0)-IFNULL(RIN1.""LineTotal"",0)*ORIN.""DiscPrcnt""/100) AS ""Taxable Amount"",
                         RIN1.""TaxCode"" AS ""Tax Code"", 
                        -(select SUM(T1.""TaxSum"") FROM ""**DB**"".RIN4 T1 Where T1.""DocEntry""=RIN1.""DocEntry"" AND T1.""LineNum""=RIN1.""LineNum"" AND T1.""ExpnsCode""='-1') AS ""Tax Amount"",
                         -IFNULL((SELECT CASE WHEN SUM(RIN4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORIN.""DocCur"" = 'INR' Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) - (Case When ORIN.""DocCur"" = 'INR' Then SUM(RIN4.""RvsChrgTax"") Else Sum(RIN4.""RvsChrgFC"") End)) ELSE (Case When ORIN.""DocCur"" = 'INR' 
                               Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RIN4 WHERE RIN4.""DocEntry"" = RIN1.""DocEntry"" AND   RIN4.""staType""='-100' AND RIN4.""LineNum""=RIN1.""LineNum"" AND 
                        RIN4.""RelateType"" = 1),0) AS CGSTAMNT , 
                          -IFNULL((SELECT CASE WHEN SUM(RIN4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORIN.""DocCur"" = 'INR' Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) - (Case When ORIN.""DocCur"" = 'INR' Then SUM(RIN4.""RvsChrgTax"") Else Sum(RIN4.""RvsChrgFC"") End)) ELSE (Case When ORIN.""DocCur"" = 'INR' 
                               Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RIN4 WHERE RIN4.""DocEntry"" = RIN1.""DocEntry"" AND   RIN4.""staType"" in ( '-110','-150' ) AND RIN4.""LineNum""=RIN1.""LineNum"" AND 
                        RIN4.""RelateType"" = 1),0) AS SGSTAMNT , 
                         -IFNULL((SELECT CASE WHEN SUM(RIN4.""RvsChrgPrc"")!=0 THEN 
                               ((Case When ORIN.""DocCur"" = 'INR' Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) - (Case When ORIN.""DocCur"" = 'INR' Then SUM(RIN4.""RvsChrgTax"") Else Sum(RIN4.""RvsChrgFC"") End)) ELSE (Case When ORIN.""DocCur"" = 'INR' 
                               Then  SUM(RIN4.""TaxSum"") Else Sum(RIN4.""TaxSumFrgn"") End) END 
                        FROM ""**DB**"".RIN4 WHERE RIN4.""DocEntry"" = RIN1.""DocEntry"" AND   RIN4.""staType"" = '-120'AND RIN4.""LineNum""=RIN1.""LineNum"" AND 
                        RIN4.""RelateType"" = 1),0) AS IGSTAMNT, 
                         ORIN.""CreateDate"" AS ""Create Date"",
                         T4.""U_NAME"" AS ""User Name"",RIN1.""OcrCode"" ""Department"",RIN1.""OcrCode2"" ""Painting Sites"", RIN1.""OcrCode3"" ""Assets"", RIN1.""OcrCode4"" ""TPO"" 
                        FROM ""**DB**"".ORIN  
	                         INNER JOIN ""**DB**"".RIN1 ON RIN1.""DocEntry"" =ORIN.""DocEntry""                   
	                         LEFT OUTER join ""**DB**"".NNM1 on NNM1.""Series"" =ORIN.""Series""
	                         LEFT OUTER JOIN ""**DB**"".OITM T2 ON T2.""ItemCode""=RIN1.""ItemCode""
	                         LEFT OUTER JOIN ""**DB**"".OITB T3 ON T3.""ItmsGrpCod""=T2.""ItmsGrpCod""
	                         LEFT OUTER JOIN ""**DB**"".CRD1 T1 ON T1.""CardCode""=ORIN.""CardCode"" AND T1.""Address""=ORIN.""ShipToCode"" AND T1.""AdresType""='B'
	                         LEFT OUTER JOIN ""**DB**"".OUSR T4  ON T4.""USERID""=ORIN.""UserSign2""
	                         LEFT OUTER JOIN ""**DB**"".OWHS T5 ON T5.""WhsCode""=RIN1.""WhsCode""
                             LEFT OUTER JOIN ""**DB**"".OSLP T6 ON ORIN.""SlpCode"" = T6.""SlpCode""
                             LEFT OUTER JOIN ""**DB**"".RIN12 T7 ON T7.""DocEntry""=ORIN.""DocEntry""
                        WHERE ORIN.""DocDate"" >= TO_DATE('[%0]') AND  ORIN.""DocDate"" <=TO_DATE('[%1]') and ORIN.""CANCELED""='N' 
                        And ORIN.""BPLName""= '[%2]' And ORIN.""BPLId"" in (Select A.""BPLId"" From ""**DB**"".USR6 A) 
  		                        GROUP BY ORIN.""TransId"",ORIN.""CardCode"",ORIN.""CardName"",
                        ORIN.""Address"",ORIN.""Address2"",ORIN.""DocDate"",ORIN.""DocEntry"",ORIN.""ObjType"",NNM1.""SeriesName"",ORIN.""DocNum"",ORIN.""NumAtCard"",ORIN.""DiscPrcnt"",ORIN.""DiscSum"",
                        ORIN.""DocTotal"",ORIN.""RoundDif"",ORIN.""Project"",RIN1.""LocCode"",ORIN.""WTSum"",RIN1.""ItemCode"",RIN1.""Dscription"",
                        RIN1.""Quantity"",RIN1.""LineTotal"",RIN1.""AcctCode"",RIN1.""LineNum"", T3.""ItmsGrpNam"", T2.""SalUnitMsr"",RIN1.""Price"",RIN1.""DiscPrcnt"",T1.""GSTRegnNo"",T1.""GSTType"",
                        ORIN.""GSTTranTyp"",T2.""GstTaxCtg"",T4.""U_NAME"",ORIN.""CreateDate"",ORIN.""DocCur"",RIN1.""DocEntry"",T5.""DropShip"", RIN1.""TaxCode"",ORIN.""BPLName"",T6.""SlpName"" ,RIN1.""OcrCode"",RIN1.""OcrCode2"",RIN1.""OcrCode3"",RIN1.""OcrCode4""
                        ,ORIN.""U_Com_Inv_No"",ORIN.""U_Com_Inv_Dt"",ORIN.""PaidToDate"",ORIN.""U_AMT_FC"",ORIN.""DocRate"",ORIN.""DocCur"" ,RIN1.""U_Style"",
                        ORIN.""U_Segments"",ORIN.""U_DBK_Amt"",ORIN.""U_ROSCTL_Amt"",T7.""ImpORExp"",T7.""PortCode"",T7.""ImpExpNo"",T7.""ImpExpDate"" ;
            ";
            finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Companyname);
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //13. OTHERS SALES BOOK REGISTER End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //31. DBK - CLEAR & PENDING  Start     
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable DBKClear_Pending(string FromDate, string Todate, string Segments = null)
        {
            Query = @"SELECT 
             T0.""DocEntry"" as ""Voucher No"",
             T0.""DocDate"", 
             T0.""U_Com_Inv_No"" as ""Invoice No"", 
             T1.""RefDate"" AS ""DBK Receive Date"",
             T0.""CardName"" as ""Buyer"", 
             T0.""U_AMT_FC"" AS ""FoB Amount"",
             T0.""DocRate"" as ""Conv. Rate"",
             CASE WHEN T0.""DocCur"" = 'INR' THEN T0.""DocTotal"" ELSE T0.""DocTotal""*T0.""DocRate"" end as ""FoB as per Book Sales"",
             T0.""NumAtCard"" as ""GST Invoice No"",
             T0.""U_Segments"" as ""Woven/Knitted"",
             T0.""U_Port"" as ""Port"",
             T0.""U_Ship_Bill_No"" as ""SB No"", 
             T0.""U_Ship_Bill_DT"" AS ""SB Date"",
             T0.""U_DBK_Amt"" as ""DBK Amount"",
             T1.""Credit"" as ""DBK Amount Received"",
             CASE WHEN T1.""Credit"" IS NULL THEN 'Pending' ELSE 'Clear' END AS ""Status""
             FROM ""**DB**"".OINV T0
             LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""U_Com_Inv_No"" = T1.""U_Com_Inv_No""
             LEFT JOIN ""**DB**"".OJDT T2 ON T1.""TransId"" = T2.""TransId"" 
             WHERE T0.""DocDate"" >= '[%0]' 
               AND T0.""DocDate"" <= '[%1]'";

            if (Segments == "All")
            {
                Segments = null;
            }
            if (!string.IsNullOrEmpty(Segments))
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
                finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Segments.ToUpper());
            }
            else
            {
                finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate);
            }
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //31. DBK - CLEAR & PENDING End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //32. ROCTL - CLEAR & PENDING  Start     
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable ROSCTLClear_Pending(string FromDate, string Todate, string Segments = null)
        {
            Query = @"SELECT 
                T0.""DocEntry"" as ""Voucher No"", 
                T0.""DocDate"",
                T0.""U_Com_Inv_No"" as ""Invoice No"", 
                T1.""RefDate"" AS ""ROSCTL Receive Date"",
                T0.""CardName"" as ""Buyer"", 
                T0.""U_AMT_FC"" AS ""FoB Amount"",
                T0.""DocRate"" as ""Conv. Rate"",
                CASE WHEN T0.""DocCur"" = 'INR' 
                     THEN T0.""DocTotal"" 
                     ELSE T0.""DocTotal""*T0.""DocRate"" 
                END as ""FoB as per Book Sales"",
                T0.""NumAtCard"" as ""GST Invoice No"",
                T0.""U_Segments"" as ""Woven/Knitted"",
                T0.""U_Port"" as ""Port"",
                T0.""U_Ship_Bill_No"" as ""SB No"", 
                T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                T0.""U_ROSCTL_Amt"" as ""ROSCTL Amount"",
                T1.""Credit"" as ""ROSCTL Amount Received"",
                CASE WHEN T1.""Credit"" IS NULL THEN 'Pending' ELSE 'Clear' END AS ""Status"" 
                FROM ""**DB**"".OINV T0
                LEFT JOIN ""**DB**"".JDT1 T1 ON T0.""U_Com_Inv_No"" = T1.""U_Com_Inv_No""
                LEFT JOIN ""**DB**"".OJDT T2 ON T1.""TransId"" = T2.""TransId"" 
                WHERE T0.""DocDate"" >= '[%0]' 
                  AND T0.""DocDate"" <= '[%1]'"
            ;

            if (Segments == "All")
            {
                Segments = null;
            }

            if (!string.IsNullOrEmpty(Segments))
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
                finalQuery = Query.Replace("[%0]", FromDate)
                                  .Replace("[%1]", Todate)
                                  .Replace("[%2]", Segments.ToUpper());
            }
            else
            {
                finalQuery = Query.Replace("[%0]", FromDate)
                                  .Replace("[%1]", Todate);
            }
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //32. ROCTL - CLEAR & PENDING End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //38. IGST PAYABLE (IMPORT) TAGGING & LEDGER Start       
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public DataTable IGSTPayableImport_Tagging(string FromDate, string Todate, string Segments = null)
        {
            Query = @"SELECT 
                T0.""DocEntry"" as ""Voucher No"", 
                T0.""U_Com_Inv_No"" as ""Invoice No"", 
                T3.""RefDate"" AS ""IGST Receive Date"",
                T0.""CardName"" as ""Buyer"", 
                T0.""U_AMT_FC"" AS ""FoB Amount"",
                T0.""DocRate"" as ""Conv. Rate"",
                CASE WHEN T0.""DocCur"" = 'INR' 
                     THEN T0.""DocTotal"" 
                     ELSE T0.""DocTotal""*T0.""DocRate"" 
                END ""FoB as per Book Sales"",
                T0.""NumAtCard"" as ""GST Invoice No"",
                T0.""U_UNE_REF_DATE"" as ""Date"",
                T0.""U_Port"" as ""Port"",
                T0.""U_Ship_Bill_No"" as ""SB No"", 
                T0.""U_Ship_Bill_DT"" AS ""SB Date"",
                (CASE WHEN T0.""DocCur"" = 'USD' 
                      THEN T0.""DocTotalFC""-T0.""VatSumFC"" + T0.""DiscSumFC"" 
                      ELSE T0.""DocTotal""-T0.""VatSum"" + T0.""DiscSum""  
                END) * T0.""DocRate"" as ""Taxable Value"",
                T2.""Debit"" as ""IGST Amount"",
                T3.""Credit"" as ""IGST Amount Received""
                FROM ""**DB**"".OINV T0
                LEFT JOIN ""**DB**"".OJDT T1 ON T0.""DocNum"" = T1.""BaseRef""
                INNER JOIN ""**DB**"".JDT1 T2 
                       ON T1.""TransId"" = T2.""TransId"" 
                      AND T1.""BaseRef"" = T2.""BaseRef"" 
                      AND T0.""ObjType"" = T2.""TransType""
                LEFT JOIN ""**DB**"".JDT1 T3 ON T0.""U_Com_Inv_No"" = T3.""U_Com_Inv_No""
                WHERE T2.""OrgAccName"" LIKE '%IGST RECEIVABLE%' 
                  AND T0.""DocDate"" >= '[%0]' 
                  AND T0.""DocDate"" <= '[%1]'"
            ;

            if (Segments == "All")
            {
                Segments = null;
            }

            if (!string.IsNullOrEmpty(Segments))
            {
                Query += " AND T0.\"U_Segments\" = '[%2]'";
                finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate).Replace("[%2]", Segments.ToUpper());
            }
            else
            {
                finalQuery = Query.Replace("[%0]", FromDate).Replace("[%1]", Todate);
            }

            Query += @" GROUP BY 
            T0.""DocEntry"",T0.""DocNum"",T0.""U_Com_Inv_No"",T0.""CardName"",T0.""U_AMT_FC"",T0.""DocRate"" ,
            T0.""NumAtCard"",T0.""U_Segments"",T0.""U_Port"",T0.""U_Ship_Bill_No"",T0.""U_Ship_Bill_DT"",
            T2.""Debit"",T3.""RefDate"",T3.""Credit"",T0.""U_UNE_REF_DATE"",T0.""DocCur"",
            T0.""DocTotalFC"",T0.""VatSumFC"",T0.""DiscSumFC"",T0.""DocTotal"",t0.""VatSum"",T0.""DiscSum""";
            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //38. IGST PAYABLE (IMPORT) TAGGING & LEDGER End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //33. PAYMENT LIST Start         
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public DataTable Payment_List(string FromDate, string GroupName, string CompneyName, string Action)
        {
            // Make parameters optional
            if (GroupName == "--Select Company--" || string.IsNullOrWhiteSpace(GroupName))
                GroupName = "";
            if (string.IsNullOrWhiteSpace(CompneyName))
                CompneyName = "";

            string Query = @"
                SELECT 
                    ROW_NUMBER() OVER (ORDER BY ""CardCode"") AS ""Serial Number"",
                    A.""CardCode"", A.""CardName"" AS ""Description"",A.""BpGSTN"",
                    A.""U_PAYBLOCKRES"" ""Payment Blok Reason"",
                    A.""BPLName"", A.""Building"",A.""Block"",A.""City"",A.""ZipCode"",A.""State"",
                    A.""CompnyName"",A.""GroupName"", 
                    SUM(A.""Debit"") ""Debit"",SUM(A.""Credit"")""Credit"", A.""ExtraDays"" ""Credit Days"",
                    SUM(A.""Pending Amount"") ""Payment Due""
                From (
                    SELECT 
                        CASE WHEN T1.""Balance"" > 0 THEN T1.""Balance"" ELSE 0 END AS ""Debit"",
                        CASE WHEN T1.""Balance"" < 0 THEN abs(T1.""Balance"") ELSE 0 END AS ""Credit"", 
                        T0.""DocEntry"", T0.""DocNum"", T0.""CardCode"", T0.""CardName"",
                        T3.""GroupName"",T4.""BpGSTN"",T1.""U_PAYBLOCKRES"", 
                        T0.""NumAtCard"", T0.""DocDate"",T5.""BPLName"", T5.""Building"",T5.""Block"",T5.""City"",T5.""ZipCode"",T6.""Name"" ""State"",
                        T7.""CompnyName"",T0.""U_GST"" AS ""GST Number"",
                        (Select Max(P1.""GSTRegnNo"") 
                         from ""**DB**"".OLCT P1 
                         Where P1.""State""=T5.""State"" And P1.""Country""='IN') ""GST NO."",
                        T0.""DocDueDate"",T2.""ExtraDays"" ,
                        DAYS_BETWEEN(CAST(T0.""DocDate"" as Date),Cast(CURRENT_DATE as Date))""Days Between"",
                        T0.""DocTotal"",
                        (Select P0.""DocTotal""-P0.""PaidSum"" 
                         from ""**DB**"".OPCH P0 
                         LEFT JOIN ""**DB**"".OCRD P1 On P1.""CardCode""=P0.""CardCode""
                         LEFT JOIN ""**DB**"".OCTG P2 On P1.""GroupNum""=P2.""GroupNum"" 
                         Where P0.""DocEntry""=T0.""DocEntry"" 
                           And DAYS_BETWEEN(CAST(P0.""DocDueDate"" as Date),Cast(CURRENT_DATE as Date)) >= 0
                        )""Pending Amount""    
                    FROM ""**DB**"".OPCH T0 
                    LEFT JOIN ""**DB**"".OCRD T1 On T1.""CardCode""=T0.""CardCode""
                    LEFT JOIN ""**DB**"".OCTG T2 On T1.""GroupNum""=T2.""GroupNum""
                    LEFT JOIN ""**DB**"".OCRG T3 On T1.""GroupCode""=T3.""GroupCode""
                    LEFT Join ""**DB**"".PCH12 T4 On T0.""DocEntry""=T4.""DocEntry""
                    LEFT Join ""**DB**"".OBPL T5 On T0.""BPLId"" =T5.""BPLId""
                    LEFT JOIN ""**DB**"".OCST T6 On T6.""Code""=T5.""State"" And T6.""Country""='IN'
                    LEFT JOIN ""**DB**"".OADM T7 On 1=1
                    WHERE T0.""DocStatus""='O' 
                      and T1.""Balance"" < 0 
                      And T0.""DocDate"" <= '[%0]'
                      AND ('[%1]' = '' OR T3.""GroupName"" = '[%1]')
                      AND ('[%2]' = '' OR T5.""BPLName"" = '[%2]')
                )A
                Group By 
                    A.""CardCode"", A.""CardName"",A.""GroupName"",A.""BpGSTN"",A.""U_PAYBLOCKRES"",A.""ExtraDays"",
                    A.""BPLName"", A.""Building"",A.""Block"",A.""City"",A.""ZipCode"",A.""State"",
                    A.""CompnyName"", A.""GST Number"", A.""Credit"", A.""Debit""
                order by  A.""CardName"" 
            ";

            if (Action == "Detail")
            {
                Query = @"
                    SELECT 
                        ROW_NUMBER() OVER (ORDER BY ""CardCode"") AS ""Serial Number"", A.""DocNum"",
                        A.""CardCode"", A.""CardName"" AS ""Description"",A.""BpGSTN"",A.""U_PAYBLOCKRES"" ""Payment Blok Reason"",
                        A.""BPLName"", A.""Building"",A.""Block"",A.""City"",A.""ZipCode"",A.""State"",
                        A.""CompnyName"",A.""GroupName"",
                        SUM(A.""Debit"") ""Debit"",SUM(A.""Credit"")""Credit"", A.""ExtraDays"" ""Credit Days"",
                        SUM(A.""Pending Amount"") ""Payment Due"",A.""U_UNE_REF_NO"", A.""U_UNE_REF_DATE""
                    From (
                        SELECT 
                            CASE WHEN T1.""Balance"" > 0 THEN T1.""Balance"" ELSE 0 END AS ""Debit"",
                            CASE WHEN T1.""Balance"" < 0 THEN abs(T1.""Balance"") ELSE 0 END AS ""Credit"", 
                            T0.""DocEntry"", T0.""DocNum"", T0.""CardCode"", T0.""CardName"",
                            T3.""GroupName"",T4.""BpGSTN"",T1.""U_PAYBLOCKRES"", 
                            T0.""U_UNE_REF_NO"", T0.""U_UNE_REF_DATE"",
                            T0.""NumAtCard"", T0.""DocDate"",T5.""BPLName"", T5.""Building"",T5.""Block"",T5.""City"",T5.""ZipCode"",T6.""Name"" ""State"",
                            T7.""CompnyName"",T0.""U_GST"" AS ""GST Number"",
                            (Select Max(P1.""GSTRegnNo"") 
                             from ""**DB**"".OLCT P1 
                             Where P1.""State""=T5.""State"" And P1.""Country""='IN') ""GST NO."",
                            T0.""DocDueDate"",T2.""ExtraDays"" ,
                            DAYS_BETWEEN(CAST(T0.""DocDate"" as Date),Cast(CURRENT_DATE as Date))""Days Between"",
                            T0.""DocTotal"",
                            (Select P0.""DocTotal""-P0.""PaidSum"" 
                             from ""**DB**"".OPCH P0 
                             LEFT JOIN ""**DB**"".OCRD P1 On P1.""CardCode""=P0.""CardCode""
                             LEFT JOIN ""**DB**"".OCTG P2 On P1.""GroupNum""=P2.""GroupNum"" 
                             Where P0.""DocEntry""=T0.""DocEntry"" 
                               And DAYS_BETWEEN(CAST(P0.""DocDueDate"" as Date),Cast(CURRENT_DATE as Date)) >= 0
                            )""Pending Amount""    
                        FROM ""**DB**"".OPCH T0 
                        LEFT JOIN ""**DB**"".OCRD T1 On T1.""CardCode""=T0.""CardCode""
                        LEFT JOIN ""**DB**"".OCTG T2 On T1.""GroupNum""=T2.""GroupNum""
                        LEFT JOIN ""**DB**"".OCRG T3 On T1.""GroupCode""=T3.""GroupCode""
                        LEFT Join ""**DB**"".PCH12 T4 On T0.""DocEntry""=T4.""DocEntry""
                        LEFT Join ""**DB**"".OBPL T5 On T0.""BPLId"" =T5.""BPLId""
                        LEFT JOIN ""**DB**"".OCST T6 On T6.""Code""=T5.""State"" And T6.""Country""='IN'
                        LEFT JOIN ""**DB**"".OADM T7 On 1=1
                        WHERE T0.""DocStatus""='O' 
                          AND T1.""Balance"" < 0 
                          And T0.""DocDate"" <= '[%0]'
                          AND ('[%1]' = '' OR T3.""GroupName"" = '[%1]')
                          AND ('[%2]' = '' OR T5.""BPLName"" = '[%2]')
                    )A
                    Group By 
                        A.""CardCode"", A.""CardName"",A.""GroupName"",A.""BpGSTN"",A.""U_PAYBLOCKRES"",A.""ExtraDays"",
                        A.""BPLName"", A.""Building"",A.""Block"",A.""City"",A.""ZipCode"",A.""State"",
                        A.""CompnyName"", A.""GST Number"", A.""Credit"", A.""Debit"", A.""DocNum"",A.""U_UNE_REF_NO"", A.""U_UNE_REF_DATE""
                    order by  A.""CardName"" 
                ";
            }

            string finalQuery = Query
                .Replace("[%0]", FromDate)
                .Replace("[%1]", GroupName)
                .Replace("[%2]", CompneyName);

            DataTable dt = _con.SapExecuteQryDataTable(finalQuery);
            return dt;
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- 
        //33. PAYMENT LIST End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //40. CHEQUE STATUS Start         
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- 
        public DataTable ChequeStatus(string FromDate, string Todate)
        {
            Query = @$"
                    SELECT T0.""BPLName"", T1.""CardCode"",
                    T0.""CardName"",T0.""DocNum"", T0.""DocDate"",
                    T3.""AcctName"" ""Bank"",T2.""CheckNum"",
                    T0.""DocDate"" ""Cheque Date"",T0.""CheckSum"",
                    T0.""U_CHISSUEDT"", T0.""U_CHCLEARDT"", T0.""U_COLLECTBY"", T0.""U_COLLECTCNO""
                    FROM ""**DB**"".OVPM T0 
                    LEFT OUTER JOIN ""**DB**"".OCRD T1 ON T0.""CardCode"" = T1.""CardCode"" 
                    INNER JOIN ""**DB**"".VPM1 T2 ON T0.""DocEntry"" = T2.""DocNum""
                    Inner Join ""**DB**"".OACT T3 On T2.""CheckAct""=T3.""AcctCode""
                    WHERE T0.""DocDate"" >= '{FromDate}' AND  T0.""DocDate"" <= '{Todate}' and 
                    T0.""Canceled""='N' And  T0.""CheckSum"" >0.0;
            ";
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //40. CHEQUE STATUS End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //41. balance confirmation letter Start         
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- 
        public DataTable ConfirmationLetter(string FromDate, string CardName, string CompneyName)
        {
            Query = @$"SELECT 
                    t1.""ShortName"", 
                    SUM(t1.""Debit"") - SUM(t1.""Credit"") AS ""Balance"",
                    t4.""BPLName"",
                    t2.""CardName"",
                    t2.""Address"",
                    t3.""TaxId0"" AS ""PAN No"",
                    t4.""U_GSTIN""
                FROM ""**DB**"".OJDT t0
                LEFT JOIN ""**DB**"".JDT1 t1 ON t0.""TransId"" = t1.""TransId""
                LEFT JOIN ""**DB**"".OCRD t2 ON t1.""ShortName"" = t2.""CardCode""
                LEFT JOIN ""**DB**"".OBPL t4 ON t1.""BPLId"" = t4.""BPLId""
                LEFT JOIN (
                    SELECT ""CardCode"", MAX(""TaxId0"") AS ""TaxId0"" 
                    FROM ""**DB**"".CRD7 
                    GROUP BY ""CardCode""
                ) t3 ON t2.""CardCode"" = t3.""CardCode""
                WHERE 
                    (t1.""ShortName"" LIKE 'V%' OR t1.""ShortName"" LIKE 'C%')
                    AND t1.""RefDate"" <= '{FromDate}'
                    AND t2.""CardName"" = '{CardName}'
                    AND t4.""BPLName"" = '{CompneyName}'
                GROUP BY 
                    t1.""ShortName"", 
                    t4.""BPLName"", 
                    t2.""CardName"", 
                    t2.""Address"", 
                    t3.""TaxId0"", 
                    t4.""U_GSTIN""
                ORDER BY 
                    t1.""ShortName"";"
            ;
            DataTable dt = _con.SapExecuteQryDataTable(Query);
            return dt;
        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //41. balance confirmation letter End   
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    }
}
