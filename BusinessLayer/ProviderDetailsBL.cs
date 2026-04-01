using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CRM.DataLayer;
using CRM.Models;
using System.Configuration;
using System.Security.Policy;
using CRM.DataLayer.DBOpsHelper;
using CRM.Common;

namespace CRM.BusinessLayer
{
    public class ProviderDetailsBL
    {
        private readonly string _emailUsername = ConfigurationManager.AppSettings["EmailUsername"];
        private readonly string _emailPassword = ConfigurationManager.AppSettings["EmailPassword"];

        CommonDL objCommon = new CommonDL();
        ProviderDetailsDL objDL = new ProviderDetailsDL();

        public List<ProviderLookUp> GetDropdownLookupTable(int providerTypeID)
        {
            DataTable dt = objDL.GetDropdownLookUp(providerTypeID);
            List<ProviderLookUp> lstData = new List<ProviderLookUp>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    int __id = Convert.ToInt32(dr["ID"]);
                    string __dataGroup = Convert.ToString(dr["Desc"]);
                    lstData.Add(new ProviderLookUp() { Id = __id, Desc = __dataGroup });
                }
            }

            return lstData;
        }
        public List<ProviderDetails> GetAllProviderDetails(string UserId = null)
        {
            DataTable dbResponseTable = new DataTable();
            List<ProviderDetails> lstrproviderDetails = new List<ProviderDetails>();
            dbResponseTable = objDL.GetAllProviderInfo(UserId);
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
                        User = dr["User"] != DBNull.Value ? Convert.ToString(dr["User"]) : "",
                        AllocationDate = dr["AllocationDate"] != DBNull.Value ? Convert.ToString(dr["AllocationDate"]) : "",
                        RequestType = dr["RequestType"] != DBNull.Value ? Convert.ToString(dr["RequestType"]) : "",
                        StateApplication = dr["StateApplicationForm"] != DBNull.Value ? dr["StateApplicationForm"].ToString() : "",
                        SubmittedDocument = dr["SubmittedDocuments"] != DBNull.Value ? Convert.ToString(dr["SubmittedDocuments"]) : "",
                        AlreadyCredIn24Month = dr["AlreadyCredIn24Months"] != DBNull.Value ? Convert.ToString(dr["AlreadyCredIn24Months"]) : "",
                        NPDBCheck = dr["NPDB_Check"] != DBNull.Value ? Convert.ToString(dr["NPDB_Check"]) : "",
                        FederalStateOIG = dr["Federal_StateOIG"] != DBNull.Value ? Convert.ToString(dr["Federal_StateOIG"]) : "",
                        SAM = dr["SAM"] != DBNull.Value ? Convert.ToString(dr["SAM"]) : "",
                        StateLicenseVerification = dr["StateLicenseVerification"] != DBNull.Value ? Convert.ToString(dr["StateLicenseVerification"]) : "",
                        DEARegistration = dr["DEA_Registration"] != DBNull.Value ? dr["DEA_Registration"].ToString() : "",
                        BoardCertificationVerification = dr["BoardCertificationVerification"] != DBNull.Value ? Convert.ToString(dr["BoardCertificationVerification"]) : "",
                        EducationVerification = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["EducationVerification"]) : "",
                        MedicareOptOutQuery = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["MedicareOptOutQuery"]) : "",
                        InitialRequestDate = dr["InitialRequestDate"] != DBNull.Value ? Convert.ToString(dr["InitialRequestDate"]) : "",
                        FollowUp1 = dr["FollowUp1"] != DBNull.Value ? Convert.ToString(dr["FollowUp1"]) : "",
                        FollowUp2 = dr["FollowUp2"] != DBNull.Value ? Convert.ToString(dr["FollowUp2"]) : "",
                        FollowUp3 = dr["FollowUp3"] != DBNull.Value ? dr["FollowUp3"].ToString() : "",
                        CommitteeSubmitDate = dr["CommitteeSubmitDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeSubmitDate"]) : "",
                        CommitteeDecisionDate = dr["CommitteeDecisionDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeDecisionDate"]) : "",
                        Comments = dr["Comments"] != DBNull.Value ? Convert.ToString(dr["Comments"]) : ""
                    });
                }
            }

            return lstrproviderDetails;
        }
        public ProviderDetails GetProviderDetails(string NPI)
        {
            DataTable dbResponseTable = new DataTable();
            ProviderDetails providerDetails = null;
            dbResponseTable = objDL.GetProviderInfo(NPI);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    providerDetails = new ProviderDetails
                    {
                        ProviderName = dr["ProviderName"] != DBNull.Value ? dr["ProviderName"].ToString() : "",
                        ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
                        ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
                        ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
                        ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
                        ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
                        AllocationDate = dr["AllocationDate"] != DBNull.Value ? Convert.ToString(dr["AllocationDate"]) : "",
                        RequestType = dr["RequestType"] != DBNull.Value ? Convert.ToString(dr["RequestType"]) : "",
                        ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
                        StateApplication = dr["StateApplicationForm"] != DBNull.Value ? dr["StateApplicationForm"].ToString() : "",
                        SubmittedDocument = dr["SubmittedDocuments"] != DBNull.Value ? Convert.ToString(dr["SubmittedDocuments"]) : "",
                        AlreadyCredIn24Month = dr["AlreadyCredIn24Months"] != DBNull.Value ? Convert.ToString(dr["AlreadyCredIn24Months"]) : "",
                        NPDBCheck = dr["NPDB_Check"] != DBNull.Value ? Convert.ToString(dr["NPDB_Check"]) : "",
                        FederalStateOIG = dr["Federal_StateOIG"] != DBNull.Value ? Convert.ToString(dr["Federal_StateOIG"]) : "",
                        SAM = dr["SAM"] != DBNull.Value ? Convert.ToString(dr["SAM"]) : "",
                        StateLicenseVerification = dr["StateLicenseVerification"] != DBNull.Value ? Convert.ToString(dr["StateLicenseVerification"]) : "",
                        DEARegistration = dr["DEA_Registration"] != DBNull.Value ? dr["DEA_Registration"].ToString() : "",
                        BoardCertificationVerification = dr["BoardCertificationVerification"] != DBNull.Value ? Convert.ToString(dr["BoardCertificationVerification"]) : "",
                        EducationVerification = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["EducationVerification"]) : "",
                        MedicareOptOutQuery = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["MedicareOptOutQuery"]) : "",
                        InitialRequestDate = dr["InitialRequestDate"] != DBNull.Value ? Convert.ToString(dr["InitialRequestDate"]) : "",
                        FollowUp1 = dr["FollowUp1"] != DBNull.Value ? Convert.ToString(dr["FollowUp1"]) : "",
                        FollowUp2 = dr["FollowUp2"] != DBNull.Value ? Convert.ToString(dr["FollowUp2"]) : "",
                        FollowUp3 = dr["FollowUp3"] != DBNull.Value ? dr["FollowUp3"].ToString() : "",
                        CommitteeSubmitDate = dr["CommitteeSubmitDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeSubmitDate"]) : "",
                        CommitteeDecisionDate = dr["CommitteeDecisionDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeDecisionDate"]) : "",
                        Comments = dr["Comments"] != DBNull.Value ? Convert.ToString(dr["Comments"]) : ""
                    };
                }
            }

            return providerDetails;
        }

        public DataTable GetReportInfo(string UserId = null)
        {
            DataTable dbTableApp = new DataTable();
            dbTableApp = objDL.GetReportInfo(UserId);
            return dbTableApp;
        }

        public DataTable GetPSVReportInfo(string UserId = null)
        {
            DataTable dbTablePsv = new DataTable();
            dbTablePsv = objDL.GetPSVReportInfoCount(UserId);
            return dbTablePsv;
        }

        public DataTable GetMissingReportInfo(string UserId = null, string fromDate = null, string toDate = null)
        {
            DataTable dbTableMiss = new DataTable();
            dbTableMiss = objDL.GetMissingInfoCount(UserId, fromDate, toDate);
            return dbTableMiss;
        }

        public DataTable GetProviderAppStatusTypeReport(string applicationStatusType, string UserId = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetProviderAppStatusReport(applicationStatusType, UserId);

            return dbResponseTable;
        }

        public DataTable GetProviderPsvCheckStatusReport(string status, string value, string UserId = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetProviderPSVReport(status, value, UserId);
            return dbResponseTable;
        }

        public DataTable GetProviderMissingStatusReport(string status, string UserId = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetProviderMissingInfoReport(status, UserId);
            return dbResponseTable;
        }

        public DataTable GetProviderMonthlyReport(string dateFrom, string dateTo, string UserId = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetProviderApplicationMonthlyReport(dateFrom, dateTo, UserId);

            return dbResponseTable;
        }

        public int UploadExcelData(string xmlData)
        {
            return objDL.SaveXmlToDatabase(xmlData);
        }

        public List<ProviderDetails> GetproviderFollowUpEmails(int followup)
        {
            List<ProviderDetails> providerEmailList = new List<ProviderDetails>();
            DataTable dbResponseTable = objDL.GetProviderEmailsFollowup(followup);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    providerEmailList.Add(new ProviderDetails
                    {
                        ProviderName = dr["ProviderName"] != DBNull.Value ? dr["ProviderName"].ToString() : "",
                        ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
                        ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
                        ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
                        ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
                        ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
                        RequestType = dr["RequestType"] != DBNull.Value ? Convert.ToString(dr["RequestType"]) : "",
                        ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
                        StateApplication = dr["StateApplicationForm"] != DBNull.Value ? dr["StateApplicationForm"].ToString() : "",
                        SubmittedDocument = dr["SubmittedDocuments"] != DBNull.Value ? Convert.ToString(dr["SubmittedDocuments"]) : "",
                        AlreadyCredIn24Month = dr["AlreadyCredIn24Months"] != DBNull.Value ? Convert.ToString(dr["AlreadyCredIn24Months"]) : "",
                        NPDBCheck = dr["NPDB_Check"] != DBNull.Value ? Convert.ToString(dr["NPDB_Check"]) : "",
                        FederalStateOIG = dr["Federal_StateOIG"] != DBNull.Value ? Convert.ToString(dr["Federal_StateOIG"]) : "",
                        SAM = dr["SAM"] != DBNull.Value ? Convert.ToString(dr["SAM"]) : "",
                        StateLicenseVerification = dr["StateLicenseVerification"] != DBNull.Value ? Convert.ToString(dr["StateLicenseVerification"]) : "",
                        DEARegistration = dr["DEA_Registration"] != DBNull.Value ? dr["DEA_Registration"].ToString() : "",
                        BoardCertificationVerification = dr["BoardCertificationVerification"] != DBNull.Value ? Convert.ToString(dr["BoardCertificationVerification"]) : "",
                        EducationVerification = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["EducationVerification"]) : "",
                        MedicareOptOutQuery = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["MedicareOptOutQuery"]) : "",
                        InitialRequestDate = dr["InitialRequestDate"] != DBNull.Value ? Convert.ToString(dr["InitialRequestDate"]) : "",
                        FollowUp1 = dr["FollowUp1"] != DBNull.Value ? Convert.ToString(dr["FollowUp1"]) : "",
                        FollowUp2 = dr["FollowUp2"] != DBNull.Value ? Convert.ToString(dr["FollowUp2"]) : "",
                        FollowUp3 = dr["FollowUp3"] != DBNull.Value ? dr["FollowUp3"].ToString() : "",
                        CommitteeSubmitDate = dr["CommitteeSubmitDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeSubmitDate"]) : "",
                        CommitteeDecisionDate = dr["CommitteeDecisionDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeDecisionDate"]) : ""
                    });
                }
            }

            return providerEmailList;
        }

        public int SaveProviderEmailsFollowup(int followUp, string NPI)
        {
            int result = 0;
            result = objDL.SaveProviderEmailsFollowup(followUp, NPI);

            return result;
        }

        public int updateProviderPsvChecks(ProviderDetails provider, string UserId, string userRole)
        {
            int result = 0;
            try
            {
                result = objDL.UpdateProviderPSVCheck(provider, UserId, userRole);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public List<string> getAgentList(string providerNPI = null)
        {
            List<string> agentList = new List<string>();
            DataTable dbResponseTable = objDL.GetUserAgent(providerNPI);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    agentList.Add(dr["UserID"].ToString());
                }
            }
            return agentList;
        }

        public Dictionary<int, string> GetQAList(string UserType)
        {
            Dictionary<int, string> qaList = new Dictionary<int, string>();
            DataTable dbResponseTable = objDL.GetQAList(UserType);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    qaList.Add(Convert.ToInt32(dr["ID"]), dr["UserId"].ToString());
                }
            }
            return qaList;
        }

        public Dictionary<int, string> GetProviderTypesList()
        {
            Dictionary<int, string> providerTypeList = new Dictionary<int, string>();
            DataTable dbResponseTable = objDL.GetProviderTypes();
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    providerTypeList.Add(Convert.ToInt32(dr["ID"]), dr["PROVIDERTYPES"].ToString());
                }
            }
            return providerTypeList;
        }

        public Dictionary<int, string> GetApplicationStatusList()
        {
            Dictionary<int, string> providerTypeList = new Dictionary<int, string>();
            DataTable dbResponseTable = objDL.GetApplicationStatuses();
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    providerTypeList.Add(Convert.ToInt32(dr["ID"]), dr["APPLICATIONTYPES"].ToString());
                }
            }
            return providerTypeList;
        }

        public int updateAssignAgent(string providerNPI, string userID)
        {
            int result = 0;
            try
            {
                result = objDL.SaveProviderUserAgent(providerNPI, userID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public List<string> SaveUser(User user)
        {
            List<string> result = new List<string>();
            try
            {
                DataTable dt = objDL.SaveUser(user);
                DataRow dr = dt.Rows[0];
                result.Add(Convert.ToInt32(dr["Status"]).ToString());
                result.Add(Convert.ToString(dr["Description"]));
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public string SendEmailFollowup(ProviderDetails providerDetails, int followup)
        {
            string result = null;
            try
            {
                string subject = $"FollowUp-{followup} on Previous Communication";
                string body = $"Hello {providerDetails.ProviderName},<br>I hope this message finds you well.<br>I’m writing to follow up on my previous communication regarding [briefly mention the topic, e.g., the pending documents, service update, or any specific request]. We would appreciate it if you could provide an update at your earliest convenience.";

                var fromAddress = new MailAddress(_emailUsername, "Provider Followup");
                var toAddress = new MailAddress(providerDetails.ProviderEmail);
                string fromPassword = _emailPassword; // Use App Password if 2FA enabled

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message); // Synchronous send
                }
            }
            catch (Exception ex)
            {
                result = $"Error sending email to {_emailUsername}: {ex.Message}";
            }

            return result;
        }

        public DataTable GetAppStatusChart(string userID, string fromDate, string toDate)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetAppStatusChartInfo(userID, fromDate, toDate);

            return dbResponseTable;
        }

        public DataSet GetPsvStatusChart(string userID, string fromDate, string toDate)
        {
            DataSet dbResponseTable = new DataSet();
            dbResponseTable = objDL.GePsvStatusChart(userID, fromDate, toDate);

            return dbResponseTable;
        }

        public DataTable GetTATStatusChart(string userID, string fromDate, string toDate)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GeTATStatusChartInfo(userID, fromDate, toDate);

            return dbResponseTable;
        }

        public DataTable GetAllUserDetails()
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetAllUsers();

            return dbResponseTable;
        }

        public PagedResult<ProviderDetails> GetQAAllocationData(int pageNumber, string UserId = null, string providerType = null, string applicationStatus = null, string agentID = null, string searchText = null, string fromDate = null, string toDate = null)
        {
            int pageSize = 10; // Default page size
            DataTable dbResponseTable = new DataTable();
            List<ProviderDetails> lstrproviderDetails = new List<ProviderDetails>();
            dbResponseTable = objDL.GetQAAllocationInfo(pageNumber, UserId, providerType, applicationStatus, agentID, searchText, fromDate, toDate);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                {
                    DataRow dr = dbResponseTable.Rows[i];
                    ProviderDetails providerDetails = new ProviderDetails();
                    providerDetails.ProviderName = dr["ProviderName"] != DBNull.Value ? Convert.ToString(dr["ProviderName"]) : "";
                    providerDetails.ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "";
                    providerDetails.ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "";
                    providerDetails.ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "";
                    providerDetails.ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "";
                    providerDetails.User = dr["User"] != DBNull.Value ? Convert.ToString(dr["User"]) : "";

                    // Assign AuditAssignedBy and AuditAssignedDate if columns exist
                    if (dbResponseTable.Columns.Contains("AuditAssignedBy"))
                    {
                        providerDetails.AssignedBy = dr["AuditAssignedBy"] != DBNull.Value ? Convert.ToString(dr["AuditAssignedBy"]) : "";
                    }
                    if (dbResponseTable.Columns.Contains("AuditAssignedDate"))
                    {
                        providerDetails.AssignedDate = dr["AuditAssignedDate"] != DBNull.Value ? Convert.ToString(dr["AuditAssignedDate"]) : "";
                    }

                    lstrproviderDetails.Add(providerDetails);
                }
            }

            int totalCount = 0;
            if (dbResponseTable != null && dbResponseTable.Columns.Contains("TotalCount") && dbResponseTable.Rows.Count > 0)
            {
                totalCount = Convert.ToInt32(dbResponseTable.Rows[0]["TotalCount"]);
            }

            return new PagedResult<ProviderDetails>
            {
                Items = lstrproviderDetails,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public bool SaveQualityAuditInfo(string providerNPI, string userId, QualityAuditInfo qualityAuditInfo)
        {
            bool result = false;
            DBHelper dbHelper = new DBHelper();
            try
            {
               result = objDL.SaveQualityAuditInfo(providerNPI, userId, qualityAuditInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool SaveAuditorAllocateData(string xmlData, string userId)
        {
            bool result;
            try
            {
                result = objDL.SaveAuditorAllocation(xmlData, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public void TriggerEmailNotification()
        {
            try
            {
                int isValid = objDL.GetLastTriggerEmailsDate(1);

                //Trigger Emails work only if emails is not send within 24 hours.
                if (isValid == 1)
                {
                    DataTable dt = GetAllUserDetails();
                    List<ProviderDetails> providers = new List<ProviderDetails>();

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            string userType = dr["Roles"].ToString();
                            string email = "manish.rawatec89@gmail.com";//dr["Email"].ToString();
                            string userId = dr["UserId"].ToString();
                            string userName = dr["UserName"].ToString();
                            if (!string.IsNullOrEmpty(email))
                            {
                                if (userType.Contains(Constants.PROVIDER_USERAGENT))
                                {
                                    providers = objDL.GetProviderDataForTriggerEmail(userId);

                                    // Send email notification
                                    SupervisorEmailContent(providers, email, userName, userType);
                                }
                                if (userType.Contains(Constants.PROVIDER_QA))
                                {
                                    var result = GetQAAllocationData(0, userId);
                                    SupervisorEmailContent(result.Items, email, userName, userType);
                                }
                            }
                        }
                    }
                    objDL.GetLastTriggerEmailsDate(0);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SupervisorEmailContent(List<ProviderDetails> providerDetails, string emailId, string userName, string userType)
        {
            try
            {
                string subject = $"Work Summary - {userType}";
                string body = $"Hello {userName},<br><br>I hope this message finds you well.Please check below work summary.<br>";
                if(providerDetails != null || providerDetails.Count > 0)
                {
                    body += "<br><table border='1' cellpadding='5' cellspacing='0'><tr><th>Provider Name</th><th>Provider NPI</th><th>Provider Type</th><th>Application Status</th><th>Application Submit Date</th><th>Status</th></tr>";
                    foreach (ProviderDetails provider in providerDetails) {
                        body += $"<tr><td>{provider.ProviderName}</td><td>{provider.ProviderNPI}</td><td>{provider.ProviderType}</td><td>{provider.ApplicationStatus}</td><td>{provider.ApplicationSubmitDate}</td><td>{provider.Status}</td></tr>";
                    }
                    body += "</table>";
                    
                    SendEmail(subject, body, emailId);
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string SendEmail(string subject, string body, string emailId)
        {
            string result = null;
            try
            {

                var fromAddress = new MailAddress(_emailUsername, "Provider Followup");
                var toAddress = new MailAddress(emailId);
                string fromPassword = _emailPassword; // Use App Password if 2FA enabled

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message); // Synchronous send
                }
            }
            catch (Exception ex)
            {
                result = $"Error sending email to {_emailUsername}: {ex.Message}";
            }

            return result;
        }

        public DataTable GetAuditorChartInfo(string FromDate, string ToDate, string userID = null)
        {
            DataTable dbTable = new DataTable();
            dbTable = objDL.GetAuditorChartData(userID, FromDate, ToDate);

            return dbTable;
        }

        public List<ProviderDetails> GetPendingCompletedData(string userID = null)
        {
            DataTable dbResponseTable = new DataTable();
            List<ProviderDetails> lstrproviderDetails = new List<ProviderDetails>();
            dbResponseTable = objDL.GetUserPendingCompletedData(userID);
            if (dbResponseTable != null && dbResponseTable.Rows.Count > 0)
            {
                if (dbResponseTable.Columns.Count > 12)
                {
                    for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                    {
                        DataRow dr = dbResponseTable.Rows[i];
                        lstrproviderDetails.Add(new ProviderDetails
                        {
                            ProviderName = dr["ProviderName"] != DBNull.Value ? Convert.ToString(dr["ProviderName"]) : "",
                            ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
                            ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
                            ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
                            ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
                            ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
                            ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
                            User = dr["AgentUser"] != DBNull.Value ? Convert.ToString(dr["AgentUser"]) : "",
                            Auditor = dr["AuditorId"] != DBNull.Value ? Convert.ToString(dr["AuditorId"]) : "",
                            Status = dr["Status"] != DBNull.Value ? Convert.ToString(dr["Status"]) : "",
                            AssignedBy = dr["AssignedBy"] != DBNull.Value ? Convert.ToString(dr["AssignedBy"]) : "",
                            AssignedDate = dr["AssignedDate"] != DBNull.Value ? Convert.ToString(dr["AssignedDate"]) : "",
                            CompletedDate = dr["CompletedDate"] != DBNull.Value ? Convert.ToString(dr["CompletedDate"]) : "",
                        });
                    }
                }
                else
                {
                    for (int i = 0; i < dbResponseTable.Rows.Count; i++)
                    {
                        DataRow dr = dbResponseTable.Rows[i];
                        lstrproviderDetails.Add(new ProviderDetails
                        {
                            ProviderName = dr["ProviderName"] != DBNull.Value ? Convert.ToString(dr["ProviderName"]) : "",
                            ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
                            ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
                            ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
                            ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
                            ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
                            ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
                            AssignedBy = dr["AssignedBy"] != DBNull.Value ? Convert.ToString(dr["AssignedBy"]) : "",
                            AssignedDate = dr["AssignedDate"] != DBNull.Value ? Convert.ToString(dr["AssignedDate"]) : "",
                            CompletedDate = dr["CompletedDate"] != DBNull.Value ? Convert.ToString(dr["CompletedDate"]) : "",
                            User = dr["User"] != DBNull.Value ? Convert.ToString(dr["User"]) : "",
                        });
                    }
                }
            }

            return lstrproviderDetails;
        }

        public DataTable GetAuditErrorCategoryChart(string fromDate, string toDate, string userID = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetAuditErrorCategoryChart(userID, fromDate, toDate);

            return dbResponseTable;
        }
        public DataTable GetAuditErrorCountChart(string fromDate, string toDate, string userID = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetAuditErrorCountChart(userID, fromDate, toDate);

            return dbResponseTable;
        }
        public DataTable GetAuditErrorPecentageChart(string fromDate, string toDate, string userID = null)
        {
            DataTable dbResponseTable = new DataTable();
            dbResponseTable = objDL.GetAuditErrorPecentageChart(userID, fromDate, toDate);

            return dbResponseTable;
        }
    }
}
