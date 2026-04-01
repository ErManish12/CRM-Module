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
    public class LoginController : Controller
    {
        LoginBL objBL = new LoginBL();

        public ActionResult Index()
        {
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
               // return View("Index", model);
                return View("Index", model);
            }

            CommonHelper.UserSessionKey = null;
            CommonHelper.ThisUserSession = null;

            return View();
        }

        public ActionResult Navigate()
        {
            return RedirectToAction("Search", "CustomerDetails");
        }

            [HttpPost]
        public ActionResult Index(Login model)
        {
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
                        #region Session for Random number generator - commented
                        //Uncomment the below code only if you are planning to reset the Session key during active application use by the user
                        //if (Session[userNameForKey + "_RandomGenerator"] == null)
                        //{
                        //    rnd = new Random();
                        //    Session[userNameForKey + "_RandomGenerator"] = rnd;
                        //}
                        //else
                        //{
                        //    rnd = (Random)Session[userNameForKey + "_RandomGenerator"];
                        //}
                        #endregion

                        //comment the below line of code in case you uncomment the above lines of code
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
                        //return View("Index");
                    }
                }
                else
                {
                    //return View("Index");
                }
                createSearchParamSource();
                return View("Mainpage", model);
            }
            else
            {
                if (model.Mode == "new" || model.Mode == "edit")
                {
                    CommonHelper.ThisUserSession.SessionMode = model.Mode;
                    return RedirectToAction("Search", "CustomerDetails");
                }
                else if (model.Mode == "callback")
                {
                    CommonHelper.ThisUserSession.SessionMode = model.Mode;
                    return RedirectToAction("Search", "CustomerDetails");
                }
                //if (model.Mode == "new")
                //{
                //    var routeValues = new System.Web.Routing.RouteValueDictionary {
                //                              { "searchParams", null }
                //                            };
                //    return RedirectToAction("Add", "CustomerDetails", routeValues);
                //}
                //else if (model.Mode == "edit")
                //{
                //    return RedirectToAction("Search", "CustomerDetails");
                //}
                else
                {
                    model.Stats = new DashboardStats();
                    model.Stats = CommonHelper.ThisUserSession.UserDashboardStats;
                    createSearchParamSource();
                    return View("Mainpage", model);
                }
            }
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
            SelectListItem obj1 = new SelectListItem();
            obj1.Text = "MTD";
            obj1.Value = "MTD";
            searchParam1Fields1.Add(obj1);


            ViewData["SearchParam1"] = searchParam1Fields1;

           
        }
        private bool isValidUser(Login model, out UserProfile loggedInUser)
        {
            loggedInUser = null;
            bool retVal = objBL.CheckUserCred(model, out loggedInUser);

            return retVal;
        }
    }
}