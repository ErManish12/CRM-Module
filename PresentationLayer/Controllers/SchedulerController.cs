using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using CRM.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace CRM.UI.Controllers
{
    public class SchedulerController : Controller
    {
        CommonBL objCommon = new CommonBL();
        SchedulerBL objBL = new SchedulerBL();

        // GET: Scheduler
        public ActionResult AtAGlance()
        {
            createSearchParamSource();
            return View();
        }

        public JsonResult GetScheduledRecords(string recordType)
        {
            string draw = Request.Form.GetValues("draw")[0];
            string JSONString = string.Empty;
            int totalNumberOfRecords = -1;
            List<Scheduler> scheduledRecords = objBL.GetScheduledRecords(recordType, out totalNumberOfRecords);
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(scheduledRecords, Newtonsoft.Json.Formatting.None, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });

            return this.Json(new
            {
                draw = Convert.ToInt32(draw),
                recordsTotal = totalNumberOfRecords, //scheduledRecords.Count,
                recordsFiltered = scheduledRecords.Count,
                data = JSONString
            }, JsonRequestBehavior.AllowGet);

            //return null;
        }

        private void createSearchParamSource()
        {
            //fill dropdown of Search Param 1
            LookupData objSearchParam1 = new LookupData() { DataGroup = Constants.GROUP_SCHEDULER_RECORDTYPE };
            var searchParam1lookupData = objCommon.GetLookupData(objSearchParam1);
            var searchParam1Fields1 = CommonHelper.ConvertTo(searchParam1lookupData);
            searchParam1Fields1.Insert(0, new SelectListItem { });
            ViewData["SearchParam1"] = searchParam1Fields1;

            //LookupData objSearchParam2 = new LookupData() { DataGroup = Constants.GROUP_CUSTDETAIL_SEARCHPARAM2 };
            //var searchParam2lookupData = objCommon.GetLookupData(objSearchParam2);

            //ViewData["FirstNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "FirstName").CodeVal;
            //ViewData["LastNameCode"] = searchParam2lookupData.Find(obj => obj.FieldName == "LastName").CodeVal;
            //ViewData["DOB_Code"] = searchParam2lookupData.Find(obj => obj.FieldName == "DOB").CodeVal;
        }

        public JsonResult SendMail()
        {
            //SmtpClient client = new SmtpClient("smtp.office365.com");
            string smtpClient = ConfigurationManager.AppSettings["smtpClient"];
            //SmtpClient client = new SmtpClient("exlservice-com.mail.protection.outlook.com");
            SmtpClient client = new SmtpClient(smtpClient);
            client.Credentials = new NetworkCredential("CORP\biswarup84556", "Jan@2024");
            client.EnableSsl = true;
            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("hcdacrm.support@exlservice.com");
            mailMessage.To.Add("biswarup.ghosh@exlservice.com");
            mailMessage.Subject = "Hello There";
            mailMessage.Body = "Hello my friend!";
            client.Send(mailMessage);

            return this.Json(new
            {
                data = 1
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
