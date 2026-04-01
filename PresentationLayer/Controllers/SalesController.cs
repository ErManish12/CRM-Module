using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CRM.BusinessLayer;
using System.Text.RegularExpressions;

namespace CRM.UI.Controllers
{
    public class SalesController : Controller
    {
        SalesBL objBL = new SalesBL();
        CommonBL objCommon = new CommonBL();
        CustomerDetailsBL objCustDetailsBL = new CustomerDetailsBL();
        CustomerLeadsBL objCustLeadBL = new CustomerLeadsBL();

        public ActionResult PrerequisitesForSale()
        {
            bool containsModule = Request.QueryString.AllKeys.Contains("module");
            if (containsModule)
                CRM.UI.Helpers.CommonHelper.UserModule = System.Web.HttpUtility.UrlDecode(Convert.ToString(Request.QueryString["module"]));

            SalePrerequisite prereq = new SalePrerequisite();
            return View(prereq);
        }

        public JsonResult FetchCustomers()
        {
            string JSONString = string.Empty;
            List<SearchParams> custSearchParams = new List<SearchParams>();
            var records = objCustDetailsBL.GetAll(custSearchParams);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                //draw = Convert.ToInt32(draw),
                //recordsTotal = records.Count,
                //recordsFiltered = records.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FetchCustomerDetails(int custDetailId)
        {
            string JSONString = string.Empty;
            var customer = objCustDetailsBL.GetOne(custDetailId);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(customer, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                //draw = Convert.ToInt32(draw),
                //recordsTotal = records.Count,
                //recordsFiltered = records.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetZipInfo(string zipCode)
        {
            List<ZipInfo> listOfZipInfo = objCommon.GetZipInfo(Convert.ToInt32(zipCode), true);
            ZipInfo zipCodeInfo = new ZipInfo();
            if (listOfZipInfo != null && listOfZipInfo.Count > 0)
                zipCodeInfo = listOfZipInfo[0];

            return this.Json(new
            {
                zipCode = zipCodeInfo.ZipCode,
                state = zipCodeInfo.StateFull,
                city = zipCodeInfo.City,
                country = zipCodeInfo.Country
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FetchOpenCustomerLeads(int? custDetailId)
        {
            string JSONString = string.Empty;
            int agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
            List<CustomerLeads> leadsForCustomer = null;
            List<CampaignDetails> campaignsList = null;
            bool newCustomer = custDetailId == null;
            bool _newLead = false;
            if (custDetailId != null)
            {
                leadsForCustomer = objCustLeadBL.GetLeadsByCustIds(new string[] { Convert.ToInt32(custDetailId).ToString() }, true, new string[] { agentId.ToString() });
                if (leadsForCustomer.Count > 0)
                    JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(leadsForCustomer, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
                else
                {
                    _newLead = true;
                    campaignsList = objCommon.GetAllCampaigns(new List<SearchParams>());
                    JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(campaignsList, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
                }
            }
            else
            {
                _newLead = true;
                campaignsList = objCommon.GetAllCampaigns(new List<SearchParams>());
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(campaignsList, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            }

            return this.Json(new
            {
                //draw = Convert.ToInt32(draw),
                //recordsTotal = leadsForCustomer.Leads.Count,
                //recordsFiltered = leadsForCustomer.Leads.Count,
                newLead = newCustomer || _newLead,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FetchPlans()
        {
            SearchParamsForPlan planSearch = new SearchParamsForPlan
            {
                ColumnNames = "Id, PlanName",
                PlanID = -1,
                PlanIDs = string.Empty,
                PlanName = string.Empty,
                Product = string.Empty,
                ContractNumber = string.Empty,
                PBPNumber = string.Empty
            };
            var planData = objCommon.GetPlans(planSearch);
            string JSONString = string.Empty;
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(planData, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                //draw = Convert.ToInt32(draw),
                //recordsTotal = leadsForCustomer.Leads.Count,
                //recordsFiltered = leadsForCustomer.Leads.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
            //var planFieldData = CommonHelper.ConvertTo(planData);
            //planFieldData.Insert(0, new SelectListItem { });
            //ViewData["PlanMaster"] = planFieldData;
        }

        public JsonResult FetchPlanDetails(int planID)
        {
            SearchParamsForPlan planSearch = new SearchParamsForPlan
            {
                ColumnNames = "*",
                PlanID = planID,
                PlanIDs = string.Empty,
                PlanName = string.Empty,
                Product = string.Empty,
                ContractNumber = string.Empty,
                PBPNumber = string.Empty
            };
            var planData = objCommon.GetPlanDetails(planSearch);
            string JSONString = string.Empty;
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(planData, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SubmitAdhocSale(SalePrerequisite adhocSale)
        {
            string JSONString = string.Empty;
            DbResponse response = new DbResponse();
            adhocSale.Interaction_Date = DateTime.Now;
            adhocSale.Quotation_Date = DateTime.Now;
            bool isSaveSuccessful = objBL.SubmitAdhocSale(adhocSale, out response);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(response, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        // GET: Sales
        public ActionResult Add()
        {
            CommonHelper.ThisUserSession.ConfirmEnrollment = true;

            Sales saleObj = new Sales();
            int custQuoteID = 0;
            if (Session[CommonHelper.UserSessionKey + "_CustQuoteID"] != null)
                custQuoteID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustQuoteID"]);
            objBL.FetchPlanDetailsByQuoteID(custQuoteID, out saleObj);
            saleObj.CustQuote_ID = custQuoteID;
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
                saleObj.CustDetail_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
                saleObj.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] != null)
                saleObj.CallInteraction_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CallInteractionID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
            {
                CustomerDetails customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
                saleObj.CustomerFullName = customer.LastName + ", " + customer.FirstName + " " + customer.MiddleName;
                saleObj.CustomerAddressZip = customer.Zip;
                saleObj.HICN_MBI = customer.Medicare_Number;
            }

            return View(saleObj);
        }

        public JsonResult Save(Sales submitToSale)
        {
            if (Session[CommonHelper.UserSessionKey + "_CustQuoteID"] != null)
                submitToSale.CustQuote_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustQuoteID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
                submitToSale.CustDetail_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
                submitToSale.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] != null)
                submitToSale.CallInteraction_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CallInteractionID"]);

            DbResponse res = new DbResponse();
            bool retVal = objBL.SubmitForSale(submitToSale, out res);

            if (retVal)
            {
                if (res.RowCount > 0)
                {
                    Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = true;
                    if (Session[CommonHelper.UserSessionKey + "_SaleID"] == null)
                        Session[CommonHelper.UserSessionKey + "_SaleID"] = Convert.ToInt32(res.Description);
                }
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description
            }, JsonRequestBehavior.AllowGet);
        }
    }
}