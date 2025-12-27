using System.Data;

namespace DBlayer
{
    public class PostData_DL
    {
        private readonly ConnectionClass _Connection;
        string Query = @"";

        public PostData_DL(ConnectionClass connection)
        {
            _Connection = connection;
        }

        public async Task<int> PostDataIncomingPayment(DataTable dataTable)
        {
            int insertedCount = 0;
            double checkSum = 0;
            int LineNo = 0;
            int DocRef = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                if (row["SumApplied"] != DBNull.Value)
                {
                    checkSum += Convert.ToDouble(row["SumApplied"]);
                }
            }

            object DocRate = DBNull.Value;
            if (dataTable.Rows.Count > 0)
            {
                DocRate = dataTable.Rows[0]["DocRate"] ?? DBNull.Value;
            }

            string query = @"select max (DocRef) AS DocRef from SAP_IncomingDrafts";
            DocRef = await _Connection.ExecuteScalar(query);
            DocRef += 1;
            foreach (DataRow row in dataTable.Rows)
            {
                string bplIdAndInvoiceDocQuery = @$"
                                SELECT 
                                    BPL_IDAssignedToInvoice AS BplID, 
                                    Invoice_DocEntry AS DocEntry 
                                FROM Sap_AR_Invoice
                                WHERE NumAtCard = '{row["GSTInvNo"]}'"
                ;

                DataTable bplDt = await _Connection.ExecuteQuerySelect(bplIdAndInvoiceDocQuery);

                int bplID = 0;
                int docEntry = 0;

                if (bplDt.Rows.Count > 0)
                {
                    bplID = Convert.ToInt32(bplDt.Rows[0]["BplID"]);
                    docEntry = Convert.ToInt32(bplDt.Rows[0]["DocEntry"]);
                }

                query = @"
                            INSERT INTO SAP_IncomingDrafts 
                            ( DocType, DocDate, CardCode, U_GSTInvNo, DocCurrency, DocRate, Remarks, 
                              AppliedFC, SumApplied, JournalRemarks, TaxDate, SapStatus, LineNum, AccountNum, 
                              DocEntry, BPLID,InvoiceType,[CheckSum],DocObjectCode,DocRef)

                            VALUES 
                            ( @DocType, @DocDate, @CardCode, @U_GSTInvNo, @DocCurrency, @DocRate, @Remarks,
                              @AppliedFC, @SumApplied, @JournalRemarks, @TaxDate, @SapStatus, @LineNum, @AccountNum, 
                              @DocEntry, @BPLID,@InvoiceType,@CheckSum,@DocObjectCode,@DocRef)"
                ;

                var parameters = new Dictionary<string, object>
                {
                    { "@DocType", "rCustomer" },
                    { "@DocDate", TryParseDate(row["DocDate"])},
                    { "@CardCode", row["CardCode"] ?? DBNull.Value },
                    { "@U_GSTInvNo", row["GSTInvNo"] ?? DBNull.Value },
                    { "@DocCurrency", row["DocCurrency"] ?? DBNull.Value },
                    { "@DocRate", DocRate },
                    { "@Remarks", row["Remarks"] ?? DBNull.Value },
                    { "@JournalRemarks", row["Remarks"] ?? DBNull.Value },
                    { "@AppliedFC", row["AppliedFC"] ?? DBNull.Value },
                    { "@SumApplied", row["SumApplied"] ?? DBNull.Value },
                    { "@TaxDate", TryParseDate(row["DocDate"]) },
                    { "@SapStatus", 1 },
                    { "@LineNum", LineNo },
                    { "@AccountNum", "50200066119975" },
                    { "@DocEntry", docEntry },
                    { "@BPLID", bplID },
                    { "@InvoiceType", "it_Invoice" },
                    { "@CheckSum", checkSum},
                    { "@DocObjectCode", "bopot_IncomingPayments"},
                    { "@DocRef", DocRef},
                };
                LineNo += 1;
                insertedCount += await _Connection.ExecuteNonQueryAsync(query, parameters);
            }
            return insertedCount;
        }

        public async Task<int> PostDataDBK(DataTable dataTable)
        {
            try
            {
                int insertedCount = 0;
                double checkSum = 0;
                int LineNo = 0;
                int DocRef = 0;

                foreach (DataRow row in dataTable.Rows)
                {
                    if (row["SumApplied"] != DBNull.Value)
                    {
                        checkSum += Convert.ToDouble(row["SumApplied"]);
                    }
                }

                object DocRate = DBNull.Value;
                if (dataTable.Rows.Count > 0)
                {
                    DocRate = dataTable.Rows[0]["DocRate"] ?? DBNull.Value;
                }

                string query = @"select max (DocRef) AS DocRef from SAP_IncomingDrafts";
                DocRef = await _Connection.ExecuteScalar(query);
                DocRef += 1;
                foreach (DataRow row in dataTable.Rows)
                {
                    string bplIdAndInvoiceDocQuery = @$"
                                SELECT 
                                    BPL_IDAssignedToInvoice AS BplID, 
                                    Invoice_DocEntry AS DocEntry 
                                FROM Sap_AR_Invoice
                                WHERE NumAtCard = '{row["GSTInvNo"]}'"
                    ;

                    DataTable bplDt = await _Connection.ExecuteQuerySelect(bplIdAndInvoiceDocQuery);

                    int bplID = 0;
                    int docEntry = 0;

                    if (bplDt.Rows.Count > 0)
                    {
                        bplID = Convert.ToInt32(bplDt.Rows[0]["BplID"]);
                        docEntry = Convert.ToInt32(bplDt.Rows[0]["DocEntry"]);
                    }

                    query = @"
                            INSERT INTO SAP_IncomingDrafts 
                            ( DocType, DocDate, CardCode, U_GSTInvNo, DocCurrency, DocRate, Remarks, 
                              SumApplied, JournalRemarks, TaxDate, SapStatus, LineNum, AccountNum, 
                              DocEntry, BPLID,InvoiceType,[CheckSum],DocObjectCode,DocRef)

                            VALUES 
                            ( @DocType, @DocDate, @CardCode, @U_GSTInvNo, @DocCurrency, @DocRate, @Remarks,
                              @SumApplied, @JournalRemarks, @TaxDate, @SapStatus, @LineNum, @AccountNum, 
                              @DocEntry, @BPLID,@InvoiceType,@CheckSum,@DocObjectCode,@DocRef)"
                    ;

                    var parameters = new Dictionary<string, object>
                    {
                        { "@DocType", "rCustomer" },
                        { "@DocDate", TryParseDate(row["DocDate"])},
                        { "@CardCode", row["CardCode"] ?? DBNull.Value },
                        { "@U_GSTInvNo", row["GSTInvNo"] ?? DBNull.Value },
                        { "@DocCurrency", row["DocCurrency"] ?? DBNull.Value },
                        { "@DocRate", DocRate },
                        { "@Remarks", row["Remarks"] ?? DBNull.Value },
                        { "@JournalRemarks", row["Remarks"] ?? DBNull.Value },
                        //{ "@AppliedFC", row["AppliedFC"] ?? DBNull.Value },
                        { "@SumApplied", row["SumApplied"] ?? DBNull.Value },
                        { "@TaxDate", TryParseDate(row["DocDate"]) },
                        { "@SapStatus", 1 },
                        { "@LineNum", LineNo },
                        { "@AccountNum", "50200066119975" },
                        { "@DocEntry", docEntry },
                        { "@BPLID", bplID },
                        { "@InvoiceType", "it_Invoice" },
                        { "@CheckSum", checkSum},
                        { "@DocObjectCode", "bopot_IncomingPayments"},
                        { "@DocRef", DocRef},
                    };
                    LineNo += 1;
                    insertedCount += await _Connection.ExecuteNonQueryAsync(query, parameters);
                }
                return insertedCount;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> PostDataROSCTL(DataTable dataTable)
        {
            int insertedCount = 0;
            double checkSum = 0;
            int LineNo = 0;
            int DocRef = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                if (row["SumApplied"] != DBNull.Value)
                {
                    checkSum += Convert.ToDouble(row["SumApplied"]);
                }
            }

            object DocRate = DBNull.Value;
            if (dataTable.Rows.Count > 0)
            {
                DocRate = dataTable.Rows[0]["DocRate"] ?? DBNull.Value;
            }

            string query = @"select max (DocRef) AS DocRef from SAP_IncomingDrafts";
            DocRef = await _Connection.ExecuteScalar(query);
            DocRef += 1;
            foreach (DataRow row in dataTable.Rows)
            {
                string bplIdAndInvoiceDocQuery = @$"
                                SELECT 
                                    BPL_IDAssignedToInvoice AS BplID, 
                                    Invoice_DocEntry AS DocEntry 
                                FROM Sap_AR_Invoice
                                WHERE NumAtCard = '{row["GSTInvNo"]}'"
                ;

                DataTable bplDt = await _Connection.ExecuteQuerySelect(bplIdAndInvoiceDocQuery);

                int bplID = 0;
                int docEntry = 0;

                if (bplDt.Rows.Count > 0)
                {
                    bplID = Convert.ToInt32(bplDt.Rows[0]["BplID"]);
                    docEntry = Convert.ToInt32(bplDt.Rows[0]["DocEntry"]);
                }

                query = @"
                            INSERT INTO SAP_IncomingDrafts 
                            ( DocType, DocDate, CardCode, U_GSTInvNo, DocCurrency, DocRate, Remarks, 
                              SumApplied, JournalRemarks, TaxDate, SapStatus, LineNum, AccountNum, 
                              DocEntry, BPLID,InvoiceType,[CheckSum],DocObjectCode,DocRef)

                            VALUES 
                            ( @DocType, @DocDate, @CardCode, @U_GSTInvNo, @DocCurrency, @DocRate, @Remarks,
                              @SumApplied, @JournalRemarks, @TaxDate, @SapStatus, @LineNum, @AccountNum, 
                              @DocEntry, @BPLID,@InvoiceType,@CheckSum,@DocObjectCode,@DocRef)"
                ;

                var parameters = new Dictionary<string, object>
                {
                    { "@DocType", "rCustomer" },
                    { "@DocDate", TryParseDate(row["DocDate"])},
                    { "@CardCode", row["CardCode"] ?? DBNull.Value },
                    { "@U_GSTInvNo", row["GSTInvNo"] ?? DBNull.Value },
                    { "@DocCurrency", row["DocCurrency"] ?? DBNull.Value },
                    { "@DocRate", DocRate },
                    { "@Remarks", row["Remarks"] ?? DBNull.Value },
                    { "@JournalRemarks", row["Remarks"] ?? DBNull.Value },
                    //{ "@AppliedFC", row["AppliedFC"] ?? DBNull.Value },
                    { "@SumApplied", row["SumApplied"] ?? DBNull.Value },
                    { "@TaxDate", TryParseDate(row["DocDate"]) },
                    { "@SapStatus", 1 },
                    { "@LineNum", LineNo },
                    { "@AccountNum", "50200066119975" },
                    { "@DocEntry", docEntry },
                    { "@BPLID", bplID },
                    { "@InvoiceType", "it_Invoice" },
                    { "@CheckSum", checkSum},
                    { "@DocObjectCode", "bopot_IncomingPayments"},
                    { "@DocRef", DocRef},
                };
                LineNo += 1;
                insertedCount += await _Connection.ExecuteNonQueryAsync(query, parameters);
            }
            return insertedCount;
        }

        public async Task<int> PostDataIGST(DataTable dataTable)
        {
            int insertedCount = 0;
            double checkSum = 0;
            int LineNo = 0;
            int DocRef = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                if (row["SumApplied"] != DBNull.Value)
                {
                    checkSum += Convert.ToDouble(row["SumApplied"]);
                }
            }

            object DocRate = DBNull.Value;
            if (dataTable.Rows.Count > 0)
            {
                DocRate = dataTable.Rows[0]["DocRate"] ?? DBNull.Value;
            }

            string query = @"select max (DocRef) AS DocRef from SAP_IncomingDrafts";
            DocRef = await _Connection.ExecuteScalar(query);
            DocRef += 1;
            foreach (DataRow row in dataTable.Rows)
            {
                string bplIdAndInvoiceDocQuery = @$"
                                SELECT 
                                    BPL_IDAssignedToInvoice AS BplID, 
                                    Invoice_DocEntry AS DocEntry 
                                FROM Sap_AR_Invoice
                                WHERE NumAtCard = '{row["GSTInvNo"]}'"
                ;

                DataTable bplDt = await _Connection.ExecuteQuerySelect(bplIdAndInvoiceDocQuery);

                int bplID = 0;
                int docEntry = 0;

                if (bplDt.Rows.Count > 0)
                {
                    bplID = Convert.ToInt32(bplDt.Rows[0]["BplID"]);
                    docEntry = Convert.ToInt32(bplDt.Rows[0]["DocEntry"]);
                }

                query = @"
                            INSERT INTO SAP_IncomingDrafts 
                            ( DocType, DocDate, CardCode, U_GSTInvNo, DocCurrency, DocRate, Remarks, 
                              SumApplied, JournalRemarks, TaxDate, SapStatus, LineNum, AccountNum, 
                              DocEntry, BPLID,InvoiceType,[CheckSum],DocObjectCode,DocRef)

                            VALUES 
                            ( @DocType, @DocDate, @CardCode, @U_GSTInvNo, @DocCurrency, @DocRate, @Remarks,
                              @SumApplied, @JournalRemarks, @TaxDate, @SapStatus, @LineNum, @AccountNum, 
                              @DocEntry, @BPLID,@InvoiceType,@CheckSum,@DocObjectCode,@DocRef)"
                ;

                var parameters = new Dictionary<string, object>
                {
                    { "@DocType", "rCustomer" },
                    { "@DocDate", TryParseDate(row["DocDate"])},
                    { "@CardCode", row["CardCode"] ?? DBNull.Value },
                    { "@U_GSTInvNo", row["GSTInvNo"] ?? DBNull.Value },
                    { "@DocCurrency", row["DocCurrency"] ?? DBNull.Value },
                    { "@DocRate", DocRate },
                    { "@Remarks", row["Remarks"] ?? DBNull.Value },
                    { "@JournalRemarks", row["Remarks"] ?? DBNull.Value },
                    //{ "@AppliedFC", row["AppliedFC"] ?? DBNull.Value },
                    { "@SumApplied", row["SumApplied"] ?? DBNull.Value },
                    { "@TaxDate", TryParseDate(row["DocDate"]) },
                    { "@SapStatus", 1 },
                    { "@LineNum", LineNo },
                    { "@AccountNum", "50200066119975" },
                    { "@DocEntry", docEntry },
                    { "@BPLID", bplID },
                    { "@InvoiceType", "it_Invoice" },
                    { "@CheckSum", checkSum},
                    { "@DocObjectCode", "bopot_IncomingPayments"},
                    { "@DocRef", DocRef},
                };
                LineNo += 1;
                insertedCount += await _Connection.ExecuteNonQueryAsync(query, parameters);
            }
            return insertedCount;
        }

        private object TryParseDate(object value)
        {
            if (value == null || value == DBNull.Value) return DBNull.Value;

            DateTime parsed;
            if (DateTime.TryParse(value.ToString(), out parsed))
                return parsed;

            return DBNull.Value;
        }
    }
}
