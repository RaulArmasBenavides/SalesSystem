using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SalesSystem.Data;
using SalesSystem.Library;

namespace SalesSystem.Areas.Principal.Controllers
{
    [Area("Principal")]
    public class PrincipalController : Controller
    {
        private LSetting _setting;
        private LCustomers _customer;
        public PrincipalController(
          ApplicationDbContext context)
        {
            _setting = new LSetting(context);
            _customer = new LCustomers(context);
        }
        public IActionResult Principal()
        {
            _customer.getTClientReport(0);
            return View();
        }
    }
}