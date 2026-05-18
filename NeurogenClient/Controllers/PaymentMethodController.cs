using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NeurogenClient.Models;

namespace NeurogenClient.Controllers
{
    public class PaymentMethodController : Controller
    {
        // GET: DeliveryAdvice
        public ActionResult Index()
        {        
            return View();
        }
    }
}