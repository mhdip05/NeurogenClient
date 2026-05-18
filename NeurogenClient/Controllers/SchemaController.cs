using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NeurogenClient.Controllers
{
    public class SchemaController : Controller
    {
        // GET: Schema
        public ActionResult CreateSection()
        {
            return View();
        }
        public ActionResult SectionList()
        {
            return View();
        }
        public ActionResult CreatePage()
        {
            return View();
        } 
        public ActionResult PageList()
        {
            return View();
        }
        public ActionResult PageDetails(int schema_master_id, string pageName)
        {
            ViewBag.schema_master_id = schema_master_id;
            ViewBag.pageName = pageName;
            return View();
        }
      
    }
}