using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Authorize(Policy = "ArchivePolicy")]
    public class ArchiveController : Controller
    {
        public IActionResult Index()
        {
            return Content("welcome to archive");
        }
    }
}