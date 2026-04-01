using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Xml;
using System.Xml.Serialization;


namespace CRM.Common
{
    public class Util
    {
        public string ConvertTimeToAMPM(TimeSpan ts)
        {
            DateTime time = DateTime.Today + ts;
            String result = time.ToString("hh:mm tt");
            return result;
        }

        public static void SendMail(String Message, String DistributeTo, String Subject)
        {
            MailMessage MailMsg = new MailMessage();

            try
            {
                string strEmailFrom = ConfigurationManager.AppSettings["FromAddress"].ToString();
                string strSMTPHost = ConfigurationManager.AppSettings["IPADDRESS"].ToString();

                if (!String.IsNullOrEmpty(strSMTPHost))
                {
                    MailMsg.From = new MailAddress(strEmailFrom.Trim(), ConfigurationManager.AppSettings["MailBoxName"]);
                    if (!(String.IsNullOrEmpty(DistributeTo)))
                    {
                        String[] strToArray;
                        String strToAddress;

                        strToArray = DistributeTo.Split(';');
                        strToAddress = strToArray[0];

                        MailMsg.To.Add(new MailAddress(strToAddress));

                        if (strToArray.Length > 1)
                        {
                            // Repeat the To addresses 
                            for (int k = strToArray.GetLowerBound(0) + 1; k <= strToArray.GetUpperBound(0); k++)
                            {
                                strToAddress = strToArray[k];
                                if (!String.IsNullOrEmpty(strToAddress))
                                    MailMsg.To.Add((strToAddress));
                            }
                        }

                        MailMsg.BodyEncoding = Encoding.Default;
                        MailMsg.Subject = Subject.Trim();
                        MailMsg.Body = Message;
                        MailMsg.Priority = MailPriority.High;
                        MailMsg.IsBodyHtml = true;

                        SmtpClient client = new SmtpClient(strSMTPHost);
                        client.Send(MailMsg);
                    }
                }
            }
            catch (Exception ExceptionObject)
            {

            }
            finally
            {
                MailMsg.Dispose();
            }
        }

        public static String ObjectToXMLGeneric<T>(T filter)
        {
            string xml = null;
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;

            using (System.IO.StringWriter sw = new System.IO.StringWriter())
            {
                using (XmlWriter xw = XmlWriter.Create(sw, settings))
                {
                    System.Xml.Serialization.XmlSerializer xs = new System.Xml.Serialization.XmlSerializer(typeof(T));
                    System.Xml.Serialization.XmlSerializerNamespaces ns = new System.Xml.Serialization.XmlSerializerNamespaces();
                    ns.Add("", "");
                    xs.Serialize(xw, filter, ns);
                    try
                    {
                        xml = sw.ToString();
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }
                }
            }

            return xml;
        }

        public static string DateFormat(string date)
        {
            DateTime dt = Convert.ToDateTime(date);
            string[] fullDate = dt.ToString("yyyy-MM-ddTHH:mm:ss").Split('T');
            //string[] fullDate = dt.ToString("MM-dd-yyyyTHH:mm:ss").Split('T');
            return fullDate[0];
        }

        public static string GetStringDataFrom(object valueSource)
        {
            return (valueSource == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(valueSource))) ? string.Empty : Convert.ToString(valueSource);
        }

        public static int? GetNullableIntDataFrom(object valueSource)
        {
            int? val;
            if (valueSource == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(valueSource)))
            {
                val = null;
            }
            else
            {
                val = Convert.ToInt32(valueSource);
            }
            return val;
        }
        public static Int64? GetNullableInt64DataFrom(object valueSource)
        {
            Int64? val;
            if (valueSource == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(valueSource)))
            {
                val = null;
            }
            else
            {
                val = Convert.ToInt64(valueSource);
            }
            return val;
        }

        public static DateTime? GetNullableDatetimeDataFrom(object valueSource)
        {
            DateTime? val;
            if (valueSource == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(valueSource)))
            {
                val = null;
            }
            else
            {
                val = Convert.ToDateTime(valueSource);
            }
            return val;
        }

        public static string ConvertListToXml<T>(List<T> list)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (var stringWriter = new StringWriter())
            {
                serializer.Serialize(stringWriter, list);
                return stringWriter.ToString();
            }
        }

    }

    public static class Constants
    {
        public static string GROUP_CODE2TABLE = "MdlCde2TblNme";
        public static string CODE_CUSTDETAILS = "M001";
        public static string CODE_CUSTLEADS = "M002";
        public static string CODE_CALLINTERACTIONS = "M003";
        public static string GROUP_CUSTDETAIL_SEARCHPARAM1 = "CustDtlSrchPrm1";
        public static string GROUP_CUSTDETAIL_SEARCHPARAM2 = "CustDtlSrchPrm2";
        public static string CODE_CUSTDETAIL_SEARCHPARAM1_PHONE = "C001";
        public static string CODE_CUSTDETAIL_SEARCHPARAM1_MEDICARENUMBER = "C002";
        public static string CODE_CUSTDETAIL_SEARCHPARAM2_FNAME = "C003";
        public static string CODE_CUSTDETAIL_SEARCHPARAM2_LNAME = "C004";
        public static string CODE_CUSTDETAIL_SEARCHPARAM2_DOB = "C005";
        public static string GROUP_CUSTDETAIL_SEARCHPARAM3 = "CustDtlSrchPrm3";
        public static string CODE_CUSTDETAIL_SEARCHbyID = "C007";
        public static string GROUP_GENDER = "Gender";
        public static string GROUP_CONTACT_PREF = "ContactPref";
        public static string GROUP_CUSTLEAD_SEARCHPARAM1 = "CustLdSrchPrm1";
        public static string CODE_CUSTLEAD_SEARCHbyCUSTDETAILID = "CL001";
        public static string CODE_CUSTLEAD_SEARCHbyCUSTLEADID = "CL002";
        public static string CODE_CUSTLEAD_SEARCHbyCaseStatus = "CL003";
        public static string GROUP_OPEN_CLOSED = "OpenClosed";
        public static string CODE_OPEN_CLOSED_OPEN = "OC001";
        public static string CODE_OPEN_CLOSED_CLOSED = "OC002";
        public static string GROUP_CALLINTERACTIONS_SEARCHPARAM1 = "CallInterctnSrchPrm1";
        public static string CODE_CALLINTERACTIONS_SEARCHbyCUSTLEADID = "C001";
        public static string GROUP_CALLINTERACTIONS_SEARCHPARAM2 = "CallInterctnSrchPrm2";
        public static string CODE_CALLINTERACTIONS_SEARCHbyCALLINTERACTIONID = "C002";
        public static string GROUP_DISPOSITION = "Disposition";
        public static string MODULENMAME_INTERACTIONS = "Call Interactions";
        public static string FLDNAME_ISSUEID = "IssueID";
        public static string GROUP_YES_NO = "YesNo";
        public static string GROUP_QUOTATION_STATUS = "CustQuoteStatus";
        public static string CODE_SCHEDULEDCALLBACK = "M004";
        public static string GROUP_SCHEDULEDCALLBACK_SEARCHPARAM1 = "SchedlclbckPrm1";
        public static string GROUP_SCHEDULEDCALLBACK_SEARCHPARAM2 = "SchedlclbckPrm2";
        public static string CODE_SCHEDULEDCALLBACK_SEARCHBYID = "SC005";
        public static string MODULENMAME_QUOTATION = "Customer Quotation";
        public static string FLD_STATUS = "Status";
        public static string CODE_QUOTE_PROVIDED = "DS001";
        public static string CODE_NOT_INTERESTED = "DS003";
        public static string CODE_DISP_NOT_INTERESTED = "D004";
        public static string CODE_CAMPAIGNDETAILS = "M007";
        public static string GROUP_SCHEDULEDCALLBACK_SEARCHPARAM3 = "SchedlclbckPrm3";
        public static string CODE_AGENTMASTER_ID = "AgentMaster_ID";
        public static string GROUP_CAMPAIGN_TYPE = "CMPGNTYP";
        public static string GROUP_WAVES = "CMPGNWAV";
        public static string GROUP_SAMPLE_SELECTION = "CMPGNSMPLSEL";
        public static string GROUP_TENURE = "CMPGNTNRE";
        public static string GROUP_PRODUCT = "CMPGNPRD";
        public static string GROUP_DECILE = "CMPGNDECILE";
        public static string GROUP_CAMPAIGN_TABLE_NAME = "CAMPAIGNTBLNM";
        public static string GROUP_SCHEDULER_RECORDTYPE = "SCHDLRCRDTYPE";
        public static string CODE_SCHEDULER_RECORDTYPE_CAMPAIGN = "SRT001";
        public static string CODE_SCHEDULER_RECORDTYPE_CALLBACK = "SRT002";
        public static string GROUP_RECURRENCE_TYPE = "CMPGNREC";
        public static string GROUP_RECURRENCE_MONTH = "CMPGNRECMNTH";
        public static string GROUP_CAMPAIGN_BRAND = "CMPGNBRANDS";
        public static string CODE_TABLE_AGENTMASTER = "M008";
        public static string GROUP_REMINDER_TYPE = "ReminderType";
        public static string PROVIDER_USERAGENT = "UserAgent";
        public static string PROVIDER_ADMIN = "Admin";
        public static string PROVIDER_QA = "QA";
        public static string PROVIDER_SUPERVISOR_QA = "Supervisor with QA";
        public static string PROVIDER_USERAGENT_QA = "UserAgent with QA";
    }
}
