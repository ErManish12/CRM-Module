using CRM.Models;
using CRM.DataLayer;

namespace CRM.BusinessLayer
{
    public class ExceptionLoggerBL
    {
        static CRM.DataLayer.ExceptionLoggerDL log;

        public ExceptionLoggerBL()
        {
            log = new ExceptionLoggerDL();
        }

        public int SaveErrorLogDetails(ExceptionLogger objExceptionLogger)
        {
            return log.SaveErrorLogDetails(objExceptionLogger);
        }
    }
}
