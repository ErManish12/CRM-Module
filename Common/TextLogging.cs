using System;
using System.Configuration;
using System.IO;

namespace CRM.Common
{
    public class TextLogging

    {
        public static void WriteInText(String message)
        {
            try

            {
                string fileNameWithPath = ConfigurationManager.AppSettings["LogFileName"];
                using (StreamWriter sw = new StreamWriter(fileNameWithPath, true))
                {
                    sw.WriteLine(FormatTextMessage(message));
                    sw.Close();
                }
            }
            catch (Exception ex)
            {
                // No more handling required.
            }
        }

        private static string FormatTextMessage(string message)
        {
            return Environment.NewLine + Environment.NewLine + Environment.NewLine + "==========================================================================" + DateTime.Now + "==========================================================================" + Environment.NewLine + Environment.NewLine + message + Environment.NewLine;
        }
    }
}


  