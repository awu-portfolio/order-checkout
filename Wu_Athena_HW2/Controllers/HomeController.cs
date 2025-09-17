// Author: Athena Wu
// Date: September 26, 2025
// Assignment: Homework 2

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Wu_Athena_HW2.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Wu_Athena_HW2.Controllers
{
    public class HomeController : Controller
    {
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CheckoutWalkup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult WalkupTotals(WalkupOrder WalkupOrder)
        {
            // Return to previous view of input is not valid

            if (!ModelState.IsValid)
            {
                return View("CheckoutWalkup", WalkupOrder);
            }

            // Continue if input is valid

            WalkupOrder.CustomerType = CustomerTypes.Walkup;
            WalkupOrder.CalcTotals();
            return View(WalkupOrder);
        }

        public IActionResult CheckoutWholesale()
        {
            return View();
        }

        [HttpPost]
        public IActionResult WholesaleTotals(WholesaleOrder WholesaleOrder)
        {
            // Return to previous view of input is not valid

            if (!ModelState.IsValid)
            {
                return View("CheckoutWholesale", WholesaleOrder);
            }

            // Continue if input is valid

            WholesaleOrder.CustomerType = CustomerTypes.Wholesale;
            WholesaleOrder.CalcTotals();
            return View(WholesaleOrder);
        }
    }
}

