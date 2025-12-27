using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Sap.Data.Hana;
using System.Data;

namespace DBlayer
{
    /// <summary>
    /// Generic database connection class that provides methods for SQL Server and SAP HANA database operations
    /// Supports both SQL Server and SAP HANA connections with comprehensive error handling and logging
    /// </summary>
    public class ConnectionClass(IConfiguration configuration)
    {
        // Connection strings retrieved from configuration
        private readonly string _Connectionstring = configuration.GetConnectionString("DefaultConnection");
        private readonly string _SapConnectionstring = configuration.GetConnectionString("SapConnection");
        private readonly string _SapDB = configuration["Apisettings:SapDB"];

        // Thread-safe lock object for file logging operations
        private static readonly object lockObject = new object();

        /// <summary>
        /// Logs exceptions and errors to a daily log file in the LogManager directory
        /// Thread-safe implementation with automatic directory creation and daily file rotation
        /// </summary>
        /// <param name="text">Error message or exception details to log</param>

        public void ExceptionLogs(string text)
        {
            try
            {
                string basePath = Path.Combine(Directory.GetCurrentDirectory(), "LogManager");
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }
                string currentDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                string logFilePath = Path.Combine(basePath, $"LogManager_{currentDate}.txt");
                string logMessage = $"{DateTime.UtcNow:yyyy/MM/dd HH:mm:ss} : {text}{Environment.NewLine}";
                lock (lockObject)
                {
                    File.AppendAllText(logFilePath, logMessage);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Logging failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Executes a stored procedure asynchronously and returns results as DataTable
        /// Supports parameterized queries with comprehensive error handling
        /// </summary>
        /// <param name="procedureName">Name of the stored procedure to execute</param>
        /// <param name="parameters">Optional dictionary of parameter names and values</param>
        /// <returns>DataTable containing the query results</returns>

        public async Task<DataTable> ExecuteProcedureAsync(string procedureName, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        using (var dataAdapter = new SqlDataAdapter(cmd))
                        {
                            var dataTable = new DataTable();
                            dataAdapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    ExceptionLogs($"SQL Error: {sqlEx.Message}, Procedure: {procedureName}, StackTrace: {sqlEx.StackTrace}");
                    throw new ApplicationException($"Error while executing procedure: {procedureName}", sqlEx);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"General Error: {ex.Message}, Procedure: {procedureName}, StackTrace: {ex.StackTrace}");
                    throw new ApplicationException($"Unexpected error while executing procedure: {procedureName}", ex);
                }
            }
        }

        /// <summary>
        /// Executes a stored procedure with SQL parameters and returns DataSet (synchronous)
        /// Legacy method for compatibility with existing code
        /// </summary>
        /// <param name="parameters">List of SQL parameters</param>
        /// <param name="procedure">Stored procedure name</param>
        /// <returns>DataSet containing multiple result tables</returns>

        public DataSet ExecuteDataset(List<SqlParameter> parameters, string procedure)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_Connectionstring))
                using (SqlCommand cmd = new SqlCommand(procedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            if (p.Value != null)
                            {
                                cmd.Parameters.Add(p);
                            }
                        }
                    }
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
            }
            catch (HanaException ex)
            {
                ExceptionLogs(ex.Message.ToString());
                throw ex;
            }
            catch (Exception ex)
            {
                ExceptionLogs(ex.Message.ToString());
                throw ex;
            }
        }

        /// <summary>
        /// Executes non-query operations (INSERT, UPDATE, DELETE) asynchronously
        /// Returns the number of affected rows
        /// </summary>
        /// <param name="query">SQL query to execute</param>
        /// <param name="parameters">Optional parameters dictionary</param>
        /// <returns>Number of affected rows</returns>

        public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await connection.OpenAsync();
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var item in parameters)
                            {
                                cmd.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                            }
                        }
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
                catch (SqlException sqlEx)
                {
                    ExceptionLogs($"Error in Get Brand OverView Data API (getbrandoverview): {sqlEx.Message}, Track and Trace: {sqlEx.StackTrace}");
                    throw new ApplicationException("An SQL error occurred.", sqlEx);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"Error in Get Brand OverView Data API (getbrandoverview): {ex.Message}, Track and Trace: {ex.StackTrace}");
                    throw new ApplicationException("An unexpected error occurred.", ex);
                }
            }
        }

        /// <summary>
        /// Executes scalar queries (queries returning single values like COUNT, SUM, etc.)
        /// Returns integer result or 0 if null/empty
        /// </summary>
        /// <param name="Query">SQL query to execute</param>
        /// <param name="parameters">Optional parameters dictionary</param>
        /// <returns>Integer result of the scalar query</returns>

        public async Task<int> ExecuteScalar(string Query, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(Query, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        var result = await cmd.ExecuteScalarAsync();
                        return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (SqlException sqlEX)
                {
                    ExceptionLogs($"{sqlEX.Message}, \n {sqlEX.StackTrace}");
                    throw new ApplicationException($"Error While Executing Query: {Query}", sqlEX);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"{ex.Message}");
                    throw new ApplicationException($"Error :{ex.Message}");
                }
            }
        }

        /// <summary>
        /// Executes SELECT queries asynchronously and returns results as DataTable
        /// Handles parameterized queries with comprehensive error handling
        /// </summary>
        /// <param name="query">SELECT SQL query to execute</param>
        /// <param name="parameters">Optional parameters dictionary</param>
        /// <returns>DataTable containing query results</returns>

        public async Task<DataTable> ExecuteQuerySelect(string query, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            var dataTable = new DataTable();
                            dataTable.Load(reader);
                            return dataTable;
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    ExceptionLogs($"SQL Error: {sqlEx.Message}, \n StackTrace: {sqlEx.StackTrace}");
                    throw new ApplicationException($"Error while executing query: {query}", sqlEx);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"General Error: {ex.Message}, StackTrace: {ex.StackTrace}");
                    throw new ApplicationException($"Unexpected error while executing query: {query}", ex);
                }
            }
        }

        /// <summary>
        /// Executes Query for non-query operations (INSERT, UPDATE, DELETE) asynchronously
        /// Returns the number of affected rows
        /// </summary>
        /// <param name="query">Sql Query to execute</param>
        /// <param name="parameters">Optional parameters dictionary</param>
        /// <returns>return true or false in the result</returns>

        public async Task<bool> ExecuteInsertUpdateDeleteQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (var connection = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await connection.OpenAsync();
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var item in parameters)
                            {
                                cmd.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                            }
                        }
                        await cmd.ExecuteNonQueryAsync();
                        return true;
                    }
                }
                catch (SqlException sqlEx)
                {
                    ExceptionLogs($"Error in Get Brand OverView Data API (getbrandoverview): {sqlEx.Message}, Track and Trace: {sqlEx.StackTrace}");
                    throw new ApplicationException("An SQL error occurred.", sqlEx);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"Error in Get Brand OverView Data API (getbrandoverview): {ex.Message}, Track and Trace: {ex.StackTrace}");
                    throw new ApplicationException("An unexpected error occurred.", ex);
                }
            }
        }

        /// <summary>
        /// Executes stored procedure for non-query operations (INSERT, UPDATE, DELETE) asynchronously
        /// Returns the number of affected rows
        /// </summary>
        /// <param name="procedureName">Name of stored procedure to execute</param>
        /// <param name="parameters">Optional parameters dictionary</param>
        /// <returns>Number of rows affected by the operation</returns>

        public async Task<int> ExecuteProcedureNonQueryAsync(string procedureName, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_Connectionstring))
            {
                try
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        return rowsAffected;
                    }
                }
                catch (SqlException sqlEx)
                {
                    ExceptionLogs($"SQL Error: {sqlEx.Message}, Procedure: {procedureName}, StackTrace: {sqlEx.StackTrace}");
                    throw new ApplicationException($"Error while executing procedure: {procedureName}", sqlEx);
                }
                catch (Exception ex)
                {
                    ExceptionLogs($"General Error: {ex.Message}, Procedure: {procedureName}, StackTrace: {ex.StackTrace}");
                    throw new ApplicationException($"Unexpected error while executing procedure: {procedureName}", ex);
                }
            }
        }

        /// <summary>
        /// Executes SAP HANA stored procedure and returns results as DataTable
        /// Uses SAP HANA connection with SQL parameters (legacy compatibility)
        /// </summary>
        /// <param name="parameters">List of SQL parameters</param>
        /// <param name="procedure">SAP HANA stored procedure name</param>
        /// <returns>DataTable containing procedure results</returns>

        public DataTable SapExecuteProcDataTable(List<SqlParameter> parameters, string procedure)
        {
            try
            {
                using (HanaConnection conn = new HanaConnection(_SapConnectionstring))
                using (HanaCommand cmd = new HanaCommand(procedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add non-null parameters
                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            if (p.Value != null)
                            {
                                cmd.Parameters.Add(p);
                            }
                        }
                    }

                    HanaDataAdapter adapter = new HanaDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (HanaException Hnex)
            {
                ExceptionLogs($"SQL Error: {Hnex.Message}, Procedure: {procedure}, StackTrace: {Hnex.StackTrace}");
                throw new ApplicationException($"Error while executing procedure: {procedure}", Hnex);
            }
            catch (Exception ex)
            {
                ExceptionLogs($"General Error: {ex.Message}, Procedure: {procedure}, StackTrace: {ex.StackTrace}");
                throw new ApplicationException($"Unexpected error while executing procedure: {procedure}", ex);
            }
        }

        /// <summary>
        /// Executes SAP HANA stored procedure and returns results as DataSet
        /// Supports multiple result sets from SAP HANA procedures
        /// </summary>
        /// <param name="parameters">List of SQL parameters</param>
        /// <param name="procedure">SAP HANA stored procedure name</param>
        /// <returns>DataSet containing multiple result tables</returns>

        public DataSet SapExecuteProcDataset(List<SqlParameter> parameters, string procedure)
        {
            try
            {
                using (HanaConnection conn = new HanaConnection(_SapConnectionstring))
                using (HanaCommand cmd = new HanaCommand(procedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add non-null parameters
                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            if (p.Value != null)
                            {
                                cmd.Parameters.Add(p);
                            }
                        }
                    }

                    HanaDataAdapter adapter = new HanaDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
            }
            catch (HanaException Hnex)
            {
                ExceptionLogs($"SQL Error: {Hnex.Message}, Procedure: {procedure}, StackTrace: {Hnex.StackTrace}");
                throw new ApplicationException($"Error while executing procedure: {procedure}", Hnex);
            }
            catch (Exception ex)
            {
                ExceptionLogs($"General Error: {ex.Message}, Procedure: {procedure}, StackTrace: {ex.StackTrace}");
                throw new ApplicationException($"Unexpected error while executing procedure: {procedure}", ex);
            }
        }

        /// <summary>
        /// Executes SAP HANA query with dynamic database name replacement
        /// Replaces **DB** placeholder with actual SAP database name from configuration
        /// Includes comprehensive error handling for various database exception types
        /// </summary>
        /// <param name="sapQuery">SAP HANA query with **DB** placeholder for database name</param>
        /// <returns>DataTable containing query results, empty table on error</returns>

        public DataTable SapExecuteQryDataTable(string sapQuery)
        {
            DataTable dt = new DataTable();

            try
            {
                if (string.IsNullOrEmpty(sapQuery))
                {
                    ExceptionLogs("SAP Query parameter cannot be null or empty");
                    return dt;
                }
                if (string.IsNullOrEmpty(_SapDB))
                {
                    ExceptionLogs("SAP Database name is not configured");
                    return dt;
                }
                if (string.IsNullOrEmpty(_SapConnectionstring))
                {
                    ExceptionLogs("SAP Connection string is not configured");
                    return dt;
                }

                string finalQuery = sapQuery.Replace("**DB**", _SapDB);
                using (HanaConnection conn = new HanaConnection(_SapConnectionstring))
                {
                    conn.Open();
                    using (HanaCommand cmd = new HanaCommand(finalQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (HanaDataAdapter adapter = new HanaDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                return dt;
            }
            catch (HanaException hanaEx)
            {
                string errorMsg = $"SAP HANA Database Error: {hanaEx.Message} | Error Code: {hanaEx.ErrorCode}";
                ExceptionLogs(errorMsg);
                return dt;
            }
            catch (SqlException sqlEx)
            {
                string errorMsg = $"SQL Database Error: {sqlEx.Message} | Error Number: {sqlEx.Number} | Severity: {sqlEx.Class}";
                ExceptionLogs(errorMsg);
                return dt;
            }
            catch (InvalidOperationException invOpEx)
            {
                string errorMsg = $"Database Operation Error: {invOpEx.Message}";
                ExceptionLogs(errorMsg);
                return dt;
            }
            catch (TimeoutException timeoutEx)
            {
                string errorMsg = $"Database Timeout Error: {timeoutEx.Message}";
                ExceptionLogs(errorMsg);
                return dt;
            }
            catch (Exception ex)
            {
                string errorMsg = $"General Error in SapExecuteQryDataTable: {ex.Message} | Inner Exception: {ex.InnerException?.Message}";
                ExceptionLogs(errorMsg);
                return dt;
            }
            finally
            {
                if (dt != null && dt.Rows.Count == 0)
                {
                    ExceptionLogs($"No data returned for query");
                }
            }
        }

        /// <summary>
        /// Executes SAP HANA query with dynamic database name replacement
        /// Returns exact database results or throws exact database exceptions
        /// </summary>
        /// <param name="sapQuery">SAP HANA query with **DB** placeholder for database name</param>
        /// <returns>DataTable containing query results, throws exception on error</returns>
        public DataTable AnalyzerQuery(string sapQuery)
        {
            DataTable dt = new DataTable();

            try
            {
                if (string.IsNullOrEmpty(sapQuery))
                {
                    throw new ArgumentException("Query cannot be null or empty");
                }
                if (string.IsNullOrEmpty(_SapDB))
                {
                    throw new InvalidOperationException("SAP Database name is not configured");
                }
                if (string.IsNullOrEmpty(_SapConnectionstring))
                {
                    throw new InvalidOperationException("SAP Connection string is not configured");
                }
                string finalQuery = sapQuery.Replace("**DB**", _SapDB);
                string Query = finalQuery.Replace("\"\"", "\"");

                using (HanaConnection conn = new HanaConnection(_SapConnectionstring))
                {
                    conn.Open();
                    using (HanaCommand cmd = new HanaCommand(Query, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (HanaDataAdapter adapter = new HanaDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                ExceptionLogs($"Query executed successfully. Rows returned: {dt.Rows.Count}");
                return dt;
            }
            catch (HanaException hanaEx)
            {
                ExceptionLogs($"SAP HANA Error: {hanaEx.Message} | Error Code: {hanaEx.ErrorCode}");
                throw new Exception($"SAP HANA Error {hanaEx.ErrorCode}: {hanaEx.Message}");
            }
            catch (SqlException sqlEx)
            {
                ExceptionLogs($"SQL Error: {sqlEx.Message} | Error Number: {sqlEx.Number}");
                throw new Exception($"SQL Error {sqlEx.Number}: {sqlEx.Message}");
            }
            catch (InvalidOperationException invOpEx)
            {
                ExceptionLogs($"Configuration Error: {invOpEx.Message}");
                throw invOpEx;
            }
            catch (ArgumentException argEx)
            {
                ExceptionLogs($"Parameter Error: {argEx.Message}");
                throw argEx;
            }
            catch (TimeoutException timeoutEx)
            {
                ExceptionLogs($"Timeout Error: {timeoutEx.Message}");
                throw new Exception($"Query timeout: {timeoutEx.Message}");
            }
            catch (Exception ex)
            {
                ExceptionLogs($"Database Error: {ex.Message}");
                throw new Exception($"Database Error: {ex.Message}");
            }
        }
    }
}