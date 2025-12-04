using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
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
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(ILogger<HomeController> logger, IWebRepository repository, WebAppConfig config, IStringLocalizer<HomeController> localizer)
        {
            _logger = logger;
            _repository = repository;
            _config = config;
            _localizer = localizer; 
        }
        [AllowAnonymous]
        public async Task<IActionResult> IndexAsync()
        {
            ViewData["MessageFromController"] = _localizer["WelcomeMessage"].Value;
            var users = await _repository.ReadAll<WebApplicationUser>().ToListAsync();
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