using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;
using WebApplication1.Conf;
using WebApplication1.WebApplicationData.Data;
using WebApplicationData.Data;
using WebApplicationData.Interfaces;
using WebApplicationData.Repositories;
namespace WebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebRepository _repository;
        private readonly WebAppConfig _config;
        public HomeController(ILogger<HomeController> logger, IWebRepository repository, WebAppConfig config)
        {
            _logger = logger;
            _repository = repository;
            _config = config;
        }
        [AllowAnonymous]
        public async Task<IActionResult> IndexAsync()
        {
            var users = await _repository.ReadAll<WebApplicationUser>().ToListAsync();
            ViewData["ApplicationName"] = _config.ApplicationName;
            ViewData["AppUrl"] = _config.MySpecificSetting?.ApiUrl;
            return View();
        }
        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [Authorize(Policy = "ArchiveAccessPolicy")]
        public IActionResult Archive()
        {
            return View();
        }
        [Authorize(Policy = "PremiumAccess")]
        public IActionResult Premium()
        {
            return View();
        }
        [Authorize(Policy = "ForumAccess")]
        public IActionResult Forum()
        {
            return View();
        }
    }
}