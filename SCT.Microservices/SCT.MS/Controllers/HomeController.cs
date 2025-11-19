using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common;
using System;

namespace SCT.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostMiddleware hostMiddleware;
        public HomeController(ILogger<HomeController> logger, IWebHostMiddleware hostMiddleware)
        {
            _logger = logger;
            this.hostMiddleware = hostMiddleware;
        }

        public IActionResult Index()
        {
            hostMiddleware.EnableCookies(Response);
            hostMiddleware.LoadDependecies(ViewBag);
            return View();
        }
    }
}
