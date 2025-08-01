using Microsoft.AspNetCore.Mvc;

namespace ASPCoreMiddleWare.Controllers
{
    public class UserController : Controller
    {
        public IActionResult About()
        {
            return View();
        }
    }
}
