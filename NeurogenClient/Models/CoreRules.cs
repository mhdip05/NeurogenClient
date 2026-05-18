using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using Newtonsoft.Json;

namespace NeurogenClient.Models
{
    public class CoreRules
    {
        public static string httpRequest()
        {

            string http = "http://localhost:61007/"; //" 
            //string http = "http://103.110.59.126:6020/"; //Local Server Final;
            //string http = "http://103.110.59.125:3020/"; //Local Server Training;
            return http;
        }

        public static bool ListPermission(int roleId, string controllerName, string actionName)
        {
            try
            {
                WebClient wbClient = new WebClient();
                string url = httpRequest();
                var data = wbClient.DownloadString(url + "UserPermissionPartial/GetFormPermissionMenuRoleByRoleID?role_id=" + roleId);

                List<RolePermission> lstPermissionModels = JsonConvert.DeserializeObject<List<RolePermission>>(data);

                Console.WriteLine(lstPermissionModels);

                string controllername = controllerName;
                string actionname = actionName;

                RolePermission find =
                    lstPermissionModels.FirstOrDefault(ls => ls.control_controller == controllername && ls.control_action == actionname);
                if (find != null && (find.control_status == "True" || find.control_status == "true"))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool ListPermissionByUser(int userId, int roleid, string controllerName, string actionName)
        {
            try
            {
                WebClient wbClient = new WebClient();
                string url = httpRequest();
                var data = wbClient.DownloadString(url + "UserPermissionPartial/GetFormPermissionMenuRole?role_id=" + roleid + "&&user_id=" + userId);

                List<RolePermission> lstPermissionModels = JsonConvert.DeserializeObject<List<RolePermission>>(data);

                Console.WriteLine(lstPermissionModels);

                string controllername = controllerName;
                string actionname = actionName;

                RolePermission find =
                    lstPermissionModels.FirstOrDefault(ls => ls.control_controller == controllername && ls.control_action == actionname);
                if (find != null && (find.control_status == "true" || find.control_status == "True"))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool UserPermission(string roleid, string userid, string conName, string actionName)
        {
            try
            {
                WebClient wbClient = new WebClient();
                string url = httpRequest();
                var data = wbClient.DownloadString(url + "UserPermission/GetPagePermission?role_id=" + roleid + "&user_id="+userid);

                List<RolePermission> lstPermissionModels = JsonConvert.DeserializeObject<List<RolePermission>>(data);


                string controllername = conName;
                string actionname = actionName;

                RolePermission find =
                    lstPermissionModels.FirstOrDefault(ls => ls.control_controller.ToLower() == controllername.ToLower() && ls.control_action.ToLower() == actionname.ToLower());
                if (find != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}