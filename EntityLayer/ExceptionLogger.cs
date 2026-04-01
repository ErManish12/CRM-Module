using System;

namespace CRM.Models
{
    public class ExceptionLogger
    {
        public Guid SessionGuid { get; set; }
        public string AppUrl { get; set; }
        public string ApplicationName { get; set; }
        public string ExceptionArea { get; set; }
        public string ExceptionMessage { get; set; }
        public string ExceptionDetail { get; set; }
        public string ServerName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
