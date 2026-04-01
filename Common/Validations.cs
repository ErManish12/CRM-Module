using System;
using System.Data;
using System.Text;

namespace CRM.Common
{
    public class Validations
    {
        public string DBNullCheckString(DataRow item, string columnName)
        {
            StringBuilder traceLog = new StringBuilder();
            try
            {
                traceLog.AppendLine("Start: Utils, DBNullCheckString Method with Param item: " + item + ", and with param columnName:" + columnName);
                string result = string.Empty;
                if (item.Table.Columns.Contains(columnName))
                {
                    if (!DBNull.Value.Equals(item[columnName]))
                        result = item[columnName].ToString();
                }
                traceLog.AppendLine(" & End: Utils, DBNullCheckString Method");
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                //TODO : Exception Logging

                //  LogManager.WriteTraceLog(traceLog);
            }
        }

        public int DBNullCheckInt(DataRow item, string columnName)
        {
            StringBuilder traceLog = new StringBuilder();
            try
            {
                traceLog.AppendLine("Start: Utils, DBNullCheckInt Method with Param item: " + item + ", and with param columnName:" + columnName);
                int result = 0;
                if (item.Table.Columns.Contains(columnName))
                {
                    if (!DBNull.Value.Equals(item[columnName]))
                        Int32.TryParse(item[columnName].ToString(), out result);
                }
                traceLog.AppendLine(" & End: Utils, DBNullCheckInt Method");
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                //TODO : Exception Logging

                // LogManager.WriteTraceLog(traceLog);
            }
        }

        public System.Int16 DBNullCheckInt16(DataRow item, string columnName)
        {
            StringBuilder traceLog = new StringBuilder();
            try
            {
                traceLog.AppendLine("Start: Utils, DBNullCheckInt16 Method with Param item: " + item + ", and with param columnName:" + columnName);
                System.Int16 result = 0;
                if (item.Table.Columns.Contains(columnName))
                {
                    if (!DBNull.Value.Equals(item[columnName]))
                        Int16.TryParse(item[columnName].ToString(), out result);
                }
                traceLog.AppendLine(" & End: Utils, DBNullCheckInt16 Method");
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                //TODO : Exception Logging

                //  LogManager.WriteTraceLog(traceLog);
            }
        }

        public decimal DBNullCheckDecimal(DataRow item, string columnName)
        {
            StringBuilder traceLog = new StringBuilder();
            try
            {
                traceLog.AppendLine("Start: Utils, DBNullCheckDecimal Method with Param item: " + item + ", and with param columnName:" + columnName);
                decimal result = 0;
                if (item.Table.Columns.Contains(columnName))
                {
                    if (!DBNull.Value.Equals(item[columnName]))
                        Decimal.TryParse(item[columnName].ToString(), out result);
                }
                traceLog.AppendLine(" & End: Utils, DBNullCheckDecimal Method");
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                //TODO : Exception Logging

                // LogManager.WriteTraceLog(traceLog);
            }
        }

        public bool DBNullCheckBool(DataRow item, string columnName)
        {
            StringBuilder traceLog = new StringBuilder();
            try
            {
                traceLog.AppendLine("Start: Utils, DBNullCheckBool Method with Param item: " + item + ", and with param columnName:" + columnName);
                bool result = false;
                if (item.Table.Columns.Contains(columnName))
                {
                    if (!DBNull.Value.Equals(item[columnName]))
                        result = Convert.ToBoolean(Convert.ToInt16(item[columnName]));
                }
                traceLog.AppendLine(" & End: Utils, DBNullCheckBool Method");
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                //TODO : Exception Logging

                //LogManager.WriteTraceLog(traceLog);
            }
        }
    }
}
