using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    [Authorize(Policy = "PremiumContent")]
    public class PremiumController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome, you premium");
        }
    }
}