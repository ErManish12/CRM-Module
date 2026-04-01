using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRM.UI.Controllers
{
    public class CampaignController : Controller
    {
        CommonBL objCommon = new CommonBL();
        CampaignBasicDetailsBL objBL = new CampaignBasicDetailsBL();

        public ActionResult Search()
        {
            CheckSession();

            if (Request.QueryString.AllKeys.Contains("mode") && Request.QueryString["mode"] == "CampaignSearch")
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = "CampaignSearch";

            CampaignBasicDetails modelCampaignBasicDetails = new CampaignBasicDetails();

            LookupData objCampaignType = new LookupData() { DataGroup = Constants.GROUP_CAMPAIGN_TYPE };
            var campaignTypeLookupData = objCommon.GetLookupData(objCampaignType);
            var campaignTypeFieldData = CommonHelper.ConvertTo(campaignTypeLookupData);
            campaignTypeFieldData.Insert(0, new SelectListItem { });
            ViewData["CampaignType"] = campaignTypeFieldData;

            return View(modelCampaignBasicDetails);
        }

        public ActionResult GetAllCampaignBasicDetails(string campaignName, string campaignType, string start_Date)
        {

            string JSONString = string.Empty;

            var lstCampaignBasicDetails = objBL.SearchCampaignBasicDetails(campaignName, campaignType, start_Date);

            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(lstCampaignBasicDetails, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            CommonHelper.ThisUserSession.NewCampaign = false;
            string draw = Request.Form.GetValues("draw")[0];
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = lstCampaignBasicDetails.Count,
                recordsFiltered = lstCampaignBasicDetails.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);


        }

        public ActionResult BasicDetails()
        {
            CheckSession();

            if (Request.QueryString.AllKeys.Contains("mode") && Request.QueryString["mode"] == "CampaignAdd")
                CRM.UI.Helpers.CommonHelper.ThisUserSession.SessionMode = "CampaignAdd";

            CommonHelper.ThisUserSession.NewCampaign = true;
            CampaignBasicDetails modelCampaignBasicDetails = new CampaignBasicDetails();
            createDropDownSources();
            return View(modelCampaignBasicDetails);
        }

        public ActionResult FilterCriteria(long campaignID, int type)
        {
            CheckSession();

            getDropDownSources();
            CampaignBasicDetails modelCampaignBasicDetails = new CampaignBasicDetails();
            modelCampaignBasicDetails = objBL.GetCampaignBasicDetails(campaignID);

            CampaignFilter modelCampaignFilter = new CampaignFilter();
            modelCampaignFilter.Sample_Selection = modelCampaignBasicDetails.Sample_Selection;

            if (type == 2)//edit filter criteria
            {
                modelCampaignFilter = objBL.GetCampaignFilterCriteria(campaignID, "edit_filter_criteria");
                //modelCampaignFilter.Criteria_Decile = "CD004";
                //modelCampaignFilter.Customer_TableName = "CTN01";
                //modelCampaignFilter.Criteria_Tenure = "CTN002";
                //modelCampaignFilter.Criteria_Product = "CP002";
                //modelCampaignFilter.Criteria_State = modelCampaignFilter.Criteria_State.Split(',');
                //modelCampaignFilter.TargetVolume = "1234";
            }

            modelCampaignFilter.Campaign_ID = campaignID;

            return View(modelCampaignFilter);
        }

        /// <summary>
        /// Save Csv upload in case of sample upload
        /// </summary>
        /// <param name="campaignId"></param>
        /// <returns></returns>
        public JsonResult csvFileUpload(string campaignId)
        {
            bool isExecuted = false;
            if (Request.Files != null && Request.Files.Count > 0)
            {
                using (var reader = new StreamReader(Request.Files[0].InputStream))
                {
                    isExecuted = objBL.UploadCsvData(reader, Convert.ToInt64(campaignId)) > 0;
                    CommonHelper.ThisUserSession.NewCampaign = true;
                    if (Session[CommonHelper.UserSessionKey + "_Campaign_ID"] == null)
                    {
                        Session[CommonHelper.UserSessionKey + "_Campaign_ID"] = campaignId;
                    }
                }
            }
            return this.Json(new
            {
                data = isExecuted,
                campaignId = campaignId
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Save Camapign Basic Details
        /// </summary>
        /// <param name="campaignBasicDetails"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Save(CampaignBasicDetails campaignBasicDetails)
        {
            string Agent_ID = Convert.ToString(CommonHelper.ThisUserSession.LoginDetails.User.AgentId);
            DbResponse res = new DbResponse();
            campaignBasicDetails.Agent_ID = Agent_ID;
            bool retVal = objBL.SaveCampaignBasicDetails(campaignBasicDetails, out res);

            string[] resParams = null;
            string genCampaignId = string.Empty;
            //if (retVal)
            //{
            resParams = res.Description.Split('|');
            genCampaignId = resParams[0].Split(':')[1];
            if (Session[CommonHelper.UserSessionKey + "_Campaign_ID"] == null)
            {
                Session[CommonHelper.UserSessionKey + "_Campaign_ID"] = genCampaignId;
            }
            //  }


            return this.Json(
            new
            {
                rowCount = res.RowCount,
                status = res.Status,
                description = res.Description,
                campaignId = genCampaignId
            }
            , JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Save Camapign Filter Criteria
        /// </summary>
        /// <param name="filterCriteria"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveCampaign(CampaignFilter filterCriteria)
        {
            // Session[CommonHelper.UserSessionKey + "_CampaignID"] = 11;
            bool affectedrow = false;
            //if (Session[CommonHelper.UserSessionKey + "_CampaignID"] != null)
            //{
            //filterCriteria.Campaign_ID = Convert.ToInt32(Session[CommonHelper.UserSessionKey + "_CampaignID"]);
            affectedrow = objBL.SaveCampaignFilterCriteria(filterCriteria);

            CommonHelper.ThisUserSession.NewCampaign = true;
            if (Session[CommonHelper.UserSessionKey + "_Campaign_ID"] == null)
            {
                Session[CommonHelper.UserSessionKey + "_Campaign_ID"] = filterCriteria.Campaign_ID;
            }
            // }
            return this.Json(new { data = affectedrow, campaignId = filterCriteria.Campaign_ID }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditBasicDetails(long campaignID)
        {
            //ViewBag.RecordState = "Open";
            //CommonHelper.ThisUserSession.ExistingCustomer = true;
            //CommonHelper.ThisUserSession.NewCustomer = false;
            //Session[CommonHelper.UserSessionKey + "_CustDetailID"] = custDetailId;
            //CustomerDetails customer = objBL.GetOne(custDetailId);
            CommonHelper.ThisUserSession.NewCampaign = false;
            Session[CommonHelper.UserSessionKey + "_CampaignID"] = campaignID;

            createDropDownSources();
            CampaignBasicDetails modelCampaignBasicDetails = new CampaignBasicDetails();
            modelCampaignBasicDetails = objBL.GetCampaignBasicDetails(campaignID);

            return View("BasicDetails", modelCampaignBasicDetails);
        }

        private void createDropDownSources()
        {
            //LookupData objCampaignBrand = new LookupData() { DataGroup = Constants.GROUP_CAMPAIGN_BRAND };
            var nonLoginUsersLookupData = objCommon.GetUserInfo(null, " UserType IN (\'Project Owner\', \'Stakeholder\')");
            var projectOwnerUsers = 
                from projectOwner in nonLoginUsersLookupData 
                where (Convert.ToString(projectOwner.UserType).ToLower() == "project owner") 
                select projectOwner;
            var projectOwnersFieldData = CommonHelper.ConvertTo(projectOwnerUsers.ToList());
            projectOwnersFieldData.Insert(0, new SelectListItem { });
            ViewData["ProjectOwnerUsers"] = projectOwnersFieldData;

            var stakeholderUsers =
                from projectOwner in nonLoginUsersLookupData
                where (Convert.ToString(projectOwner.UserType).ToLower() == "stakeholder")
                select projectOwner;
            var stakeholdersFieldData = CommonHelper.ConvertTo(stakeholderUsers.ToList());
            stakeholdersFieldData.Insert(0, new SelectListItem { });
            ViewData["StakeholderUsers"] = stakeholdersFieldData;

            LookupData objCampaignBrand = new LookupData() { DataGroup = Constants.GROUP_CAMPAIGN_BRAND };
            var campaignBrandLookupData = objCommon.GetLookupData(objCampaignBrand);
            var campaignBrandFieldData = CommonHelper.ConvertTo(campaignBrandLookupData);
            campaignBrandFieldData.Insert(0, new SelectListItem { });
            ViewData["CampaignBrand"] = campaignBrandFieldData;

            LookupData objCampaignType = new LookupData() { DataGroup = Constants.GROUP_CAMPAIGN_TYPE };
            var campaignTypeLookupData = objCommon.GetLookupData(objCampaignType);
            var campaignTypeFieldData = CommonHelper.ConvertTo(campaignTypeLookupData);
            campaignTypeFieldData.Insert(0, new SelectListItem { });
            ViewData["CampaignType"] = campaignTypeFieldData;

            LookupData objRecurrenceType = new LookupData() { DataGroup = Constants.GROUP_RECURRENCE_TYPE };
            var recurrenceTypeLookupData = objCommon.GetLookupData(objRecurrenceType);
            var recurrenceTypeFieldData = CommonHelper.ConvertTo(recurrenceTypeLookupData);
            recurrenceTypeFieldData.Insert(0, new SelectListItem { });
            ViewData["RecurrenceType"] = recurrenceTypeFieldData;

            LookupData objCalendarMonths = new LookupData() { DataGroup = Constants.GROUP_RECURRENCE_MONTH };
            var calendarMonthsLookupData = objCommon.GetLookupData(objCalendarMonths);
            var calendarMonthsFieldData = CommonHelper.ConvertTo(calendarMonthsLookupData);
            calendarMonthsFieldData.Insert(0, new SelectListItem { });
            ViewData["CalendarMonths"] = calendarMonthsFieldData;
                
            LookupData objWaves = new LookupData() { DataGroup = Constants.GROUP_WAVES };
            var wavesLookupData = objCommon.GetLookupData(objWaves);
            var wavesFieldData = CommonHelper.ConvertTo(wavesLookupData);
            wavesFieldData.Insert(0, new SelectListItem { });
            ViewData["Waves"] = wavesFieldData;

            LookupData objSampleSelection = new LookupData() { DataGroup = Constants.GROUP_SAMPLE_SELECTION };
            var sampleSelectionLookupData = objCommon.GetLookupData(objSampleSelection);
            var sampleSelectionFieldData = CommonHelper.ConvertTo(sampleSelectionLookupData);
            sampleSelectionFieldData.Insert(0, new SelectListItem { });
            ViewData["SampleSelection"] = sampleSelectionFieldData;
        }

        public JsonResult GetCalendarMonths()
        {
            string JSONString = string.Empty;
            LookupData objCalendarMonths = new LookupData() { DataGroup = Constants.GROUP_RECURRENCE_MONTH };
            var calendarMonthsLookupData = objCommon.GetLookupData(objCalendarMonths);
            var calendarMonthsFieldData = CommonHelper.ConvertTo(calendarMonthsLookupData);
            calendarMonthsFieldData.Insert(0, new SelectListItem { });
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(calendarMonthsFieldData, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            return this.Json(new
            {
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        private void getDropDownSources()
        {
            LookupData objCampaignTblNm = new LookupData() { DataGroup = Constants.GROUP_CAMPAIGN_TABLE_NAME };
            var tblNmLookupData = objCommon.GetLookupData(objCampaignTblNm);
            var tblNmFieldData = CommonHelper.ConvertTo(tblNmLookupData);
            //tblNmFieldData.Insert(0, new SelectListItem { });
            ViewData["Campaign_Table_Name"] = tblNmFieldData;

            LookupData objTenure = new LookupData() { DataGroup = Constants.GROUP_TENURE };
            var tenureLookupData = objCommon.GetLookupData(objTenure);
            var tenureFieldData = CommonHelper.ConvertTo(tenureLookupData);
            tenureFieldData.Insert(0, new SelectListItem { });
            ViewData["Tenure"] = tenureFieldData;

            LookupData objProduct = new LookupData() { DataGroup = Constants.GROUP_PRODUCT };
            var productLookupData = objCommon.GetLookupData(objProduct);
            var productFieldData = CommonHelper.ConvertTo(productLookupData);
            productFieldData.Insert(0, new SelectListItem { });
            ViewData["Product"] = productFieldData;

            LookupData objDecile = new LookupData() { DataGroup = Constants.GROUP_DECILE };
            var DecileLookupData = objCommon.GetLookupData(objDecile);
            var DecileFieldData = CommonHelper.ConvertTo(DecileLookupData);
            DecileFieldData.Insert(0, new SelectListItem { });
            ViewData["Decile"] = DecileFieldData;

            List<ZipInfo> listOfZipInfo = objCommon.GetStateInfo();
            var StateFieldData = CommonHelper.ConvertTo(listOfZipInfo);
            StateFieldData.Insert(0, new SelectListItem { });
            ViewData["State"] = StateFieldData;
        }

        public ActionResult CustomerList(long campaignID)
        {
            CheckSession();
            string JSONString = string.Empty;
            CampaignFilter campaignFilter = objBL.GetCampaignFilterCriteria(campaignID, "filter_criteria");
            //CommonHelper.ThisUserSession.NewCampaign = false;
            //Session[CommonHelper.UserSessionKey + "_CampaignID"] = campaignID;

            /*JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(lstCampaignFilterCustomerList, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });

            string draw = Request.Form.GetValues("draw")[0];
            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = lstCampaignFilterCustomerList.Count,
                recordsFiltered = lstCampaignFilterCustomerList.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);*/

            return View(campaignFilter);
        }
        public JsonResult GetEmailTemplate(string campaignType)
        {
            string res = objCommon.GetEmailTemplate(campaignType);

            return this.Json(res, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCustStateInfo()
        {
            List<ZipInfo> listOfZipInfo = objCommon.GetStateInfo();

            return this.Json(new
            {
                data = listOfZipInfo
            }, JsonRequestBehavior.AllowGet);
        }
        private ActionResult CheckSession()
        {
            if (CommonHelper.ThisUserSession == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else return null;
        }

        [HttpPost]
        public JsonResult SaveCampaignCustomerList(string campaignID)
        {
            int affectedrow = objBL.SaveCampaignFilterCriteria(Convert.ToInt64(campaignID));
            return this.Json(new { data = affectedrow, campaignId = campaignID }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCampaignCustomerList(long campaignID)
        {
            // CheckSession();
            string JSONString = string.Empty;
            List<CampaignCustomer> CampaignCustomerList = null;
            if (campaignID > 0)
            {
                CampaignCustomerList = objBL.GetCampaignCustomerList(campaignID);
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(CampaignCustomerList, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
            }
            ////CommonHelper.ThisUserSession.NewCampaign = false;
            //            string draw = Request.Form.GetValues("draw")[0];
            return this.Json(new
            {
                //  draw = Convert.ToInt32(draw),
                recordsTotal = (campaignID > 0 && CampaignCustomerList!=null) ? CampaignCustomerList.Count : 0,
                recordsFiltered = (campaignID > 0 && CampaignCustomerList != null) ? CampaignCustomerList.Count : 0,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetMailPreviewForCustomer(CampaignCustomer customerDetail)
        {
            string campaignType = customerDetail.Campaign_Type;

            CampaignEmail campMail = objBL.GetEmailForCampaign(campaignType, (long)customerDetail.Campaign_ID);
            string mailBody = campMail.MailBody;
            mailBody = mailBody.Replace("[Company Name]", campMail.Brand);
            mailBody = mailBody.Replace("[Customer Name]", customerDetail.Customer_Name);

            return this.Json(mailBody, JsonRequestBehavior.AllowGet);
        }
    }
}