using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Windows.Media.Media3D;

namespace CRM.UI.Controllers
{

    public class LoginController : Controller
    {
        LoginBL objBL = new LoginBL();
        ProviderDetailsBL objProviderBL = new ProviderDetailsBL();
        CommonBL objCommon = new CommonBL();

        public ActionResult Index()
        {
            if (CRM.UI.Helpers.CommonHelper.ThisUserSession != null)
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = string.Empty;

            if (Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] != null || CommonHelper.ThisUserSession != null)
            {
                Session[CommonHelper.UserSessionKey + "_CustDetails"] = null;
                Session[CommonHelper.UserSessionKey + "_CustDetailID"] = null;
                Session[CommonHelper.UserSessionKey + "_CustLeadID"] = null;
                Session[CommonHelper.UserSessionKey + "_CallInteractionID"] = null;
                Session[CommonHelper.UserSessionKey + "_ScheduledCallbackID"] = null;
                Session[CommonHelper.UserSessionKey + "_InteractionDate"] = null;
                Session[CommonHelper.UserSessionKey + "_EnrollmentDetails"] = null;
                Session[CommonHelper.UserSessionKey + "_CustQuoteID"] = null;
                CommonHelper.ThisUserSession.SearchCustomer = false;
                CommonHelper.ThisUserSession.NewCustomer = false;
                CommonHelper.ThisUserSession.ExistingCustomer = false;
                CommonHelper.ThisUserSession.SearchLead = false;
                CommonHelper.ThisUserSession.NewLead = false;
                CommonHelper.ThisUserSession.ExistingLead = false;
                CommonHelper.ThisUserSession.NewInteraction = false;
                CommonHelper.ThisUserSession.ExistingInteraction = false;
                CommonHelper.ThisUserSession.NewCallback = false;
                CommonHelper.ThisUserSession.ExistingCallback = false;
                CommonHelper.ThisUserSession.NewQuotation = false;
                CommonHelper.ThisUserSession.ExistingQuotation = false;
                CommonHelper.ThisUserSession.ConfirmEnrollment = false;

                Login model = new Login();
                model.Stats = CommonHelper.ThisUserSession.UserDashboardStats;
                //return View("Index", model);

                int agentId = -1;
                string userRole = string.Empty;
                createSearchParamSource();
                List<Role> roles = GetRolesForUsers(CommonHelper.ThisUserSession.LoginDetails.User.UserId);
                if (roles != null && roles.Count > 0)
                {
                    if (!string.IsNullOrEmpty(model.SelectedRole))
                        userRole = roles.FirstOrDefault(x => x.RoleID == Convert.ToInt32(model.SelectedRole))?.RoleName;
                    else
                        userRole = roles.FirstOrDefault()?.RoleName;
                }
                if (CommonHelper.ThisUserSession != null)
                    agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
                CommonHelper.ThisUserSession.LoginDetails.User.UserRole = userRole;

                //ViewData["CustLeadIDParam"] = CustLead_ID;
                //ViewData["CallInteractionIDParam"] = CallInteraction_ID;
                var searchParams = createSearchParamSource(null, null, agentId);

                var records = (new ScheduledCallbacksBL()).GetAll(searchParams);
                var todaysRecords = records.Where(x => Convert.ToDateTime(x.Callback_Date) == DateTime.Now.Date).OrderBy(y => Convert.ToDateTime(y.Callback_Time)).Take(5);
                ViewData["TodaysCallbacks"] = todaysRecords;
                var orderedRecords = records.Where(x => Convert.ToDateTime(x.Callback_Date) >= DateTime.Now.Date).OrderBy(y => y.Callback_Date).Take(5);
                //Apply filter to fetch top 5 //
                //then save it in view data
                //read this data in view and make links for callback in 15
                ViewData["Upcoming5Callbacks"] = orderedRecords;
                Session["UserRole"] = CommonHelper.ThisUserSession.LoginDetails.User.UserRole;
                if (userRole == Constants.PROVIDER_ADMIN)
                {
                    return RedirectToAction("Dashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_USERAGENT)
                {
                    return RedirectToAction("AgentDashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_QA)
                {
                    return RedirectToAction("QADashboard", "Provider");
                }
                else
                {
                    return View("Mainpage", model);
                }
            }

            CommonHelper.UserSessionKey = null;
            CommonHelper.ThisUserSession = null;

            return View();
        }

        public JsonResult FetchUpcoming5Callbacks(string selectedDate)
        {
            int agentId = -1;
            if (CommonHelper.ThisUserSession != null)
                agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;

            var searchParams = createSearchParamSource(agentId, string.Empty);
            var records = (new ScheduledCallbacksBL()).GetAll(searchParams);
            var orderedRecords = records.OrderBy(y => Convert.ToDateTime(y.Callback_Date)).ThenBy(y => Convert.ToDateTime(y.Callback_Time));
            string JSONString = string.Empty;
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(orderedRecords, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FetchCallbacksForSelectedDate(string selectedDate)
        {
            int agentId = -1;
            if (CommonHelper.ThisUserSession != null)
                agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;

            var searchParams = createSearchParamSource(agentId, selectedDate);
            var records = (new ScheduledCallbacksBL()).GetAll(searchParams);
            var orderedRecords = records.OrderBy(y => Convert.ToDateTime(y.Callback_Time));
            string JSONString = string.Empty;
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(orderedRecords, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Navigate()
        {
            return RedirectToAction("Search", "CustomerDetails");
        }

        [HttpPost]
        public ActionResult Index(Login model)
        {
            ScheduledCallbacksBL objBL = new ScheduledCallbacksBL();
            int? agentId = null;
            string userRole = string.Empty;
            if (CommonHelper.ThisUserSession == null)
            {
                if (ModelState.IsValid)
                {
                    UserProfile userDetails = new UserProfile();
                    bool isValid = isValidUser(model, out userDetails);

                    if (isValid)
                    {
                        string userNameForKey = userDetails.FirstName + userDetails.LastName;
                        Random rnd = null;
                        rnd = new Random();

                        int randomNumber = rnd.Next();
                        string key = userNameForKey + "_" + DateTime.Now.ToString("yyyy-MM-dd") + "_" + randomNumber;

                        string mode = "new";
                        CommonHelper.UserSessionKey = key;
                        CommonHelper.ThisUserSession = new UserSession
                        {
                            SessionKey = key,
                            SessionMode = mode,
                            LoginDetails = new UserSession.LoginSessionDetails
                            {
                                User = userDetails,
                                Start = DateTime.Now
                            }
                        };
                        //return RedirectToAction("Search", "CustomerDetails");
                        //CommonHelper.IsUserCredInvalid = false;
                        model.Stats = new DashboardStats();
                        model.Stats.TotalCallbacks = 30;
                        model.Stats.TotalPending = 10;
                        model.Stats.UpcomingCallbacks = new List<UpcomingCallback>();
                        UpcomingCallback upcoming = new UpcomingCallback() { Callback_Number = "9988776655", Callback_Date = DateTime.Now, Customer_Name = "Def, Abc", Callback_Time = DateTime.Now, Customer_Zip = "23242" };
                        model.Stats.UpcomingCallbacks.Add(upcoming);
                        model.Stats.TotalEnrollments = 200;
                        model.Stats.TotalEnrollments_MonthToDate = 20;
                        model.Stats.TotalEnrollments_MA = 7;
                        model.Stats.TotalEnrollments_MS = 5;
                        model.Stats.TotalEnrollments_PDP = 4;
                        model.Stats.TotalEnrollments_ANC = 3;

                        CommonHelper.ThisUserSession.UserDashboardStats = model.Stats;
                    }
                    else
                    {
                        return View("Index");
                    }
                }
                else
                {
                    return View("Index");
                }
                createSearchParamSource();
                List<Role> roles = GetRolesForUsers(model.UserId);
                if (roles != null && roles.Count > 0)
                {
                    if (!string.IsNullOrEmpty(model.SelectedRole))
                        userRole = roles.FirstOrDefault(x => x.RoleID == Convert.ToInt32(model.SelectedRole))?.RoleName;
                    else
                        userRole = roles.FirstOrDefault()?.RoleName;
                }
                if (CommonHelper.ThisUserSession != null)
                    agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
                    CommonHelper.ThisUserSession.LoginDetails.User.UserRole = userRole;

                var searchParams = createSearchParamSource(null, null, agentId);

                var records = (new ScheduledCallbacksBL()).GetAll(searchParams);
                var todaysRecords = records.Where(x => Convert.ToDateTime(x.Callback_Date) == DateTime.Now.Date).OrderBy(y => Convert.ToDateTime(y.Callback_Time)).Take(5);
                ViewData["TodaysCallbacks"] = todaysRecords;
                var orderedRecords = records.Where(x => Convert.ToDateTime(x.Callback_Date) >= DateTime.Now.Date).OrderBy(y => y.Callback_Date).Take(5);
                //Apply filter to fetch top 5 //
                //then save it in view data
                //read this data in view and make links for callback in 15
                ViewData["Upcoming5Callbacks"] = orderedRecords;
                Session["UserRole"] = CommonHelper.ThisUserSession.LoginDetails.User.UserRole;
                Session["UserId"] = CommonHelper.ThisUserSession.LoginDetails.User.UserId;

                if (userRole == Constants.PROVIDER_ADMIN)
                {
                    //Trigger Email Notification to All User
                    objProviderBL.TriggerEmailNotification();
                    return RedirectToAction("Dashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_USERAGENT)
                {
                    return RedirectToAction("AgentDashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_QA)
                {
                    return RedirectToAction("QADashboard", "Provider");
                }
                else
                {
                    return View("Mainpage", model);
                }
            }
            else
            {
                createSearchParamSource();
                if (CommonHelper.ThisUserSession != null)
                    agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
                userRole = CommonHelper.ThisUserSession.LoginDetails.User.UserRole;

                var searchParams = createSearchParamSource(null, null, agentId);

                var records = objBL.GetAll(searchParams);
                //Apply filter to fetch top 5 //
                //then save it in view data
                //read this data in view and make links for callback in 15
                ViewData["Upcoming5Callbacks"] = records;
                Session["UserRole"] = CommonHelper.ThisUserSession.LoginDetails.User.UserRole;
                Session["UserId"] = CommonHelper.ThisUserSession.LoginDetails.User.UserId;
                if (userRole == Constants.PROVIDER_ADMIN)
                {
                    //Trigger Email Notification to All User
                    return RedirectToAction("Dashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_USERAGENT)
                {
                    return RedirectToAction("AgentDashboard", "Provider");
                }
                else if (userRole == Constants.PROVIDER_QA)
                {
                    return RedirectToAction("QADashboard", "Provider");
                }
                else
                {
                    return View("Mainpage", model);
                }
            }
        }

        public ActionResult Logout()
        {
            if (CommonHelper.ThisUserSession != null)
            {
                CommonHelper.ThisUserSession.SessionMode = string.Empty;
                CommonHelper.ThisUserSession = null;
            }
            Session[CommonHelper.UserSessionKey + "_RouteToLandingPage"] = null;
            Session[CommonHelper.UserSessionKey] = null;
            return RedirectToAction("Index", "Login");
        }

        public JsonResult GetAgentPerfStats()
        {
            int agentId = CommonHelper.ThisUserSession.LoginDetails.User.AgentId;
            DashboardStats dash = (new CommonBL()).GetStatsForAgent(agentId);
            string JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(dash, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        private void createSearchParamSource()
        {
            //fill dropdown of Search Param 1
            //LookupData objSearchParam1 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM1 };
            //var searchParam1lookupData = objCommon.GetLookupData(objSearchParam1);
            List<SelectListItem> searchParam1Fields1 = new List<SelectListItem>();
            SelectListItem obj = new SelectListItem();
            obj.Text = "YTD";
            obj.Value = "YTD";
            searchParam1Fields1.Add(obj);
            obj = new SelectListItem();
            obj.Text = "MTD";
            obj.Value = "MTD";
            searchParam1Fields1.Add(obj);
            obj = new SelectListItem();
            obj.Text = "Last 3 days";
            obj.Value = "Last3days";
            searchParam1Fields1.Add(obj);
            obj = new SelectListItem();
            obj.Text = "Last 7 days";
            obj.Value = "Last7days";
            searchParam1Fields1.Add(obj);
            obj = new SelectListItem();
            obj.Text = "Today";
            obj.Value = "Today";
            searchParam1Fields1.Add(obj);

            ViewData["SearchParam1"] = searchParam1Fields1;
        }

        private bool isValidUser(Login model, out UserProfile loggedInUser)
        {
            loggedInUser = null;
            bool retVal = objBL.CheckUserCred(model, out loggedInUser);

            return retVal;
        }

        private List<Role> GetRolesForUsers(string UserID)
        {
            return objBL.GetUserRoles(UserID);
        }

        [AllowAnonymous]
        [HttpGet]
        public JsonResult GetAllRoles(string username)
        {
            List<Role> roles = objBL.GetUserRoles(username);
            return Json(roles, JsonRequestBehavior.AllowGet);
        }

        private List<SearchParams> createSearchParamSource(int? CustLead_ID, int? CallInteraction_ID, int? agentMaster_ID)
        {
            List<SearchParams> searchParamList = new List<SearchParams>();
            CommonBL objCommon = new CommonBL();
            if (agentMaster_ID != null)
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

            return searchParamList;
        }

        private List<SearchParams> createSearchParamSource(int? agentMaster_ID, string selectedDate)
        {
            List<SearchParams> searchParamList = new List<SearchParams>();
            if (agentMaster_ID != null)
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

            if (!string.IsNullOrEmpty(selectedDate))
            {
                LookupData objSearchParam3 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam3);
                searchParams3.ParamGroup = "SchedlclbckPrm1";
                searchParams3.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateFrom").CodeVal;
                searchParams3.ParamVal = Convert.ToString(selectedDate);
                searchParamList.Add(searchParams3);

                LookupData objSearchParam4 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                searchParamLookupData = objCommon.GetLookupData(objSearchParam4);
                searchParams4.ParamGroup = "SchedlclbckPrm1";
                searchParams4.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateTo").CodeVal;
                searchParams4.ParamVal = Convert.ToString(selectedDate);
                searchParamList.Add(searchParams4);
            }
            else
            {
                LookupData objSearchParam3 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 };
                var searchParamLookupData = objCommon.GetLookupData(objSearchParam3);
                searchParams3.ParamGroup = "SchedlclbckPrm1";
                searchParams3.ParamCode = searchParamLookupData.Find(obj => obj.TxtVal == "CallbackDateFrom").CodeVal;
                searchParams3.ParamVal = Convert.ToString(DateTime.Now.ToString("yyyy-MM-dd"));
                searchParamList.Add(searchParams3);
            }

            return searchParamList;
        }

        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ChangePassword(ChangePassword changePassword)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                            .SelectMany(x => x.Errors)
                                            .Select(x => x.ErrorMessage));
                return Json(new { success = false, message = errors });
            }

            bool passwordValid = objBL.CheckUserPassword(changePassword.UserName, changePassword.ConfirmPassword);

            if (!passwordValid)
            {
                return Json(new { success = false, message = "Current password is incorrect." });
            }

            // Update new password in DB
            bool val = objBL.UpdateUserPassword(changePassword.UserName, changePassword.NewPassword);

            if (!val)
            {
                return Json(new { success = false, message = "Something went wrong." });
            }

            return Json(new { success = true, message = "Password changed successfully." });

        }
    }
}
