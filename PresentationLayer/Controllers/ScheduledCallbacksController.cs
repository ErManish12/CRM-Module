using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace CRM.UI.Controllers
{
    public class ScheduledCallbacksController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CustomerDetailsBL objCustDetailsBL = new CustomerDetailsBL();
        CustomerLeadsBL objCustLeadBL = new CustomerLeadsBL();
        ScheduledCallbacksBL objBL = new ScheduledCallbacksBL();

        public ActionResult AddNew()
        {
            bool containsModule = Request.QueryString.AllKeys.Contains("module");
            if (containsModule)
                CRM.UI.Helpers.CommonHelper.UserModule = System.Web.HttpUtility.UrlDecode(Convert.ToString(Request.QueryString["module"]));

            CallbackPrerequisite cp = new CallbackPrerequisite();
            //fetchCustomers();
            return View(cp);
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

        public JsonResult FetchOpenCustomerLeads(int custDetailId)
        {
            string JSONString = string.Empty;
            int agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
            var leadsForCustomer = objCustLeadBL.GetLeadsByCustIds(new string[] { custDetailId.ToString() }, true, new string[] { agentId.ToString() });
            List<CampaignDetails> campaignsList = null;
            if (leadsForCustomer.Count > 0)
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(leadsForCustomer, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            else
            {
                campaignsList = objCommon.GetAllCampaigns(new List<SearchParams>());
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(campaignsList, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            }

            return this.Json(new
            {
                //draw = Convert.ToInt32(draw),
                //recordsTotal = leadsForCustomer.Leads.Count,
                //recordsFiltered = leadsForCustomer.Leads.Count,
                newLead = leadsForCustomer.Count <= 0,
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

        //public JsonResult FetchPreviousPlan()
        //{
        //}

        [HttpPost]
        public JsonResult SavePrerequisiteInfo(CallbackPrerequisite model)
        {
            if (Session[CommonHelper.UserSessionKey + "_InteractionDate"] == null)
            {
                Session[CommonHelper.UserSessionKey + "_InteractionDate"] = DateTime.Now;
            }
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] == null)
            {
                Session[CommonHelper.UserSessionKey + "_CustDetailID"] = model.CustDetail_ID;
                CustomerDetails customer = (new CustomerDetailsBL()).GetOne(model.CustDetail_ID);
                if (Session[CommonHelper.UserSessionKey + "_CustDetails"] == null)
                    Session[CommonHelper.UserSessionKey + "_CustDetails"] = customer;
            }
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] == null && model.CustLead_ID != null)
            {
                //model.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
                Session[CommonHelper.UserSessionKey + "_CustLeadID"] = Convert.ToInt32(model.CustLead_ID);
            }
            int agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveCallbackPrerequisiteInfo(model, agentId, out res);

            if (retVal)
            {
                if (res.RowCount > 0)
                {
                    //Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = true;
                    if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] == null)
                    {
                        string callInteractionId = "-1";
                        if (res.Description.Contains('|'))
                        {
                            callInteractionId = (res.Description.Split('|')[0]).Split(':')[1];
                            string custLeadId = (res.Description.Split('|')[1]).Split(':')[1];
                            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] == null)
                                Session[CommonHelper.UserSessionKey + "_CustLeadID"] = Convert.ToInt32(custLeadId);
                        }
                        else
                            callInteractionId = res.Description.Split(':')[1];

                        Session[CommonHelper.UserSessionKey + "_CallInteractionID"] = Convert.ToInt32(callInteractionId);
                    }
                }
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Search(int? CustLead_ID, int? CallInteraction_ID)
        {
            bool containsModule = Request.QueryString.AllKeys.Contains("module");
            if (containsModule)
                CRM.UI.Helpers.CommonHelper.UserModule = System.Web.HttpUtility.UrlDecode(Convert.ToString(Request.QueryString["module"]));

            bool containsFromDate = Request.QueryString.AllKeys.Contains("fromDate");
            bool containsToDate = Request.QueryString.AllKeys.Contains("toDate");
            bool containsCallbackId = Request.QueryString.AllKeys.Contains("callbackId");
            string fromDate = string.Empty, toDate = string.Empty, callbackId = string.Empty;
            if (containsFromDate)
                fromDate = Convert.ToDateTime(Request.QueryString["fromDate"]).ToString("yyyy-MM-dd");
            if (containsToDate)
                toDate = Convert.ToDateTime(Request.QueryString["toDate"]).ToString("yyyy-MM-dd");
            if (containsCallbackId)
                callbackId = Convert.ToString(Request.QueryString["callbackId"]);

            if (Request.QueryString.AllKeys.Contains("sentFromLanding"))
            {
                if (!containsFromDate && !containsToDate && !containsCallbackId)
                {
                    createDropDownSources();
                    return View();
                }
            }

            int? agentId = null;
            if (CommonHelper.ThisUserSession != null)
                agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;

            //ViewData["CustLeadIDParam"] = CustLead_ID;
            //ViewData["CallInteractionIDParam"] = CallInteraction_ID;
            var searchParams = createSearchParamSource(CustLead_ID, CallInteraction_ID, agentId, fromDate, toDate, callbackId);
            TempData["SearchParamList"] = searchParams;
            createDropDownSources();
            //createSearchParamSource();
            //List<ScheduledCallback> records = new List<ScheduledCallback>();
            var records = objBL.GetAll(searchParams);
            var orderedRecords = records.OrderByDescending(y => Convert.ToDateTime(y.Callback_Date));
            return View(orderedRecords);
        }

        public ActionResult Add(int? callbackId, int? callInteractionId)
        {
            if (callbackId == null && Request.QueryString["callbackId"] != null)
            {
                callbackId = Convert.ToInt32(Request.QueryString["callbackId"]);
                ViewBag.RecordState = "Open";
                Session["ScheduledCallback_ID"] = callbackId;
                ScheduledCallback callback = objBL.GetScheduledCallbackByID(Convert.ToInt32(callbackId));
                Session["abc"] = callback;
                createDropDownSources();
            }
            if (callInteractionId == null && Request.QueryString["callInteractionId"] != null)
                callInteractionId = Convert.ToInt32(Request.QueryString["callInteractionId"]);

            bool proceedAhead = (callbackId != null || callInteractionId != null);
            if (!proceedAhead)
            {
                Exception ex = new Exception("callbackId and callInteractionId are both null; either should have value");
                ex.Source = "/ScheduledCallbacks/Add";
                throw ex;
            }

            ScheduledCallback scheduledCallback = new ScheduledCallback();
            if (CommonHelper.ThisUserSession != null)
            {
                scheduledCallback.AgentName = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
            }
            if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
            {
                CustomerDetails customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
                scheduledCallback.CustomerFirstName = customer.FirstName;
                scheduledCallback.CustomerMiddleName = customer.MiddleName;
                scheduledCallback.CustomerLastName = customer.LastName;
                //scheduledCallback.CustomerName = customer.LastName + ", " + customer.FirstName + " " + customer.MiddleName;
                scheduledCallback.CustomerAddressZip = customer.Zip;
            }
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
            {
                scheduledCallback.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            }

            if (callbackId != null)
            {
                ViewBag.RecordState = "Open";
                CommonHelper.ThisUserSession.ExistingCustomer = true;
                CommonHelper.ThisUserSession.NewCallback = false;
                if (Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"] == null)
                {
                    scheduledCallback.ScheduledCallback_ID = callbackId;//Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"]);
                }
                scheduledCallback.ScheduledCallback_ID = callbackId;
                scheduledCallback = objBL.GetScheduledCallbackByID(Convert.ToInt32(callbackId));
                proceedAhead = true;
            }
            else if (callInteractionId != null)
            {
                ViewBag.RecordState = "Add";
                CommonHelper.ThisUserSession.ExistingCustomer = false;
                CommonHelper.ThisUserSession.NewCallback = true;
                scheduledCallback.CallInteraction_ID = callInteractionId;
                proceedAhead = true;
            }

            //TODO: fetch all FK here
            //custLeadId = custLeadId == 0 ? 201 : custLeadId;
            //callInteractionId = callInteractionId == 0 ? 3 : callInteractionId;

            //scheduledCallback.ScheduledCallback_ID = callbackId;
            //scheduledCallback.CallInteraction_ID = callInteractionId;
            //scheduledCallback.AgentMaster_ID = null;

            if (proceedAhead)
            {
                createDropDownSources();
                return View(scheduledCallback);
            }
            else
            {
                Exception ex = new Exception("callbackId and callInteractionId are both null; either should have value");
                ex.Source = "/ScheduledController/Add";
                throw ex;
            }
        }

        public JsonResult GetData(List<SearchParams> searchParams)
        {
            if (searchParams == null)
                searchParams = new List<SearchParams>();

            int? agentId = null;
            if (CommonHelper.ThisUserSession != null)
            {
                agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
                var searchParamsForAgentID = createSearchParamSource(null, null, agentId, null, null, null);
                if (searchParamsForAgentID.Count > 0)
                    searchParams.Add(searchParamsForAgentID[0]);
            }

            var param2 = new SearchParams();

            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            var records = objBL.GetAll(searchParams);
            var orderedRecords = records.OrderByDescending(y => Convert.ToDateTime(y.Callback_Date));
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(orderedRecords, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = records.Count,
                recordsFiltered = records.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public void SetCustomerDetails(string customerDetails, int custDetailID, int custLeadID)
        {
            string[] customerDetailInParts = customerDetails.Split(new char[] { '|' }, StringSplitOptions.None);
            if (customerDetailInParts.Length > 0)
            {
                CustomerDetails customer = new CustomerDetails();
                customer.FirstName = customerDetailInParts[0];
                if (customerDetailInParts.Length > 1)
                    customer.MiddleName = customerDetailInParts[1];
                if (customerDetailInParts.Length > 2)
                    customer.LastName = customerDetailInParts[2];
                if (customerDetailInParts.Length > 3)
                    customer.Zip = customerDetailInParts[3];
                if (customerDetailInParts.Length > 4)
                    customer.Medicare_Number = customerDetailInParts[4];

                Session[CommonHelper.UserSessionKey + "_CustDetails"] = customer;
            }
            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailID;
            Session[CommonHelper.UserSessionKey + "_CustLeadID"] = custLeadID;
        }

        public ActionResult Open(int scheduledCallbackID)
        {
            if (scheduledCallbackID == 0 && Request.QueryString["callbackId"] != null)
                scheduledCallbackID = Convert.ToInt32(Request.QueryString["callbackId"]);

            ViewBag.RecordState = "Open";
            Session["ScheduledCallback_ID"] = scheduledCallbackID;
            ScheduledCallback scheduledCallback = objBL.GetScheduledCallbackByID(scheduledCallbackID);
            Session["abc"] = scheduledCallback;
            createDropDownSources();
            return View("Add", scheduledCallback);
        }

        public void IntializeExistingCallback(int scheduledCallbackID)
        {
            ViewBag.RecordState = "Open";
            Session["ScheduledCallback_ID"] = scheduledCallbackID;
            ScheduledCallback scheduledCallback = objBL.GetScheduledCallbackByID(scheduledCallbackID);
            Session["abc"] = scheduledCallback;
            createDropDownSources();
            //return View("Add", scheduledCallback);
        }

        [HttpPost]
        public JsonResult Save(ScheduledCallback scheduledCallback)
        {
            if (Session[CommonHelper.UserSessionKey + "_InteractionDate"] != null)
            {
                scheduledCallback.Appointment_Date = Convert.ToDateTime(Session[CommonHelper.UserSessionKey + "_InteractionDate"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
            {
                scheduledCallback.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] != null)
            {
                scheduledCallback.CallInteraction_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CallInteractionID"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"] != null)
            {
                scheduledCallback.ScheduledCallback_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"]);
            }
            else
            {
                scheduledCallback.AgentMaster_ID = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
                scheduledCallback.AgentName = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
            }

            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveScheduledCallback(scheduledCallback, out res);

            if (retVal)
            {
                if (res.RowCount > 0)
                {
                    Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = true;
                    if (Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"] == null)
                        Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"] = Convert.ToInt32(res.Description);
                }
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description
            }, JsonRequestBehavior.AllowGet);
        }

        private void createDropDownSources()
        {
            //LookupData objDisposition = new LookupData() { DataGroup = Constants.GROUP_DISPOSITION };
            //var dispositionLookupData = objCommon.GetLookupData(objDisposition);
            //var dispositionFieldData = CommonHelper.ConvertTo(dispositionLookupData);
            //dispositionFieldData.Insert(0, new SelectListItem { });
            //ViewData["Disposition"] = dispositionFieldData;

            LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
            var searchParamLookupData = objCommon.GetLookupData(objSearchParam2);
            ViewData["CallbackDateFrom"] = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateFrom").CodeVal;
            ViewData["CallbackDateTo"] = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateTo").CodeVal;
            
            LookupData objReminderType = new LookupData() { DataGroup = Constants.GROUP_REMINDER_TYPE };
            var reminderTypeLookupData = objCommon.GetLookupData(objReminderType);
            var reminderTypeFieldData = CommonHelper.ConvertTo(reminderTypeLookupData);
            reminderTypeFieldData.Insert(0, new SelectListItem { });
            ViewData["ReminderType"] = reminderTypeFieldData;

            LookupData objYesNo = new LookupData() { DataGroup = Constants.GROUP_YES_NO };
            var yesNoLookupData = objCommon.GetLookupData(objYesNo);
            var yesNoFieldData = CommonHelper.ConvertTo(yesNoLookupData);
            yesNoFieldData.Insert(0, new SelectListItem { });
            ViewData["YesNo"] = yesNoFieldData;

            LookupData objOpenClosed = new LookupData() { DataGroup = Constants.GROUP_OPEN_CLOSED };
            var objOpenClosedData = objCommon.GetLookupData(objOpenClosed);
            var openClosedFieldData = CommonHelper.ConvertTo(objOpenClosedData);
            //openClosedFieldData.Insert(0, new SelectListItem { });
            ViewData["CaseStatusCodes"] = openClosedFieldData;

            if (CommonHelper.ThisUserSession != null)
            {
                string agentName = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
                string agentId = Convert.ToString(CommonHelper.ThisUserSession.LoginDetails.User.AgentId);
                var agentListFieldData = new List<SelectListItem>();
                agentListFieldData.Add(new SelectListItem { Text = agentName, Value = agentId });
                ViewData["AgentList"] = agentListFieldData;
            }


        }

        private List<SearchParams> createSearchParamSource(int? CustLead_ID, int? CallInteraction_ID, int? agentMaster_ID, string fromDate, string toDate, string callbackId)
        {
            List<SearchParams> searchParamList = new List<SearchParams>();
            if (CustLead_ID != null || CallInteraction_ID != null)
            {
                SearchParams searchParams1 = new SearchParams();
                SearchParams searchParams2 = new SearchParams();
                LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam2);

                ViewData["CallbackDateFrom"] = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateFrom").CodeVal;
                ViewData["CallbackDateTo"] = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateTo").CodeVal;

                if (CustLead_ID != null)
                {
                    searchParams1.ParamGroup = "SchedlclbckPrm1";
                    searchParams1.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CustLeadID").CodeVal;
                    searchParams1.ParamVal = Convert.ToString(CustLead_ID);
                }

                if (CallInteraction_ID != null)
                {
                    searchParams2.ParamGroup = "SchedlclbckPrm1";
                    searchParams2.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallInteractionID").CodeVal;
                    searchParams2.ParamVal = Convert.ToString(CallInteraction_ID);
                }

                searchParamList.Add(searchParams1);
                searchParamList.Add(searchParams2);
            }
            else if (agentMaster_ID != null)
            {
                SearchParams agentMasterField = new SearchParams();
                LookupData objSearchParam3 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM3 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam3);
                agentMasterField.ParamGroup = "SchedlclbckPrm3";
                agentMasterField.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "AgentID").CodeVal;
                agentMasterField.ParamField = searchParamLookupData.Find(obj => obj.TxtVal == "AgentID").FieldName;
                agentMasterField.ParamVal = Convert.ToString(agentMaster_ID);
                searchParamList.Add(agentMasterField);
            }

            SearchParams searchParams3 = new SearchParams();
            SearchParams searchParams4 = new SearchParams();
            SearchParams searchParams5 = new SearchParams();

            if (!string.IsNullOrEmpty(fromDate))
            {
                LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam2);
                searchParams3.ParamGroup = "SchedlclbckPrm1";
                searchParams3.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateFrom").CodeVal;
                searchParams3.ParamVal = Convert.ToString(fromDate);
                searchParamList.Add(searchParams3);
            }

            if (!string.IsNullOrEmpty(toDate))
            {
                LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam2);
                searchParams4.ParamGroup = "SchedlclbckPrm1";
                searchParams4.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateTo").CodeVal;
                searchParams4.ParamVal = Convert.ToString(toDate);
                searchParamList.Add(searchParams4);
            }

            if (!string.IsNullOrEmpty(callbackId))
            {
                LookupData objSearchParam3 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM2 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam3);
                searchParams5.ParamGroup = "SchedlclbckPrm2";
                searchParams5.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "ScheduledCallback ID").CodeVal;
                searchParams5.ParamVal = callbackId;
                searchParamList.Add(searchParams5);
            }

            return searchParamList;
        }
    }
}