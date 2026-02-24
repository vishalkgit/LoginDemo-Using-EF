using LoginDemo_Using_EF.Models;
using LoginDemo_Using_EF.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginDemo_Using_EF.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILoginService ils;

        public LoginController(ILoginService ils)
        {
            this.ils = ils;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
             return View();
        }

        [HttpPost]
        public IActionResult Login(Login lg)
        {

            try
            {
                var res = ils.Login(lg);
                if(res)
                {
                    return RedirectToAction("Index", "Home");
                }
                return View();
            }
            catch(Exception ex)
            {
                return View();
            }

            
        }
    }
}
