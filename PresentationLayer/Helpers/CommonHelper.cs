using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CRM.Models;

namespace CRM.UI.Helpers
{
    public static class CommonHelper
    {
        public static List<SelectListItem> ConvertTo(List<UserProfile> lstLookup)
        {
            List<SelectListItem> lst = null;
            if (lstLookup.Count > 0)
            {
                lst = new List<SelectListItem>();
                for (int i = 0; i < lstLookup.Count; i++)
                {
                    UserProfile user = lstLookup[i];
                    SelectListItem obj = new SelectListItem();
                    obj.Text = "(" + (user.LastName + ", " + user.FirstName) + ")" + " - " + user.EmailId;
                    obj.Value = Convert.ToString(user.UserId);
                    lst.Add(obj);
                }
            }

            return lst;
        }
        public static List<SelectListItem> ConvertTo(List<CampaignDetails> lstLookup)
        {
            List<SelectListItem> lst = null;
            if (lstLookup.Count > 0)
            {
                lst = new List<SelectListItem>();
                for (int i = 0; i < lstLookup.Count; i++)
                {
                    CampaignDetails campaign = lstLookup[i];
                    SelectListItem obj = new SelectListItem();
                    obj.Text = campaign.Source_TFN + " - " + campaign.Source_Campaign;
                    obj.Value = Convert.ToString(campaign.Campaign_ID);
                    lst.Add(obj);
                }
            }

            return lst;
        }
        public static List<SelectListItem> ConvertTo(List<ZipInfo> lstLookup)
        {
            List<SelectListItem> lst = null;
            if (lstLookup.Count > 0)
            {
                lst = new List<SelectListItem>();
                for (int i = 0; i < lstLookup.Count; i++)
                {
                    ZipInfo zip = lstLookup[i];
                    SelectListItem obj = new SelectListItem();
                    obj.Text = zip.StateFull;// + " - " + campaign.Source_Campaign;
                    obj.Value = zip.StateShort;//Convert.ToString(campaign.Campaign_ID);
                    lst.Add(obj);
                }
            }

            return lst;
        }

        public static List<SelectListItem> ConvertTo(List<LookupData> lstLookup)
        {
            List<SelectListItem> lst = null;
            if (lstLookup.Count > 0)
            {
                lst = new List<SelectListItem>();
                for (int i = 0; i < lstLookup.Count; i++)
                {
                    SelectListItem obj = new SelectListItem();
                    obj.Text = lstLookup[i].TxtVal;
                    obj.Value = lstLookup[i].CodeVal;
                    lst.Add(obj);
                }
            }

            return lst;
        }

        public static List<SelectListItem> ConvertTo(List<KeyValuePair<int, string>> lstLookup)
        {
            List<SelectListItem> lst = null;
            if (lstLookup.Count > 0)
            {
                lst = new List<SelectListItem>();
                for (int i = 0; i < lstLookup.Count; i++)
                {
                    SelectListItem obj = new SelectListItem();
                    obj.Text = lstLookup[i].Value;
                    obj.Value = Convert.ToString(lstLookup[i].Key);
                    lst.Add(obj);
                }
            }

            return lst;
        }

        //private static string _userSessionKey = string.Empty;
        public static string UserSessionKey { get; set; }
        public static UserSession ThisUserSession
        {
            get
            {
                return (UserSession)HttpContext.Current.Session[UserSessionKey];
            }
            set
            {
                HttpContext.Current.Session[UserSessionKey] = value;
            }
        }

        //public static string SessionKey { get; set; }
        //public static bool IsUserCredInvalid
        //{
        //    get
        //    {
        //        return Convert.ToBoolean(HttpContext.Current.Session[SessionKey + "_IsUserCredInvalid"]);
        //    }
        //    set
        //    {
        //        HttpContext.Current.Session[SessionKey + "_IsUserCredInvalid"] = value;
        //    }
        //}

        //public static string UserId = "";
        ////private const string USER_SESSION_KEY = "UserSessionKey";
        //public static string UserSessionKey
        //{
        //    get
        //    {
        //        return Convert.ToString(HttpContext.Current.Session[USER_SESSION_KEY]);
        //    }
        //    set
        //    {
        //        HttpContext.Current.Session[USER_SESSION_KEY] = value;
        //    }
        //}

        private const string USER_SESSION_MODE = "UserSessionMode";
        public static string UserSessionMode
        {
            get
            {
                return Convert.ToString(HttpContext.Current.Session[USER_SESSION_MODE]);
            }
            set
            {
                HttpContext.Current.Session[USER_SESSION_MODE] = value;
            }
        }

        private const string USER_MODULE = "UserModule";
        public static string UserModule
        { 
            get { return Convert.ToString(HttpContext.Current.Session[USER_MODULE]); }
            set { HttpContext.Current.Session[USER_MODULE] = value; }
        }
    }
}
