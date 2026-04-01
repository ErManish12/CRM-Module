using CRM.DataLayer;
using CRM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.BusinessLayer
{
    public class LoginBL
    {
        LoginDL objDL = new LoginDL();

        public bool CheckUserCred(Login userLoginCreds, out UserProfile loggedInUser)
        {
            loggedInUser = null;
            bool retVal = false;
            DataTable dt = objDL.CheckUserCred(userLoginCreds.UserId, userLoginCreds.Password);
            DataRow dr = dt.Rows[0];
            int status = Convert.ToInt32(dr["Status"]);

            retVal = status == 1;

            string statusDescription = Convert.ToString(dr["Description"]);
            if (retVal)
            {
                loggedInUser = new UserProfile { UserId = userLoginCreds.UserId, FirstName = Convert.ToString(dr["FirstName"]), MiddleName = Convert.ToString(dr["MiddleName"]), LastName = Convert.ToString(dr["LastName"]), EmailId = Convert.ToString(dr["EmailId"]), UserType = Convert.ToString(dr["EmailId"]), AgentId = Convert.ToInt32(dr["Agent_ID"]), Active = Convert.ToBoolean(dr["Active"]), UserRole = Convert.ToString(dr["UserRole"]) };
            }

            return retVal;
        }

        public List<Role> GetUserRoles(string UserID)
        {
            List<Role> roles = new List<Role>();
            DataTable dt = objDL.GetUserRoles(UserID);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Role role = new Role
                    {
                        RoleID = Convert.ToInt32(dr["RoleID"]),
                        RoleName = Convert.ToString(dr["RoleName"])
                    };
                    roles.Add(role);
                }
            }

            return roles;
        }

        public bool CheckUserPassword(string userName, string password)
        {
            bool retVal = false;
            return retVal = objDL.CheckUserPassword(userName, password);
        }

        public bool UpdateUserPassword(string userName, string newPassword)
        {
            return objDL.UpdateUserPassword(userName, newPassword);
        }
    }
}
