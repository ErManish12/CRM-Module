using CRM.Models;
using System.Collections.Generic;
using System.Web.Mvc;
using CRM.BusinessLayer;
using CRM.Common;
using CRM.UI.Helpers;
using System;
using System.Net;
using System.Linq;
using System.Text.RegularExpressions;

namespace CRM.Controllers
{
    public class CustomerDetailsController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CustomerDetailsBL objBL = new CustomerDetailsBL();
        CustomerLeadsBL objLeadsBL = new CustomerLeadsBL();

        public ActionResult Search()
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
            List<CustomerDetails> records = new List<CustomerDetails>();
            return View(records);
        }

        //[HttpPost]
        public ActionResult GetData(List<SearchParams> searchParams)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            var records = objBL.GetAll(searchParams);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(records, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = records.Count,
                recordsFiltered = records.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Open(int custDetailId)
        {
            ViewBag.RecordState = "Open";
            CommonHelper.ThisUserSession.ExistingCustomer = true;
            CommonHelper.ThisUserSession.NewCustomer = false;
            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;
            CustomerDetails customer = objBL.GetOne(custDetailId);
            Session["abc"] = customer;
            createDropDownSources();
            return View("Add", customer);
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

        public ActionResult Add(string searchParams)
        {
            List<string> urlParams = new List<string>();

            CustomerDetails modelCustomer = new CustomerDetails();
            if (!string.IsNullOrEmpty(searchParams))
            {
                if (searchParams.Contains("$"))
                {
                    string[] paramsToCheck = searchParams.Split('$');
                    urlParams.AddRange(paramsToCheck);
                }
                else
                {
                    urlParams.Add(searchParams);
                }

                for (int i = 0; i < urlParams.Count; i++)
                {
                    string urlParamCode = urlParams[i].Split(':')[0];
                    string urlParamVal = urlParams[i].Split(':')[1];
                    if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM1_PHONE)
                    {
                        modelCustomer.Phone = urlParamVal;
                    }
                    else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM1_MEDICARENUMBER)
                    {
                        modelCustomer.Medicare_Number = urlParamVal;
                    }
                    else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_FNAME)
                    {
                        modelCustomer.FirstName = urlParamVal;
                    }
                    else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_LNAME)
                    {
                        modelCustomer.LastName = urlParamVal;
                    }
                    else if (urlParamCode == Constants.CODE_CUSTDETAIL_SEARCHPARAM2_DOB)
                    {
                        DateTime customerDOB = new DateTime();
                        if (DateTime.TryParse(urlParamVal, out customerDOB))
                        {
                            modelCustomer.DOB = customerDOB;
                        }
                    }
                }
            }
            //else
            //{
            //    modelCustomer.DOB = new DateTime(DateTime.Now.Year - 65, DateTime.Now.Month, DateTime.Now.Day);
            //    modelCustomer.PartA_EffectiveDate = DateTime.Now;
            //    modelCustomer.PartB_EffectiveDate = DateTime.Now;
            //}

            if (CommonHelper.ThisUserSession != null)
            {
                modelCustomer.LastAgent = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
                modelCustomer.LastAgent_ID = Convert.ToString(CommonHelper.ThisUserSession.LoginDetails.User.AgentId);
            }

            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = null;
            Session["abc"] = null;
            ViewBag.RecordState = "Add";
            CommonHelper.ThisUserSession.ExistingCustomer = false;
            CommonHelper.ThisUserSession.NewCustomer = true;
            createDropDownSources();

            return View(modelCustomer);
        }

        public ActionResult GetZipInfo(string zipCode)
        {
            List<ZipInfo> listOfZipInfo = objCommon.GetZipInfo(Convert.ToInt32(zipCode), true);
            ZipInfo zipCodeInfo = new ZipInfo();
            if (listOfZipInfo != null && listOfZipInfo.Count > 0)
            {
                zipCodeInfo = listOfZipInfo[0];
            }

            return this.Json(new
            {
                zipCode = zipCodeInfo.ZipCode,
                state = zipCodeInfo.StateFull,
                city = zipCodeInfo.City,
                country = zipCodeInfo.Country
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Save(CustomerDetails customer)
        {
            //ViewBag.RecordState = "Add";
            createDropDownSources();
            //todo: add the record

            int? custDetailId = null;
            if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] != null)
            {
                custDetailId = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);
            }
            else
            {
                if (CommonHelper.ThisUserSession != null)
                {
                    customer.LastAgent = CommonHelper.ThisUserSession.LoginDetails.User.FullName;
                    customer.LastAgent_ID = Convert.ToString(CommonHelper.ThisUserSession.LoginDetails.User.AgentId);
                }
            }
            customer.CustDetail_ID = custDetailId; //Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CustDetailID"]);

            DbResponse res = new DbResponse();
            bool retVal = objBL.SaveCustomerDetails(customer, out res);

            string[] resParams = null;
            string isNewRecord = string.Empty;
            string genCustDetailId = string.Empty;
            if (retVal)
            {
                resParams = res.Description.Split('|');
                isNewRecord = resParams[0].Split(':')[1];
                genCustDetailId = resParams[1].Split(':')[1];
                if (Session[CommonHelper.UserSessionKey + "_CustDetailID"] == null)
                {
                    Session[CommonHelper.UserSessionKey + "_CustDetailID"] = genCustDetailId;
                }
            }

            if (isNewRecord == "1")
            {
                Session[CommonHelper.UserSessionKey + "_CustDetails"] =
                    new CustomerDetails
                    {
                        CustDetail_ID = Convert.ToInt32(genCustDetailId),
                        FirstName = customer.FirstName,
                        MiddleName = customer.MiddleName,
                        LastName = customer.LastName,
                        Zip = customer.Zip,
                        Medicare_Number = customer.Medicare_Number
                    };
            }

            return this.Json(new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description,
                newRecord = isNewRecord,
                custDetailId = genCustDetailId
            }, JsonRequestBehavior.AllowGet);
        }

        public void ClearSidebarAndNavigateBack()
        {
            CommonHelper.ThisUserSession.NewCustomer = false;
            CommonHelper.ThisUserSession.ExistingCustomer = false;
        }

        public JsonResult GetCustomerLeadsData(int custDetailId)
        {
            Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;

            Session[CommonHelper.UserSessionKey + "_CustDetails"] = objBL.GetOne(custDetailId);

            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            var leadsForCustomer = objBL.GetLeadAndInteractionSummary(custDetailId, 5, 0); //objLeadsBL.GetAnyUsingCustDetailID(custDetailId);
            //Session[CommonHelper.UserSessionKey + "CustomerFirstName"] = leadsForCustomer.FirstName;
            //Session[CommonHelper.UserSessionKey + "CustomerLastName"] = leadsForCustomer.LastName;
            //Session[CommonHelper.UserSessionKey + "CustomerZip"] = leadsForCustomer.Zip;
            //Session["CustomerAndLeads"] = leadsForCustomer;
            int leadsRemoved = leadsForCustomer.Leads.RemoveAll(t1 => t1.CaseStatusCode == Constants.CODE_OPEN_CLOSED_CLOSED);

            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(leadsForCustomer.Leads, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = leadsForCustomer.Leads.Count,
                recordsFiltered = leadsForCustomer.Leads.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        private void createDropDownSources()
        {
            LookupData objGender = new LookupData() { DataGroup = Constants.GROUP_GENDER };
            var genderLookupData = objCommon.GetLookupData(objGender);
            var genderFieldData = CommonHelper.ConvertTo(genderLookupData);
            genderFieldData.Insert(0, new SelectListItem { });
            ViewData["Gender"] = genderFieldData;

            LookupData objContactPref = new LookupData() { DataGroup = Constants.GROUP_CONTACT_PREF };
            var contactPrefLookupData = objCommon.GetLookupData(objContactPref);
            var contactPrefFieldData = CommonHelper.ConvertTo(contactPrefLookupData);
            contactPrefFieldData.Insert(0, new SelectListItem { });
            ViewData["ContactPref"] = contactPrefFieldData;

            LookupData objYesNo = new LookupData() { DataGroup = Constants.GROUP_YES_NO };
            var yesNoLookupData = objCommon.GetLookupData(objYesNo);
            var yesNoFieldData = CommonHelper.ConvertTo(yesNoLookupData);
            yesNoFieldData.Insert(0, new SelectListItem { });
            ViewData["YesNo"] = yesNoFieldData;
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
