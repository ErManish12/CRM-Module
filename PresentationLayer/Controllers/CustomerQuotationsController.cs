using CRM.Models;
using System.Collections.Generic;
using System.Web.Mvc;
using CRM.BusinessLayer;
using CRM.Common;
using CRM.UI.Helpers;
using System;

namespace CRM.Controllers
{
    public class CustomerQuotationsController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CustomerQuotationsBL objBL = new CustomerQuotationsBL();
        CallInteractionsBL callInteractBL = new CallInteractionsBL();

        public ActionResult Add(int? callInteractionId, int? custQuoteId)
        {
            bool proceedAhead = (callInteractionId != null || custQuoteId != null);
            if (!proceedAhead)
            {
                Exception ex = new Exception("callInteractionId and custQuoteId are both null; either should have value");
                ex.Source = "/CustomerQuotations/Add";
                throw ex;
            }

            CustomerQuotation objQuote = new CustomerQuotation();
            if (custQuoteId != null)
            {
                ViewBag.RecordState = "Open";
                CommonHelper.ThisUserSession.ExistingQuotation = true;
                CommonHelper.ThisUserSession.NewQuotation = false;
                //todo: call BL method to fetch quotation based on custQuoteId
                objQuote.CustQuote_ID = custQuoteId;
                Session[CommonHelper.UserSessionKey + "_CustQuoteID"] = custQuoteId;
            }
            else if (callInteractionId != null)
            {
                ViewBag.RecordState = "Add";
                CommonHelper.ThisUserSession.ExistingQuotation = false;
                CommonHelper.ThisUserSession.NewQuotation = true;
                objQuote.CallInteraction_ID = callInteractionId;
                CallInteractions callInteractRecord = callInteractBL.GetOne(Convert.ToInt32(objQuote.CallInteraction_ID));
                objQuote.PlanID = callInteractRecord.PlanId;
                objQuote.Plan_Name = callInteractRecord.PlanName;
                SearchParamsForPlan planSearch = new SearchParamsForPlan
                {
                    ColumnNames = "*",
                    PlanID = objQuote.PlanID,
                    PlanIDs = string.Empty,
                    PlanName = string.Empty,
                    Product = string.Empty,
                    ContractNumber = string.Empty,
                    PBPNumber = string.Empty
                };
                var planData = objCommon.GetPlanDetails(planSearch);
                objQuote.Carrier = planData.Carrier;
                objQuote.Quoted_PlanType = planData.PlanType;
                objQuote.Quoted_PolicyType = planData.PolicyType;
                objQuote.Quoted_Rate = planData.Rate;
                objQuote.Coverage_Amount = planData.Coverage;
                objQuote.Effective_Date = DateTime.Now;
                objQuote.Quotation_Date = DateTime.Now;
                Session[CommonHelper.UserSessionKey + "_EnrollmentDetails"] = objQuote;
            }
            if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
            {
                CustomerDetails customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
                objQuote.CustomerFullName = customer.LastName + ", " + customer.FirstName + " " + customer.MiddleName;
                objQuote.CustomerAddressZip = customer.Zip;
            }

            createDropDownSources();
            return View(objQuote);
        }

        //[HttpPost]
        public JsonResult Save(CustomerQuotation customer)
        {
            //ViewBag.RecordState = "Add";
            //createDropDownSources();
            //todo: add the record

            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
                customer.CustDetail_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
                customer.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] != null)
                customer.CallInteraction_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CallInteractionID"]);
            if (Session[CommonHelper.UserSessionKey + "_CustQuoteID"] != null)
                customer.CustQuote_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustQuoteID"]);
            if (Session[CommonHelper.UserSessionKey + "_EnrollmentDetails"] != null)
            {
                CustomerQuotation quoteInMem = (CustomerQuotation)Session[CommonHelper.UserSessionKey + "_EnrollmentDetails"];
                customer.PlanID = quoteInMem.PlanID;
                customer.Effective_Date = quoteInMem.Effective_Date;
                customer.Quotation_Date = quoteInMem.Quotation_Date;
            }

            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveCustomerQuotation(customer, out res);

            if (retVal)
            {
                if (res.RowCount > 0)
                {
                    if (Session[CommonHelper.UserSessionKey + "_CustQuoteID"] == null)
                        Session[CommonHelper.UserSessionKey + "_CustQuoteID"] = Convert.ToInt32(res.Description);

                    if (customer.Status == Constants.CODE_QUOTE_PROVIDED || customer.Status == Constants.CODE_NOT_INTERESTED)
                        Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = true;
                }
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description,
                callInteractionId = customer.CallInteraction_ID
            }, JsonRequestBehavior.AllowGet);
        }

        private void createDropDownSources()
        {
            LookupData objEnrolled = new LookupData() { DataGroup = Constants.GROUP_YES_NO };
            var enrolledLookupData = objCommon.GetLookupData(objEnrolled);
            var enrolledFieldData = CommonHelper.ConvertTo(enrolledLookupData);
            ViewData["Enrolled"] = enrolledFieldData;

            LookupData objStatus = new LookupData() { DataGroup = Constants.GROUP_DISPOSITION, ModuleName = Constants.MODULENMAME_QUOTATION, FieldName = Constants.FLD_STATUS };
            var statusLookupData = objCommon.GetLookupData(objStatus);
            var statusFieldData = CommonHelper.ConvertTo(statusLookupData);
            statusFieldData.Insert(0, new SelectListItem { });
            ViewData["Status"] = statusFieldData;
        }
    }
}
