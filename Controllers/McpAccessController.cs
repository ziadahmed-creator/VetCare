using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Üye")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class McpAccessController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Token()
        {
            return SignIn(User, "VetCareMcp");
        }
    }
}
