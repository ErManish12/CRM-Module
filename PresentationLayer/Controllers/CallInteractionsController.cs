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
    public class CallInteractionsController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CustomerDetailsBL objBL2 = new CustomerDetailsBL();
        CallInteractionsBL objBL = new CallInteractionsBL();
        CustomerLeadsBL objLeadsBL = new CustomerLeadsBL();

        //[HttpPost]
        public ActionResult Search(int? CustLeadID)
        {
            if (Request.QueryString.AllKeys.Contains("mode") && Request.QueryString["mode"] == "Edit")
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = "Edit";

            bool containsModule = Request.QueryString.AllKeys.Contains("module");
            if (containsModule)
                CRM.UI.Helpers.CommonHelper.UserModule = System.Web.HttpUtility.UrlDecode(Convert.ToString(Request.QueryString["module"])); //Regex.Unescape(Convert.ToString(Request.QueryString["module"]));

            if (CommonHelper.ThisUserSession == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                CommonHelper.ThisUserSession.SearchCustomer = true;
            }

            createSearchParamSource();
            //List<CustomerDetails> records = new List<CustomerDetails>();
            //return View(records);
            return View();
        }

        //[HttpPost]
        public ActionResult GetData(List<SearchParams> searchParams)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            var records = objBL2.GetAll(searchParams);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = records.Count,
                recordsFiltered = records.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInteractions(int custLeadId)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string start= Request.Form.GetValues("start")[0];
            string length = Request.Form.GetValues("length")[0];
            int totalRecords = 0;
            List <CallInteractions> interactions = objBL.GetAnyByLead(custLeadId, Convert.ToInt32(length), Convert.ToInt32(start), out totalRecords);

            CustomerDetails customer = null;
            if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
            {
                customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
            }
            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(interactions, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                customerFirstName = customer.FirstName, //Convert.ToString(Session["CustomerFirstName"]),
                customerLastName = customer.LastName, //Convert.ToString(Session["CustomerLastName"]),
                customerZip = customer.Zip, //Convert.ToString(Session["CustomerZip"]),
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Find(int custDetailId)
        {
            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;
            CustomerDetails customer = (CustomerDetails)Session["abc"];
            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(customer, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult Add(string searchParams)
        //{
        //    List<string> urlParams = new List<string>();

        //    CustomerDetails modelCustomer = new CustomerDetails();
        //    if (!string.IsNullOrEmpty(searchParams))
        //    {
        //        if (searchParams.Contains("$"))
        //        {
        //            string[] paramsToCheck = searchParams.Split('$');
        //            urlParams.AddRange(paramsToCheck);
        //        }
        //        else
        //        {
        //            urlParams.Add(searchParams);
        //        }

        //        for (int i = 0; i < urlParams.Count; i++)
        //        {
        //            string urlParamCode = urlParams[i].Split(':')[0];
        //            string urlParamVal = urlParams[i].Split(':')[1];
        //            if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM1_PHONE)
        //            {
        //                modelCustomer.Phone = urlParamVal;
        //            }
        //            else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM1_MEDICARENUMBER)
        //            {
        //                modelCustomer.Medicare_Number = urlParamVal;
        //            }
        //            else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_FNAME)
        //            {
        //                modelCustomer.FirstName = urlParamVal;
        //            }
        //            else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_LNAME)
        //            {
        //                modelCustomer.LastName = urlParamVal;
        //            }
        //            else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_DOB)
        //            {
        //                DateTime customerDOB = new DateTime();
        //                if (DateTime.TryParse(urlParamVal, out customerDOB))
        //                {
        //                    modelCustomer.DOB = customerDOB;
        //                }
        //            }
        //        }
        //    }
        //    //else
        //    //{
        //    //    modelCustomer.DOB = new DateTime(DateTime.Now.Year - 65, DateTime.Now.Month, DateTime.Now.Day);
        //    //    modelCustomer.PartA_EffectiveDate = DateTime.Now;
        //    //    modelCustomer.PartB_EffectiveDate = DateTime.Now;
        //    //}

        //    if (CommonHelper.ThisUserSession != null)
        //    {
        //        modelCustomer.LastAgent = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
        //        modelCustomer.LastAgent_ID = Convert.ToString(CommonHelper.ThisUserSession.LoginDetails.User.AgentId);
        //    }

        //    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = null;
        //    Session["abc"] = null;
        //    ViewBag.RecordState = "Add";
        //    CommonHelper.ThisUserSession.ExistingCustomer = false;
        //    CommonHelper.ThisUserSession.NewCustomer = true;
        //    createDropDownSources();

        //    return View(modelCustomer);
        //}

        public JsonResult GetCustomerLeadsData(int custDetailId)
        {
            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;

            //Session[CommonHelper.UserSessionKey + "_CustDetails"] = objBL.GetOne(custDetailId);

            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            var leadsForCustomer = objBL2.GetLeadAndInteractionSummary(custDetailId, 5, 0);
            //Session[CommonHelper.UserSessionKey + "CustomerFirstName"] = leadsForCustomer.FirstName;
            //Session[CommonHelper.UserSessionKey + "CustomerLastName"] = leadsForCustomer.LastName;
            //Session[CommonHelper.UserSessionKey + "CustomerZip"] = leadsForCustomer.Zip;
            //Session["CustomerAndLeads"] = leadsForCustomer;
            //int leadsRemoved = leadsForCustomer.Leads.RemoveAll(t1 => t1.CaseStatusCode == Constants.CODE_OPEN_CLOSED_CLOSED);

            Session[CommonHelper.UserSessionKey + "_CustDetails"] = 
                new CustomerDetails { FirstName = leadsForCustomer.FirstName, LastName = leadsForCustomer.LastName, Zip = leadsForCustomer.Zip };

            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(leadsForCustomer.Leads, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = leadsForCustomer.Leads.Count,
                recordsFiltered = leadsForCustomer.Leads.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Add(int? callInteractionId, int? custLeadId)
        {
            bool proceedAhead = (custLeadId != null || callInteractionId != null);
            if (!proceedAhead)
            {
                Exception ex = new Exception("custLeadId and custDetailId are both null; either should have value");
                ex.Source = "/CallInteractions/Add";
                throw ex;
            }

            CallInteractions interaction = new CallInteractions();
            if (callInteractionId != null)
            {
                ViewBag.RecordState = "Open";
                CommonHelper.ThisUserSession.NewInteraction = false;
                CommonHelper.ThisUserSession.ExistingInteraction = true;
                interaction = objBL.GetOne(Convert.ToInt32(callInteractionId));
            }
            else if (custLeadId != null) //((custLeadId == null && Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null) || custLeadId != null)
            {
                ViewBag.RecordState = "Add";
                CommonHelper.ThisUserSession.NewInteraction = true;
                CommonHelper.ThisUserSession.ExistingInteraction = false;
                if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] == null)
                {
                    Session[CommonHelper.UserSessionKey + "_CustLeadID"] = custLeadId;
                }

                //int? __custLeadId = custLeadId != null ? Convert.ToInt32(custLeadId) : (int?)Session[CommonHelper.UserSessionKey + "_CustLeadID"];
                //CustomerLeads lead = objLeadsBL.GetOne(__custLeadId);
                CustomerLeads lead = objLeadsBL.GetOne(custLeadId);
                interaction = new CallInteractions
                {
                    CustomerFullName = lead.CustomerName,
                    CustomerAddressZip = lead.CustomerAddressZip,
                    CustLead_ID = lead.CustLead_ID,
                    AgentMaster_ID = lead.AgentMaster_ID,
                    AgentName = lead.AgentName,
                    CustDetail_ID = Convert.ToInt32(lead.CustDetail_ID),
                    PrevCaseStatusID = Convert.ToString(lead.PrevCaseStatusID),
                    CaseStatusID = lead.CaseStatusID,
                    CaseStatusCode = lead.CaseStatusCode,
                    CaseStatusText = lead.CaseStatusText,
                    PrevIssueType = Convert.ToString(lead.PreIssueType),
                    PrevSubIssueID = Convert.ToString(lead.PreIssueSubID),
                    PrevTierID = Convert.ToString(lead.PrevTier),
                    Priority = Convert.ToString(lead.PriorityID),
                    UrgencyID = Convert.ToString(lead.Urgency),
                    ImpactID = Convert.ToString(lead.ImpactID),
                    TierID = Convert.ToString(lead.Tier),
                    SubIssueID = Convert.ToString(lead.SubIssueID),
                    IssueType = Convert.ToString(lead.IssueType),
                    //InteractionDate = Convert.ToDateTime(lead.CreatedDate)
                    InteractionDate = DateTime.Now
                };
                //var planId = 0;
                int totalRecords = 0;
                List<CallInteractions> lastInteractions = objBL.GetAnyByLead(Convert.ToInt32(custLeadId), 5, 0, out totalRecords);
                if (lastInteractions.Count > 0)
                {
                    CallInteractions lastInteractionMade = lastInteractions[0];
                    interaction.PlanId = lastInteractionMade.PlanId;
                    interaction.PlanName = Convert.ToString(lastInteractionMade.PlanId);
                    interaction.Product = lastInteractionMade.Product;
                    interaction.ContractNumber = lastInteractionMade.ContractNumber;
                    interaction.PBP_Number = lastInteractionMade.PBP_Number;
                }
                Session[CommonHelper.UserSessionKey + "_InteractionDate"] = interaction.InteractionDate;
                if (Session[CommonHelper.UserSessionKey + "_CustDetails"] != null)
                {
                    CustomerDetails customer = (CustomerDetails)Session[CommonHelper.UserSessionKey + "_CustDetails"];
                    if (string.IsNullOrWhiteSpace(interaction.FirstName) && string.IsNullOrWhiteSpace(interaction.LastName) && 
                        string.IsNullOrWhiteSpace(interaction.CustomerAddressZip))
                    {
                        interaction.FirstName = customer.FirstName;
                        interaction.LastName = customer.LastName;
                        //interaction.CustomerFullName = customer.LastName + ", " + customer.FirstName + " " + customer.MiddleName;
                        interaction.CustomerAddressZip = customer.Zip;
                    }
                }
            }
            createDropDownSources();
            return View(interaction);
        }

        public JsonResult GetOne(int? callInteractionId)
        {
            CallInteractions interaction = new CallInteractions();
            interaction = objBL.GetOne(Convert.ToInt32(callInteractionId));
            //if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] == null)
            //{
            //    Session[CommonHelper.UserSessionKey + "_CustLeadID"] = interaction.CustLead_ID;
            //}
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] == null)
            {
                Session[CommonHelper.UserSessionKey + "_CallInteractionID"] = interaction.CallInteraction_ID;
            }
            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(interaction, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Save(CallInteractions interaction)
        {
            DateTime interactionStartDate = Convert.ToDateTime(Session[CommonHelper.UserSessionKey + "_InteractionDate"]);
            TimeSpan interactionStartTime = interactionStartDate.TimeOfDay;
            TimeSpan interactionEndTime = DateTime.Now.TimeOfDay;
            TimeSpan interactionDuration = (interactionEndTime - interactionStartTime);

            interaction.InteractionDate = interactionStartDate;//.ToUniversalTime();
            interaction.InteractionDuration = interactionDuration;
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
            {
                interaction.CustDetail_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_CustLeadID"] != null)
            {
                interaction.CustLead_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustLeadID"]);
            }
            if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] != null)
            {
                interaction.CallInteraction_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CallInteractionID"]);
            }
            interaction.PlanName = string.Empty;

            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveCallInteraction(interaction, out res);

            if (retVal)
            {
                if (res.RowCount > 0)
                {
                    if (Session[CommonHelper.UserSessionKey + "_CallInteractionID"] == null)
                        Session[CommonHelper.UserSessionKey + "_CallInteractionID"] = Convert.ToInt32(res.Description);

                    if (interaction.IssueCode == Constants.CODE_DISP_NOT_INTERESTED)
                        Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = true;
                }
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description,
                custLeadId = interaction.CustLead_ID
            }, JsonRequestBehavior.AllowGet);
        }

        private void createDropDownSources()
        {
            //LookupData objStatus = new LookupData() { DataGroup = Constants.GROUP_OPEN_CLOSED };
            //var caseStatusLookupData = objCommon.GetLookupData(objStatus);
            //var caseStatusFieldData = CommonHelper.ConvertTo(caseStatusLookupData);
            //ViewData["CaseStatus"] = caseStatusFieldData;
            LookupData objIssueID = new LookupData() { DataGroup = Constants.GROUP_DISPOSITION, ModuleName = Constants.MODULENMAME_INTERACTIONS, FieldName = Constants.FLDNAME_ISSUEID };
            var issueIDLookupData = objCommon.GetLookupData(objIssueID);
            var issueIDFieldData = CommonHelper.ConvertTo(issueIDLookupData);
            issueIDFieldData.Insert(0, new SelectListItem { });
            ViewData["IssueID"] = issueIDFieldData;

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
            var planFieldData = CommonHelper.ConvertTo(planData);
            planFieldData.Insert(0, new SelectListItem { });
            ViewData["PlanMaster"] = planFieldData;
        }

        public JsonResult GetPlanDetails(int planID)
        {
            SearchParamsForPlan planSearch = new SearchParamsForPlan
            {
                ColumnNames = "Id, PlanName, Product, ContractNumber, PBPNumber", //"PlanId, PlanName, Product, ContractNumber, PBPNumber",
                PlanID = planID,
                PlanIDs = string.Empty,
                PlanName = string.Empty,
                Product = string.Empty,
                ContractNumber = string.Empty,
                PBPNumber = string.Empty
            };
            var planData = objCommon.GetPlanDetails(planSearch);

            return this.Json(new
            {
                product = planData.Product,
                contractNumber = planData.ContractNumber,
                pbpNumber = planData.PBPNumber
            }, JsonRequestBehavior.AllowGet);
        }

        private void createSearchParamSource()
        {
            //fill dropdown of Search Param 1
            LookupData objSearchParam1 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM1 };
            var searchParam1lookupData = objCommon.GetLookupData(objSearchParam1);
            var searchParam1Fields1 = CommonHelper.ConvertTo(searchParam1lookupData);
            ViewData["SearchParam1"] = searchParam1Fields1;

            LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM2 };
            var searchParam2lookupData = objCommon.GetLookupData(objSearchParam2);

            ViewData["FirstNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "FirstName").CodeVal;
            ViewData["LastNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "LastName").CodeVal;
            ViewData["DOB_Code"] = searchParam2lookupData.Find(obj => obj.FieldName == "DOB").CodeVal;
        }
    }
}