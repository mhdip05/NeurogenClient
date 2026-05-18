using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NeurogenClient.Models
{
    public class UserMappingRole
    {
        public string user_role_name { get; set; }
        public int user_id { get; set; }
        public int role_id { get; set; }
    }
}