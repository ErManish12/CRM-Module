using CRM.DataLayer.DBOpsHelper;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.DataLayer
{
    public class ProviderDetailsDL
    {
        DBHelper dbHelper = new DBHelper();
        DBParameterCollection paramCollection = new DBParameterCollection();

        public DataTable GetDropdownLookUp(int providerTypeID)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@ProviderMasterTypeID", providerTypeID, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspProvider_GetProviderMasterList", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetAllProviderInfo(string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@ProviderNPI", "", DbType.String));
            paramCollection.Add(new DBParameter("@RecordType", 1, DbType.Int64));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderData", paramCollection, CommandType.StoredProcedure);
            return response;
        }


        public DataTable GetProviderInfo(string NPI)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@ProviderNPI", NPI, DbType.String));
            paramCollection.Add(new DBParameter("@RecordType", 0, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderData", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetProviderTypes()
        {
            paramCollection.Parameters.Clear();
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderTypes", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetApplicationStatuses()
        {
            paramCollection.Parameters.Clear();
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetApplicationStatuses", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetReportInfo(string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderApplicationStatusCount", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetProviderAppStatusReport(string applicationStatusType, string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@ApplicationStatus", applicationStatusType, DbType.String));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderApplicationStatusReport", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetPSVReportInfoCount(string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetPSVCheckCount", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetMissingInfoCount(string UserId, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            paramCollection.Add(new DBParameter("@FromDate", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@ToDate", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderMissingInfoCount", paramCollection, CommandType.StoredProcedure);
            return response;
        }
        
        public DataTable GetProviderPSVReport(string status, string value, string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Status", status.Replace(" ", ""), DbType.String));
            paramCollection.Add(new DBParameter("@Value", value, DbType.String));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderPSV_CheckStatusReport", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetProviderMissingInfoReport(string status, string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Status", status.Replace(" ", ""), DbType.String));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetProviderMissingInfoReport", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetProviderApplicationMonthlyReport(string dateFrom, string dateTo, string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@DateFrom", dateFrom, DbType.String));
            paramCollection.Add(new DBParameter("@DateTo", dateTo, DbType.String));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetApplicationSubmitMonthlyReport", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetProviderEmailsFollowup(int followUp)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Followup", followUp, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetFollowupEmails", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public int SaveProviderEmailsFollowup(int followUp, string NPI)
        {
            int result = 0;
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Followup", followUp, DbType.Int64));
            paramCollection.Add(new DBParameter("@NPI", NPI, DbType.String));
            result = dbHelper.ExecuteNonQuery("dbo.uspSaveFollowupDate", paramCollection, CommandType.StoredProcedure);

            return result;
        }

        public DataTable SaveUser(User user)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@pFName", user.FirstName, DbType.String));
            paramCollection.Add(new DBParameter("@pMName", user.MiddleName, DbType.String));
            paramCollection.Add(new DBParameter("@pLName", user.LastName, DbType.String));
            paramCollection.Add(new DBParameter("@pEmailId", user.EmailId, DbType.String));
            paramCollection.Add(new DBParameter("@pUserId", user.UserName, DbType.String));
            paramCollection.Add(new DBParameter("@pPwd", user.Password, DbType.String));
            paramCollection.Add(new DBParameter("@pUserType", user.Roles[0], DbType.String));
            paramCollection.Add(new DBParameter("@pUserTypeValue", user.UserTypeVal, DbType.String));
            DataTable dt = dbHelper.ExecuteDataTable("dbo.uspNewMember", paramCollection, CommandType.StoredProcedure);

            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["Status"]) == 1)
            {
                // user.UserName is your LoginUser.UserId
                SaveUserRoles(user.UserName, user.Roles);
            }

            return dt;
        }

        public void SaveUserRoles(string userName, List<string> roles)
        {
            foreach (var role in roles)
            {
                paramCollection.Parameters.Clear();
                paramCollection.Add(new DBParameter("@UserName", userName, DbType.String));
                paramCollection.Add(new DBParameter("@RoleName", role, DbType.String));

                dbHelper.ExecuteNonQuery("dbo.uspInsertUserRole", paramCollection, CommandType.StoredProcedure);
            }
        }

        public int UpdateProviderPSVCheck(ProviderDetails provider, string UserId, string userRole)
        {
            int result = 0;
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@ProviderNPI", provider.ProviderNPI, DbType.String));
            paramCollection.Add(new DBParameter("@ApplicationStatus", provider.ApplicationStatus, DbType.String));
            paramCollection.Add(new DBParameter("@StateApplicationForm", provider.StateApplication, DbType.String));
            paramCollection.Add(new DBParameter("@SubmittedDocuments", provider.SubmittedDocument, DbType.String));
            paramCollection.Add(new DBParameter("@AlreadyCredIn24Months", provider.AlreadyCredIn24Month, DbType.String));
            paramCollection.Add(new DBParameter("@NPDB_Check", provider.NPDBCheck, DbType.String));
            paramCollection.Add(new DBParameter("@Federal_StateOIG", provider.FederalStateOIG, DbType.String));
            paramCollection.Add(new DBParameter("@SAM", provider.SAM, DbType.String));
            paramCollection.Add(new DBParameter("@StateLicenseVerification", provider.StateLicenseVerification, DbType.String));
            paramCollection.Add(new DBParameter("@DEA_Registration", provider.DEARegistration, DbType.String));
            paramCollection.Add(new DBParameter("@BoardCertificationVerification", provider.BoardCertificationVerification, DbType.String));
            paramCollection.Add(new DBParameter("@EducationVerification", provider.EducationVerification, DbType.String));
            paramCollection.Add(new DBParameter("@MedicareOptOutQuery", provider.MedicareOptOutQuery, DbType.String));
            paramCollection.Add(new DBParameter("@Comments", provider.Comments, DbType.String));
            paramCollection.Add(new DBParameter("@Followup1", provider.FollowUp1, DbType.String));
            paramCollection.Add(new DBParameter("@Followup2", provider.FollowUp2, DbType.String));
            paramCollection.Add(new DBParameter("@Followup3", provider.FollowUp3, DbType.String));
            paramCollection.Add(new DBParameter("@CommitteeSubmitDate", provider.CommitteeSubmitDate, DbType.String));
            paramCollection.Add(new DBParameter("@CommitteeDecisionDate", provider.CommitteeDecisionDate, DbType.String));
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            paramCollection.Add(new DBParameter("@UserRole", userRole, DbType.String));

            result = dbHelper.ExecuteNonQuery("dbo.uspUpdateProviderData", paramCollection, CommandType.StoredProcedure);

            return result;
        }

        public DataTable GetUserAgent(string providerNPI)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@PROVIDERNPI", providerNPI, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetAssignAgent", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetQAList(string UserType)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserType", UserType, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetQAUser", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public int SaveProviderUserAgent(string providerNPI, string userID)
        {
            int result = 0;
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@PROVIDERNPI", providerNPI, DbType.String));
            paramCollection.Add(new DBParameter("@USERAGENT", userID, DbType.String));
            result = dbHelper.ExecuteNonQuery("dbo.uspUpdateAssignAgent", paramCollection, CommandType.StoredProcedure);

            return result;
        }

        public int SaveXmlToDatabase(string xmlData)
        {
            int rowCount = 0;
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;
                SqlConnection con = new SqlConnection(connectionString);
                
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.uspSaveProviderData", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter s1 = cmd.Parameters.AddWithValue("@ProviderData", xmlData);
                s1.SqlDbType = SqlDbType.Xml;

                rowCount = cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex) { string e = ex.Message; }
            return rowCount;
        }

        public DataTable GetAppStatusChartInfo(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@FROMDATE", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@TODATE", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetApplicationStatusChartData", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataSet GePsvStatusChart(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@FROMDATE", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@TODATE", toDate, DbType.String));
            DataSet response = dbHelper.ExecuteDataSet("dbo.uspChartPsvCheckInfo", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GeTATStatusChartInfo(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@FROMDATE", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@TODATE", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetTATStatusChartData", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetAllUsers()
        {
            paramCollection.Parameters.Clear();
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetAllUsers", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetQAAllocationInfo(int pageNumber, string UserId, string providerType, string applicationStatus, string agentID, string searchText, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            paramCollection.Add(new DBParameter("@ProviderType", string.IsNullOrEmpty(providerType) || providerType == "All" ? null : providerType, DbType.String));
            paramCollection.Add(new DBParameter("@ApplicationStatus", string.IsNullOrEmpty(applicationStatus) || applicationStatus == "All" ? null : applicationStatus, DbType.String));
            paramCollection.Add(new DBParameter("@AgentID", string.IsNullOrEmpty(agentID) || agentID == "All" ? null : agentID, DbType.String));
            paramCollection.Add(new DBParameter("@SearchText", string.IsNullOrEmpty(searchText) ? null : searchText, DbType.String));
            paramCollection.Add(new DBParameter("@FromDate", string.IsNullOrEmpty(fromDate) ? null : fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@ToDate", string.IsNullOrEmpty(toDate) ? null : toDate, DbType.String));
            paramCollection.Add(new DBParameter("@PageNumber", pageNumber, DbType.Int64));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetQAAllocationData", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public bool SaveQualityAuditInfo(string providerNPI, string userId, QualityAuditInfo auditInfo)
        {
            bool result = false;
            try
            {
                foreach (QualityAuditInfo item in auditInfo._lstParameters)
                {
                    paramCollection.Parameters.Clear();
                    paramCollection.Add(new DBParameter("@UserId", userId, DbType.String));
                    paramCollection.Add(new DBParameter("@ProviderNPI", providerNPI, DbType.String));
                    paramCollection.Add(new DBParameter("@AuditParameter", item.AuditParameter.Replace(" ", ""), DbType.String));
                    paramCollection.Add(new DBParameter("@AuditErrorStatus", item.AuditError, DbType.Int16));
                    paramCollection.Add(new DBParameter("@AuditComment", item.AuditComment, DbType.String));

                    int rows = dbHelper.ExecuteNonQuery("dbo.uspSaveQualityAuditData", paramCollection, CommandType.StoredProcedure);
                    result = rows > 0 ? true : false;
                }
            }
            catch
            {
                throw;
            }
            return result;
        }

        public bool SaveAuditorAllocation(string xmlData, string userId)
        {
            bool rowCount = false;
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.uspSaveQaAllocationData", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter s1 = cmd.Parameters.AddWithValue("@AuditorData", xmlData);
                s1.SqlDbType = SqlDbType.Xml;
                SqlParameter s2 = cmd.Parameters.AddWithValue("@UserId", userId);
                s2.SqlDbType = SqlDbType.VarChar;

                rowCount = Convert.ToBoolean(cmd.ExecuteNonQuery());
                con.Close();
            }
            catch (Exception ex) { string e = ex.Message; }

            return rowCount;
        }

        public List<ProviderDetails> GetProviderDataForTriggerEmail(string UserId)
        {
            List<ProviderDetails> lstrproviderDetails = new List<ProviderDetails>();
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable dbResponseTable = dbHelper.ExecuteDataTable("dbo.uspGetTriggerEmailData", paramCollection, CommandType.StoredProcedure);

            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    lstrproviderDetails.Add(new ProviderDetails
                    {
                        Status = dr["Status"] != DBNull.Value ? Convert.ToString(dr["Status"]) : "",
                        ProviderName = dr["ProviderName"] != DBNull.Value ? Convert.ToString(dr["ProviderName"]) : "",
                        ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
                        ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
                        ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
                        ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
                        ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
                        ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
                        AllocationDate = dr["AllocationDate"] != DBNull.Value ? Convert.ToString(dr["AllocationDate"]) : "",
                    });
                }
            }

            return lstrproviderDetails;
        }

        public int GetLastTriggerEmailsDate(int type)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@Type", type, DbType.Int32));
            int value = (int)dbHelper.ExecuteScalar("dbo.uspGetUpdateLastTriggerEmail", paramCollection, CommandType.StoredProcedure);
            return value;
        }

        public DataTable GetAuditorChartData(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@FROMDATE", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@TODATE", toDate, DbType.String));
            DataTable value = dbHelper.ExecuteDataTable("dbo.uspGetAuditorChart", paramCollection, CommandType.StoredProcedure);
            return value;
        }

        public DataTable GetUserPendingCompletedData(string UserId)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", UserId, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.uspGetPendingCompletedData", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetAuditErrorCategoryChart(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@StartDate", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@EndDate", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.usp_GetErrorCategorySummary", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetAuditErrorCountChart(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@StartDate", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@EndDate", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.usp_GetAuditErrorCount", paramCollection, CommandType.StoredProcedure);
            return response;
        }

        public DataTable GetAuditErrorPecentageChart(string userID, string fromDate, string toDate)
        {
            paramCollection.Parameters.Clear();
            paramCollection.Add(new DBParameter("@UserId", userID, DbType.String));
            paramCollection.Add(new DBParameter("@StartDate", fromDate, DbType.String));
            paramCollection.Add(new DBParameter("@EndDate", toDate, DbType.String));
            DataTable response = dbHelper.ExecuteDataTable("dbo.usp_GetAuditErrorPercentage", paramCollection, CommandType.StoredProcedure);
            return response;
        }


    }
}
