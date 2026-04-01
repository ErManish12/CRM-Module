using CRM.BusinessLayer;
using CRM.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CRM.Models;
using CRM.UI.Helpers;
using System.Data;
using System.IO;
using System.Xml.Linq;
using OfficeOpenXml;
using System.Text;

namespace CRM.UI.Controllers
{
    [LogoutAttribute]
    public class ProviderController : Controller
    {


        CommonBL objCommon = new CommonBL();
        ProviderDetailsBL objBL = new ProviderDetailsBL();
        private List<ProviderDetails> providerDetailsList { get; set; }

        public ActionResult Dashboard()
        {
            List<ProviderDetails> providerDetailsList = objBL.GetAllProviderDetails();

            Session["providerList"] = providerDetailsList;

            ViewData["PastDueCount"] = providerDetailsList.Count(p => p.Status == "Past Due");
            ViewData["Due0to5Count"] = providerDetailsList.Count(p => p.Status == "Due in 0-5 Days");
            ViewData["Due6to10Count"] = providerDetailsList.Count(p => p.Status == "Due in 6-10 Days");
            ViewData["Due11to15Count"] = providerDetailsList.Count(p => p.Status == "Due in 11-15 Days");

            return View(providerDetailsList);
        }

        public ActionResult AgentDashboard()
        {
            List<ProviderDetails> providerDetailsList = objBL.GetAllProviderDetails(Session["UserId"].ToString());

            Session["agentProviderData"] = providerDetailsList;
            ViewData["PastDueCount"] = providerDetailsList.Count(p => p.Status == "Past Due");
            ViewData["Due0to5Count"] = providerDetailsList.Count(p => p.Status == "Due in 0-5 Days");
            ViewData["Due6to10Count"] = providerDetailsList.Count(p => p.Status == "Due in 6-10 Days");
            ViewData["Due11to15Count"] = providerDetailsList.Count(p => p.Status == "Due in 11-15 Days");

            return View(providerDetailsList);
        }

        public ActionResult QADashboard()
        {
            var providerDetailsList = objBL.GetQAAllocationData(0, CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            return View(providerDetailsList);
        }

        [HttpGet]
        public ActionResult ProviderMasterList()
        {
            List<ProviderDetails> providerDetailsList = objBL.GetAllProviderDetails();
            Session["providerList"] = providerDetailsList;

            return View(providerDetailsList);
        }

        public ActionResult ProviderInformation()
        {
            ViewBag.ApplicationStatusList = objBL.GetDropdownLookupTable(3).Select(item => new SelectListItem { Value = item.Id.ToString(), Text = item.Desc }).ToList();

            ViewBag.PsvCheckStatusList = objBL.GetDropdownLookupTable(4).Select(item => new SelectListItem { Value = item.Id.ToString(), Text = item.Desc }).ToList();
            return View();
        }

        [HttpGet]
        public JsonResult GetProviderDetails(string providerId)
        {
            ProviderDetails providerinfo = objBL.GetProviderDetails(providerId);
            return Json(providerinfo, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProviderReports()
        {
            TablesViewModel model;

            if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
            {
                model = new TablesViewModel
                {
                    Table1 = objBL.GetReportInfo(Session["UserId"].ToString()),
                    Table2 = objBL.GetPSVReportInfo(Session["UserId"].ToString()),
                    Table3 = objBL.GetMissingReportInfo(Session["UserId"].ToString())
                };
            }
            else
            {
                model = new TablesViewModel
                {
                    Table1 = objBL.GetReportInfo(),
                    Table2 = objBL.GetPSVReportInfo(),
                    Table3 = objBL.GetMissingReportInfo()
                };
            }

            return View(model);
        }

        public ActionResult AddUser()
        {
            return View();
        }

        public ActionResult AssignAgent()
        {
            return View();
        }

        [HttpPost]
        public JsonResult UpdateProviderData(ProviderDetails provider)
        {
            try
            {
                int result = 0;
                string message = string.Empty;
                string userRole = CommonHelper.ThisUserSession.LoginDetails.User.UserRole;
                string userID = CommonHelper.ThisUserSession.LoginDetails.User.UserId;
                result = objBL.updateProviderPsvChecks(provider, userID, userRole);

                if (result == 0)
                {
                    return Json(new { Status = "danger", message = $"Data is not Updated for Provider NPI - {provider.ProviderNPI}, Please Check!" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { Status = "success", message = $"Data is Updated for Provider NPI - {provider.ProviderNPI} !" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch { }

            return Json(new { Status = "warning", message = $"Something went wrong on Save!" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProviderReportsData(string applicationStatusReportType = null, string reportStatus = null, string reportType = null, string reportName = null)
        {
            DataTable data = null;

            ViewBag.ReportName = reportName;
            ViewBag.ReportStatus = reportStatus;

            if (reportName == "Application Status")
            {
                if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
                {
                    data = objBL.GetProviderAppStatusTypeReport(reportStatus, Session["UserId"].ToString());
                }
                else
                {
                    data = objBL.GetProviderAppStatusTypeReport(reportStatus);
                }
            }
            else if (reportName == "PSV Check Status")
            {
                if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
                {
                    data = objBL.GetProviderPsvCheckStatusReport(reportStatus, reportType, Session["UserId"].ToString());
                }
                else
                {
                    data = objBL.GetProviderPsvCheckStatusReport(reportStatus, reportType);
                }
            }
            else if (reportName == "Provider Missing Information / Documents")
            {
                if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
                {
                    data = objBL.GetProviderMissingStatusReport(reportStatus, Session["UserId"].ToString());
                }
                else
                {
                    data = objBL.GetProviderMissingStatusReport(reportStatus);
                }
            }
            else
            {
                if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
                {
                    data = objBL.GetProviderMonthlyReport(reportStatus, reportType, Session["UserId"].ToString());
                }
                else
                {
                    data = objBL.GetProviderMonthlyReport(reportStatus, reportType);
                }
                reportStatus = reportStatus + "_" + reportType;
            }
            var result = new List<Dictionary<string, object>>();
            if (data.Rows.Count == 0)
            {
                // If no records, create a dictionary with all columns set to "0"
                var emptyRow = data.Columns.Cast<DataColumn>()
                    .ToDictionary(col => col.ColumnName, col => (object)"0");
                result.Add(emptyRow);
            }
            else
            {
                result = data.AsEnumerable()
                    .Select(row => data.Columns.Cast<DataColumn>()
                        .ToDictionary(
                            col => col.ColumnName,
                            col => string.IsNullOrWhiteSpace(row[col]?.ToString()) ? "0" : row[col]
                        )
                    )
                    .ToList();
            }

            return Json(new { response = result, ReportName = reportName, ReportStatus = reportStatus }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChartReport()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AppStatusChartReport(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = objBL.GetAppStatusChart(CommonHelper.ThisUserSession.LoginDetails.User.UserId, FromDate, ToDate);

            if (data.Rows.Count > 0)
            {
                foreach (DataColumn dc in data.Columns)
                {
                    List<object> x = (from DataRow drr in data.Rows select drr[dc.ColumnName]).ToList();
                    iData.Add(x);
                }
            }

            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PsvStatusChartReport(string FromDate, string ToDate)
        {
            string userId = string.Empty;
            List<object> iData = new List<object>();
            DataSet data = objBL.GetPsvStatusChart(CommonHelper.ThisUserSession.LoginDetails.User.UserId, FromDate, ToDate);

            if (data.Tables.Count > 0)
            {
                for (int i = 0; i < 2; i++)
                {
                    foreach (DataColumn dc in data.Tables[i].Columns)
                    {
                        List<object> x = (from DataRow drr in data.Tables[i].Rows select drr[dc.ColumnName]).ToList();
                        iData.Add(x);
                    }
                }

                for (int i = 2; i < data.Tables.Count; i++)
                {
                    // Assuming table has only 1 row and multiple columns
                    if (data.Tables[i].Rows.Count > 0)
                    {
                        for (int j = 0; j < data.Tables[i].Rows.Count; j++)
                        {
                            DataRow row = data.Tables[i].Rows[j];
                            string[] commaSeparated = data.Tables[i].Columns
                                .Cast<DataColumn>()
                                .Select(col => row[col].ToString())
                                .ToArray();
                            iData.Add(commaSeparated);
                        }
                    }
                }
            }

            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult FollowUpChartReport(string FromDate, string ToDate)
        {
            string userId = string.Empty;
            List<object> iData = new List<object>();
            DataTable data = null;
            if (Session["UserRole"].ToString() == Constants.PROVIDER_USERAGENT)
            {
                data = objBL.GetMissingReportInfo(Session["UserId"].ToString(), FromDate, ToDate);
            }
            else
            {
                data = objBL.GetMissingReportInfo("",FromDate, ToDate);
            }

            if (data != null && data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                string[] commaSeparated = data.Columns
                    .Cast<DataColumn>()
                    .Select(col => row[col].ToString())
                    .ToArray();
                iData.Add(commaSeparated);
            }

            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult TATBasedChart(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = objBL.GetTATStatusChart(CommonHelper.ThisUserSession.LoginDetails.User.UserId, FromDate, ToDate);

            if (data.Rows.Count > 0)
            {
                foreach (DataColumn dc in data.Columns)
                {
                    List<object> x = (from DataRow drr in data.Rows select drr[dc.ColumnName]).ToList();
                    iData.Add(x);
                }
            }

            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GerProviderFollowupDetails(int followup)
        {
            List<ProviderDetails> providerDetailsList = objBL.GetproviderFollowUpEmails(followup);
            return Json(new { response = providerDetailsList }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ProviderFollowupMail(List<ProviderDetails> lstProviderDetail, int followup)
        {
            string result = string.Empty;
            foreach (ProviderDetails providerDetails in lstProviderDetail)
            {
                providerDetails.ProviderEmail = "manish.rawatec89@gmail.com";
                result = objBL.SendEmailFollowup(providerDetails, followup);

                int value = objBL.SaveProviderEmailsFollowup(followup, providerDetails.ProviderNPI);
                break;
            }

            return Json(new { message = "Emails sent successfully!" });
        }

        [HttpPost]
        public JsonResult UploadExcelFile(HttpPostedFileBase file)
        {
            StringBuilder sbNPI = new StringBuilder();
            // Check if the file is not null and has content    
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    string templatePath = Server.MapPath("~/EmailTemplates/Provider/Credentialing Workflow_template.xlsx"); // Change to your path
                    if (!System.IO.File.Exists(templatePath))
                        return Json(new { result = "Error", message = "Template Excel file not found." });

                    // Step 1: Read expected headers from template file
                    List<string> expectedHeaders = GetHeadersFromExcel(templatePath);
                    if (expectedHeaders.Count == 0)
                        return Json(new { result = "Error", message = "No headers found in template file." });

                    // Step 2: Read headers from uploaded file
                    List<string> uploadedHeaders;
                    uploadedHeaders = GetHeadersFromExcel(file.InputStream);

                    if (uploadedHeaders.Count == 0)
                        return Json(new { result = "Error", message = "No headers found in uploaded file." });

                    // Step 3: Compare headers
                    if (expectedHeaders.Count != uploadedHeaders.Count)
                    {
                        return Json(new {result = "Error", message = $"Header count mismatch: expected {expectedHeaders.Count}, found {uploadedHeaders.Count}." });
                    }

                    for (int i = 0; i < expectedHeaders.Count; i++)
                    {
                        if (!string.Equals(expectedHeaders[i], uploadedHeaders[i], StringComparison.OrdinalIgnoreCase))
                        {
                            return Json(new { result = "Error", message = $"Header mismatch at column {i + 1}: expected '{expectedHeaders[i]}', found '{uploadedHeaders[i]}'." });
                        }
                    }

                    // Load the Excel file
                    using (var package = new ExcelPackage(file.InputStream))
                    {
                        var workbook = package.Workbook;
                        var worksheet = workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;
                        var dataTable = new DataTable();

                        var tempRecords = new List<ApplicationModel>();

                        // Convert Excel to DataTable
                        foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
                        {
                            dataTable.Columns.Add(firstRowCell.Text);
                        }

                        for (var rowNumber = 2; rowNumber <= worksheet.Dimension.End.Row; rowNumber++)
                        {
                            var row = worksheet.Cells[rowNumber, 1, rowNumber, worksheet.Dimension.End.Column];

                            ApplicationModel temp = null;

                            if ((Session["providerList"].ToString()).Count() > 0)
                            {
                                providerDetailsList = (List<ProviderDetails>)Session["providerList"];
                                ProviderDetails existingRow = null;
                                if (providerDetailsList != null)
                                {
                                    existingRow = providerDetailsList.FirstOrDefault(x => x.ProviderNPI == ((object[,])row.Value)[0, 3].ToString());
                                    if (existingRow != null)
                                    {
                                        sbNPI.AppendLine(existingRow.ProviderNPI + ", ");
                                        continue;
                                    }
                                    else
                                    {
                                        var newRow = dataTable.NewRow();
                                        foreach (var cell in row)
                                        {
                                            newRow[cell.Start.Column - 1] = cell.Text;
                                        }
                                        dataTable.Rows.Add(newRow);
                                    }
                                }
                            }

                        }

                        // Convert DataTable to XML
                        var xmlData = new XDocument(
                            new XElement("Providers",
                                from row in dataTable.AsEnumerable()
                                select new XElement("Provider",
                                    dataTable.Columns.Cast<DataColumn>().Select(col => new XElement(col.ColumnName, row[col]))
                                )
                            )
                        );

                        // Save XML to database (pseudo code, replace with actual database saving logic)
                        int result = objBL.UploadExcelData(xmlData.ToString());

                        return Json(new { result = "Success", message = "File uploaded and saved successfully! " + sbNPI });
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { result = "Error", message = "Error: " + ex.Message });
                }
            }
            return Json(new { result = "Error", message = "No file uploaded" });
        }

        [HttpPost]
        public JsonResult Create(User user)
        {
            List<string> result = objBL.SaveUser(user);

            return Json(new { result = result[0], message = result[1] });
        }

        [HttpGet]
        public JsonResult GetAllUsersDetail()
        {
            List<object> iData = new List<object>();
            DataTable dt = objBL.GetAllUserDetails();

            var data = dt.AsEnumerable()
            .Select(row => dt.Columns.Cast<DataColumn>()
                .ToDictionary(col => col.ColumnName, col => row[col]))
            .ToList();

            return Json(new { result = data }, JsonRequestBehavior.AllowGet);
        }

        private ActionResult CheckSession()
        {
            if (CommonHelper.ThisUserSession == null)
            {
                Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = null;
                Session[CommonHelper.UserSessionKey] = null;

                return RedirectToAction("Index", "Login");
            }
            else
                return null;
        }

        public ActionResult GetUserAgents(string providerNPI)
        {
            List<string> agentList = objBL.getAgentList(providerNPI);
            return Json(agentList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SaveAssignAgent(string providerNPI, string userID)
        {
            int result = 0;
            string message = string.Empty;
            result = objBL.updateAssignAgent(providerNPI, userID);
            if (result == 0)
            {
                message = $"Agent is not Updated for {providerNPI} Provider, Please Check!";
            }
            else { message = $"New Agent is assign for {providerNPI} Provider"; }

            return Json(new { message = message, result = result });
        }

        public ActionResult QualityAudit(string NPI)
        {
            ProviderDetails providerinfo = objBL.GetProviderDetails(NPI);
            return View(providerinfo);
        }

        public ActionResult QaAssignee()
        {
            ViewBag.providerTypes = objBL.GetProviderTypesList();
            ViewBag.appStatuses = objBL.GetApplicationStatusList();
            ViewBag.qaUsers = objBL.GetQAList("UserAgent");

            return View();
        }

        [HttpGet]
        public ActionResult GetQAUsers()
        {
            var dict = objBL.GetQAList("QA");
            var users = dict.Select(kvp => new { Value = kvp.Key, Text = kvp.Value }).ToList();

            return Json(users, JsonRequestBehavior.AllowGet);
        }

        public ActionResult QAFilterData(string providerType, string applicationStatus, string agentid, int pageNumber, string searchText, string fromDate, string toDate)
        {
            var providerDetailsList = objBL.GetQAAllocationData(pageNumber, "", providerType, applicationStatus, agentid, searchText, fromDate, toDate);
            return Json(providerDetailsList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ExportQaAllocation()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Step 1: Get dynamic QA options from DB
            var QaUser = objBL.GetQAList("QA");

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Report");

                // Step 2: Add headers
                string[] headers = { "ProviderName", "ProviderNPI", "ProviderType", "ApplicationStatus", "ApplicationSubmitDate", "AgentID", "AuditorID" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = headers[i];
                    ws.Cells[1, i + 1].Style.Font.Bold = true;
                }

                // Step 3: Add your data (you can get this from DB too)
                var data = objBL.GetQAAllocationData(0);

                int startRow = 2;
                for (int i = 0; i < data.Items.Count; i++)
                {
                    int currentRow = startRow + i;

                    ws.Cells[currentRow, 1].Value = data.Items[i].ProviderName;
                    ws.Cells[currentRow, 2].Value = data.Items[i].ProviderNPI;
                    ws.Cells[currentRow, 3].Value = data.Items[i].ProviderType;
                    ws.Cells[currentRow, 4].Value = data.Items[i].ApplicationStatus;
                    ws.Cells[currentRow, 5].Value = data.Items[i].ApplicationSubmitDate;
                    ws.Cells[currentRow, 6].Value = data.Items[i].User;

                    ws.Cells[currentRow, 1].Style.Locked = true;
                    ws.Cells[currentRow, 2].Style.Locked = true;
                    ws.Cells[currentRow, 3].Style.Locked = true;
                    ws.Cells[currentRow, 4].Style.Locked = true;
                    ws.Cells[currentRow, 5].Style.Locked = true;
                    ws.Cells[currentRow, 6].Style.Locked = true;

                    // Unlock column D (QA Status)
                    ws.Cells[currentRow, 7].Style.Locked = false;

                    // Add dropdown to column D
                    var validation = ws.DataValidations.AddListValidation($"G{currentRow}");
                    foreach (var option in QaUser)
                    {
                        validation.Formula.Values.Add(option.Value);
                    }
                    validation.ShowErrorMessage = true;
                    validation.ErrorTitle = "Invalid Selection";
                    validation.Error = "Select valid Auditor ID";
                }

                ws.Protection.IsProtected = true;
                ws.Protection.SetPassword("yourpassword");

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"QA_Allocation_File_{DateTime.Now.Date.ToString("yyyy-MM-dd")}.xlsx");
            }
        }

        [HttpPost]
        public JsonResult WorkAllocateToQA(List<Dictionary<string, string>> assignments)
        {
            DataTable dataTable = new DataTable();
            if (assignments == null || !assignments.Any())
                return Json(new { result = "Error", message = "No assignments to process." });

            try
            {
                // Build the XML from the list of dictionaries
                XElement xmlData = new XElement("Providers",
                    assignments.Select(a => new XElement("Auditor",
                        new XElement("ProviderName", a["ProviderName"]),
                        new XElement("ProviderNPI", a["ProviderNPI"]),
                        new XElement("ProviderType", a["ProviderType"]),
                        new XElement("ApplicationStatus", a["ApplicationStatus"]),
                        new XElement("ApplicationSubmitDate", a["ApplicationSubmitDate"]),
                        new XElement("UserID", a["UserID"]),
                        new XElement("AuditorID", a["AuditorID"])
                    ))
                );

                string userid = CommonHelper.ThisUserSession.LoginDetails.User.UserId;
                // Save XML to database (pseudo code, replace with actual database saving logic)
                bool result = objBL.SaveAuditorAllocateData(xmlData.ToString(), userid);
                if (!result)
                {
                    return Json(new { result = "Error", message = "Error saving data to the database." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { result = "Success", message = "QA Allocation saved successfully!" }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { result = "Error", message = "Failed to assign QA: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SaveQA_Allocation(HttpPostedFileBase file)
        {
            StringBuilder sbNPI = new StringBuilder();
            // Check if the file is not null and has content    
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    // Load the Excel file
                    using (var package = new ExcelPackage(file.InputStream))
                    {
                        var workbook = package.Workbook;
                        var worksheet = workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;
                        var dataTable = new DataTable();

                        var tempRecords = new List<ApplicationModel>();

                        int lastCol = worksheet.Dimension.End.Column;

                        foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
                        {
                            dataTable.Columns.Add(firstRowCell.Text.Trim());
                        }

                        // Add rows
                        for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                        {
                            DataRow dr = dataTable.NewRow();
                            bool hasData = false;
                            for (int col = 1; col <= lastCol; col++)
                            {
                                var cellValue = worksheet.Cells[row, col].Text;
                                dr[col - 1] = cellValue;
                                if (string.IsNullOrWhiteSpace(cellValue))
                                    hasData = false;
                                else
                                    hasData = true;
                            }
                            if (hasData)
                                dataTable.Rows.Add(dr);
                        }

                        // Convert DataTable to XML
                        var xmlData = new XDocument(
                            new XElement("Providers",
                                from row in dataTable.AsEnumerable()
                                select new XElement("Auditor",
                                    dataTable.Columns.Cast<DataColumn>().Select(col => new XElement(col.ColumnName.Trim(), row[col]))
                                )
                            )
                        );

                        string userid = CommonHelper.ThisUserSession.LoginDetails.User.UserId;
                        // Save XML to database (pseudo code, replace with actual database saving logic)
                        bool result = objBL.SaveAuditorAllocateData(xmlData.ToString(), userid);
                        if(!result)
                        {
                            return Json(new { result = "Error", message = "Error saving data to the database." }, JsonRequestBehavior.AllowGet);
                        }

                        return Json(new { result = "Success", message = "File uploaded and saved successfully!"}, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { message = "Error: " + ex.Message });
                }
            }
            return Json(new { message = "No file uploaded" });
        }

        public ActionResult QAChart()
        {
            return View();
        }

        // Update the method signature to fix the error
        [HttpPost]
        public JsonResult SavePsvAuditStatusInfo(QualityAuditInfo obj)
        {
            string userid = "";
            try
            {
                userid = CommonHelper.ThisUserSession.LoginDetails.User.UserId;
                bool result = objBL.SaveQualityAuditInfo(obj.ProviderNPI, userid, obj);
                if (result)
                {
                    return Json(new { result = "Success", message = "Quality Audit information saved successfully!" });
                }
                else
                {
                    return Json(new { result = "Error", message = "Failed to save Quality Audit information." });
                }
            }
            catch (Exception ex) { }

            return Json(new { result = "Error", message = "An error occurred while saving Quality Audit information" });
        }

        public JsonResult GetAuditorChart(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = null;

            if (Session["UserRole"].ToString() == Constants.PROVIDER_QA)
               data = objBL.GetAuditorChartInfo(FromDate, ToDate, CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            else
                data = objBL.GetAuditorChartInfo(FromDate, ToDate);

            if (data != null && data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                string[] commaSeparated = data.Columns
                    .Cast<DataColumn>()
                    .Select(col => row[col].ToString())
                    .ToArray();
                iData.Add(commaSeparated);
            }
            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPendingCompleteStatus()
        {
            List<ProviderDetails> iData = new List<ProviderDetails>();
            if (Session["UserRole"].ToString() == Constants.PROVIDER_QA)
            {
                iData = objBL.GetPendingCompletedData(CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            }
            else
            {
                iData = objBL.GetPendingCompletedData();
            }

            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAuditorErrorCategoryChart(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = null;

            if (Session["UserRole"].ToString() == Constants.PROVIDER_QA)
                data = objBL.GetAuditErrorCategoryChart(FromDate, ToDate, CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            else
                data = objBL.GetAuditErrorCategoryChart(FromDate, ToDate);

            if (data != null && data.Rows.Count > 0)
            {
                foreach (DataColumn dc in data.Columns)
                {
                    List<object> x = (from DataRow drr in data.Rows select drr[dc.ColumnName]).ToList();
                    iData.Add(x);
                }
            }
            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAuditorErrorCountChart(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = null;

            if (Session["UserRole"].ToString() == Constants.PROVIDER_QA)
                data = objBL.GetAuditErrorCountChart(FromDate, ToDate, CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            else
                data = objBL.GetAuditErrorCountChart(FromDate, ToDate);

            if (data != null && data.Rows.Count > 0)
            {
                foreach (DataColumn dc in data.Columns)
                {
                    List<object> x = (from DataRow drr in data.Rows select drr[dc.ColumnName]).ToList();
                    iData.Add(x);
                }
            }
            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAuditorErrorPecentageChart(string FromDate, string ToDate)
        {
            List<object> iData = new List<object>();
            DataTable data = null;

            if (Session["UserRole"].ToString() == Constants.PROVIDER_QA)
                data = objBL.GetAuditErrorPecentageChart(FromDate, ToDate, CommonHelper.ThisUserSession.LoginDetails.User.UserId);
            else
                data = objBL.GetAuditErrorPecentageChart(FromDate, ToDate);

            if (data != null && data.Rows.Count > 0)
            {
                foreach (DataColumn dc in data.Columns)
                {
                    List<object> x = (from DataRow drr in data.Rows select drr[dc.ColumnName]).ToList();
                    iData.Add(x);
                }
            }
            return Json(new { response = iData }, JsonRequestBehavior.AllowGet);
        }

        #region Excel File Header Reader
        private List<string> GetHeadersFromExcel(string filePath)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                return ExtractHeaders(package);
            }
        }

        // Read headers from a stream
        private List<string> GetHeadersFromExcel(Stream stream)
        {
            using (var package = new ExcelPackage(stream))
            {
                return ExtractHeaders(package);
            }
        }

        // Extract header row from ExcelPackage
        private List<string> ExtractHeaders(ExcelPackage package)
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
            if (worksheet == null)
                return new List<string>();

            int columnCount = worksheet.Dimension.End.Column;
            List<string> headers = new List<string>();

            for (int col = 1; col <= columnCount; col++)
            {
                headers.Add(worksheet.Cells[1, col].Text.Trim());
            }

            return headers;
        }
        // Returns the index (1-based) of the last non-blank column in the first row of the worksheet
        private int GetLastNonBlankColumn(OfficeOpenXml.ExcelWorksheet worksheet)
        {
            int lastCol = worksheet.Dimension.End.Column;
            for (int col = lastCol; col >= 1; col--)
            {
                if (!string.IsNullOrWhiteSpace(worksheet.Cells[1, col].Text))
                    return col;
            }
            return 0;
        }

        // Converts an Excel worksheet to a DataTable, considering only up to the last non-blank column in the header row
        private DataTable ExcelToDataTable(OfficeOpenXml.ExcelWorksheet worksheet)
        {
            DataTable dt = new DataTable();
            int lastCol = worksheet.Dimension.End.Column;

            foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
            {
                dt.Columns.Add(firstRowCell.Text);
            }

            // Add rows
            for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
            {
                DataRow dr = dt.NewRow();
                bool hasData = false;
                for (int col = 1; col <= lastCol; col++)
                {
                    var cellValue = worksheet.Cells[row, col].Text;
                    dr[col - 1] = cellValue;
                    if (string.IsNullOrWhiteSpace(cellValue))
                        hasData = false;
                    else
                        hasData = true;
                }
                if (hasData)
                    dt.Rows.Add(dr);
            }
            return dt;
        }

        #endregion
    }
}