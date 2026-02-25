using LoginDemo_Using_EF.Models;
using LoginDemo_Using_EF.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginDemo_Using_EF.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IRegisterService _registerService;


        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegisterUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterUser(Register reg)
        {
            if (ModelState.IsValid)
            {
                var res = _registerService.Register(reg);
                if (res)
                {
                    return RedirectToAction("Login", "Login");
                }
                else
                {
                    return View(res);
                }

            }
            else
            {
                ModelState.AddModelError("", "Registration failed. Please try again.");
                return View("Index");
            }

        }
    }
}