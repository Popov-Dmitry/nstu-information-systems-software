using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;

namespace POIS1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Result(string first, string second, string sign)
        {
            switch (sign)
            {
                case "+":
                    ViewBag.Message = int.Parse(first) + int.Parse(second);
                    break;
                case "-":
                    ViewBag.Message = int.Parse(first) - int.Parse(second);
                    break;
                case "*":
                    ViewBag.Message = int.Parse(first) * int.Parse(second);
                    break;
                case "/":
                    ViewBag.Message = float.Parse(first) / float.Parse(second);
                    break;
            }
            return View();
        }
    }
}