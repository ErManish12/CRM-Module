using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRM.UI.Controllers
{
    public class CustomerLeadsController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CustomerLeadsBL objBL = new CustomerLeadsBL();

        public ActionResult Search()
        {
            if (Request.QueryString.AllKeys.Contains("mode") && Request.QueryString["mode"] == "Edit")
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = "Edit";

            createSearchParamSource();
            return View();
        }

        public JsonResult GetAnyUsingCustomerDetails(List<SearchParams> searchParams)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            bool isValidCustomer = false;
            var records = objBL.GetAnyUsingCustomerDetails(searchParams, out isValidCustomer);
            //var records = objBL.GetLeadsByOtherParams(searchParams);

            //if (isValidCustomer && records[0].CustDetail_ID != null)
            //{
            //    TempData[CommonHelper.UserSessionKey + "_CustDetailID"] = records[0].CustDetail_ID;
            //    //records.Clear();
            //}

            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = records.Count,
                recordsFiltered = records.Count,
                wasCustomerFound = isValidCustomer,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLeadsByOtherParams(string caseStatusCode)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            //bool isValidCustomer = false;
            var records = objBL.GetLeadsByOtherParams(caseStatusCode);

            //if (isValidCustomer && records[0].CustDetail_ID != null)
            //{
            //    TempData[CommonHelper.UserSessionKey + "_CustDetailID"] = records[0].CustDetail_ID;
            //    //records.Clear();
            //}

            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = records.Count,
                recordsFiltered = records.Count,
                wasCustomerFound = records.Count>0,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetOne(int custLeadId)
        {
            CustomerLeads custLead = new CustomerLeads();
            custLead = objBL.GetOne(custLeadId);
            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(custLead, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Add(int? custLeadId, int? custDetailId, string mode)
        {
            if (custDetailId == null && Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
            {
                custDetailId = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            }
            bool proceedAhead = (custLeadId != null || custDetailId != null);
            if (!proceedAhead)
            {
                Exception ex = new Exception("custLeadId and custDetailId are both null; either should have value");
                ex.Source = "/CustomerQuotations/Add";
                throw ex;
            }

            Session[CommonHelper.UserSessionKey + "_InteractionDate"] = DateTime.Now;
            //if (custDetailId != null)
            //{
            //    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;
            //}

            if (custLeadId != null)
            {
                ViewBag.RecordState = "Open";
                CommonHelper.ThisUserSession.ExistingLead = true;
                CommonHelper.ThisUserSession.NewLead = false;
            }
            else
            {
                ViewBag.RecordState = "Add";
                CommonHelper.ThisUserSession.ExistingLead = false;
                CommonHelper.ThisUserSession.NewLead = true;
            }
            createDropDownSources();
            TempData["CustLead_ID"] = custLeadId;
            CustomerLeads custLead = new CustomerLeads();
            if (!string.IsNullOrWhiteSpace(mode) && mode.ToLower() == "edit")
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = "Edit";
            if (custLeadId != null)
            {
                custLead = objBL.GetOne(custLeadId);
                //if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] == null)
                //{
                //    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custLead.CustDetail_ID;
                //}
                Session[CommonHelper.UserSessionKey + "_CustLeadID"] = custLead.CustLead_ID;
            }
            else if (custDetailId != null)
            {
                custLead.CustDetail_ID = custDetailId;
                //if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] == null)
                //{
                //    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custLead.CustDetail_ID;
                //}
                CustomerDetails customer = null;
                if (Session[CommonHelper.UserSessionKey + "_CustDetails"] == null)
                {
                    customer = (new CustomerDetailsBL()).GetOne(Convert.ToInt32(custDetailId));
                }
                else //if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
                {
                    customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
                }
                custLead.CustomerName = customer.LastName + ", " + customer.FirstName + " " + customer.MiddleName;
                custLead.CustomerAddressZip = customer.Zip;
                custLead.CreatedDate = DateTime.Now;
                custLead.CaseStatusCode = Constants.CODE_OPEN_CLOSED_OPEN;
            }
            return View(custLead);
        }

        [HttpPost]
        public JsonResult Save(CustomerLeads customerLead)
        {
            //if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] == null && TempData[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
            //{
            //    customerLead.CustDetail_ID = Convert.ToInt32(TempData[CommonHelper.UserSessionKey + "_CustDetailID"]);
            //    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = (CustomerDetails)TempData[CommonHelper.UserSessionKey + "_CustDetailID"];
            //    TempData.Keep(CommonHelper.UserSessionKey + "_CustDetailID");
            //}
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
            {
                customerLead.CustDetail_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
            {
                customerLead.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            }
            else
            {
                //if (customerLead.CustLead_ID == null || customerLead.CustLead_ID <= 0)
                //{
                //    customerLead.CreatedDate = DateTime.Now;
                //}
                customerLead.CreatedDate = DateTime.Now;
                //customerLead.LastUpdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:sss");
            }
            customerLead.LastUpdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:sss");
            customerLead.AgentMaster_ID = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
            customerLead.AgentName = CommonHelper.ThisUserSession.LoginDetails.User.FullName;

            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveCustomerLead(customerLead, out res);

            string[] resParams = null;
            string isNewRecord = string.Empty;
            string genCustLeadId = string.Empty;
            string genCallInteractionId = string.Empty;

            if (retVal)
            {
                resParams = res.Description.Split('|');
                isNewRecord = resParams[0].Split(':')[1];
                genCustLeadId = resParams[1].Split(':')[1];
                if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] == null)
                {
                    Session[CommonHelper.UserSessionKey + "_CustLeadID"] = genCustLeadId;
                }
                //if (Convert.ToInt32(isNewRecord) == 1)
                //{
                //    genCallInteractionId = resParams[2].Split(':')[1];
                //}
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description,
                newRecord = isNewRecord,
                custLeadId = genCustLeadId,
                //callInteractionId = genCallInteractionId,
                custDetailId = Util.GetStringDataFrom(Session[CommonHelper.UserSessionKey + "_CustDetailID"])
            }, JsonRequestBehavior.AllowGet);
        }

        public void ClearSidebarAndNavigateBack()
        {
            CommonHelper.ThisUserSession.NewLead = false;
            CommonHelper.ThisUserSession.ExistingLead = false;
        }

        private void createSearchParamSource()
        {
            //fill dropdown of Search Param 1
            //LookupData objSearchParam1 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM1 };
            //var searchParam1lookupData = objCommon.GetLookupData(objSearchParam1);
            //var searchParam1Fields1 = CommonHelper.ConvertTo(searchParam1lookupData);
            LookupData objStatus = new LookupData() { DataGroup = Constants.GROUP_OPEN_CLOSED };
            var caseStatusLookupData = objCommon.GetLookupData(objStatus);
            var caseStatusFieldData = CommonHelper.ConvertTo(caseStatusLookupData);
            caseStatusFieldData.Insert(0, new SelectListItem { });
            ViewData["SearchParam1"] = caseStatusFieldData;

            LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM2 };
            var searchParam2lookupData = objCommon.GetLookupData(objSearchParam2);

            ViewData["FirstNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "FirstName").CodeVal;
            ViewData["LastNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "LastName").CodeVal;
            ViewData["DOB_Code"] = searchParam2lookupData.Find(obj => obj.FieldName == "DOB").CodeVal;
        }

        private void createDropDownSources()
        {
            LookupData objStatus = new LookupData() { DataGroup = Constants.GROUP_OPEN_CLOSED };
            var caseStatusLookupData = objCommon.GetLookupData(objStatus);
            var caseStatusFieldData = CommonHelper.ConvertTo(caseStatusLookupData);
            caseStatusFieldData.Insert(0, new SelectListItem { });
            ViewData["CaseStatus"] = caseStatusFieldData;

            LookupData objYesNo = new LookupData() { DataGroup = Constants.GROUP_YES_NO };
            var yesNoLookupData = objCommon.GetLookupData(objYesNo);
            var yesNoFieldData = CommonHelper.ConvertTo(yesNoLookupData);
            yesNoFieldData.Insert(0, new SelectListItem());
            ViewData["YesNo"] = yesNoFieldData;

            var campaigns = objCommon.GetAllCampaigns(new List<SearchParams>());
            var campaignFieldData = CommonHelper.ConvertTo(campaigns);
            campaignFieldData.Insert(0, new SelectListItem());
            ViewData["CampaignList"] = campaignFieldData;
        }
    }
}
