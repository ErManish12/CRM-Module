using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Models
{
    public class DashboardStats
    {
        public int AgentID { get; set; }

        public int TotalCallbacks { get; set; }
        public int TotalPending { get; set; }
        public List<UpcomingCallback> UpcomingCallbacks { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalEnrollments_MonthToDate { get; set; }
        public int TotalEnrollments_MA { get; set; }
        public int TotalEnrollments_MS { get; set; }
        public int TotalEnrollments_PDP { get; set; }
        public int TotalEnrollments_ANC { get; set; }

        public int TotalCalls { get; set; }
        public int TotalSalesCalls { get; set; }
        public float ConversionRatio { get; set; }
        public int TotalCalls_YTD { get; set; }
        public int TotalSalesCalls_YTD { get; set; }
        public float ConversionRatio_YTD { get; set; }
        public int MA_YTD { get; set; }
        public int MS_YTD { get; set; }
        public int PDP_YTD { get; set; }
        public int ANC_YTD { get; set; }

        public int TotalCalls_MTD { get; set; }
        public int TotalSalesCalls_MTD { get; set; }
        public float ConversionRatio_MTD { get; set; }
        public int MA_MTD { get; set; }
        public int MS_MTD { get; set; }
        public int PDP_MTD { get; set; }
        public int ANC_MTD { get; set; }

        public int TotalCalls_Last7days { get; set; }
        public int TotalSalesCalls_Last7days { get; set; }
        public float ConversionRatio_Last7days { get; set; }
        public int MA_Last7days { get; set; }
        public int MS_Last7days { get; set; }
        public int PDP_Last7days { get; set; }
        public int ANC_Last7days { get; set; }

        public int TotalCalls_Last3days { get; set; }
        public int TotalSalesCalls_Last3days { get; set; }
        public float ConversionRatio_Last3days { get; set; }
        public int MA_Last3days { get; set; }
        public int MS_Last3days { get; set; }
        public int PDP_Last3days { get; set; }
        public int ANC_Last3days { get; set; }

        public int TotalCalls_Today { get; set; }
        public int TotalSalesCalls_Today { get; set; }
        public float ConversionRatio_Today { get; set; }
        public int MA_Today { get; set; }
        public int MS_Today { get; set; }
        public int PDP_Today { get; set; }
        public int ANC_Today { get; set; }
    }

    public class UpcomingCallback
    {
        public int Callback_ID { get; set; }
        public DateTime Callback_Date { get; set; }
        public string Callback_DateString { get { return Callback_Date.ToString("dd MMM yyyy"); } set { } }
        public DateTime? Callback_Time { get; set; }
        public string Callback_TimeString { get { return Convert.ToDateTime(Callback_Time).ToString("HH:mm:sss"); } set { } }
        public string Callback_Number { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Zip { get; set; }
    }
}
