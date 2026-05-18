using Microsoft.AspNetCore.Mvc;

namespace ArabaOtomasyonu.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre)
        {
            if (kullaniciAdi == "admin" && sifre == "1234")
            {
                return RedirectToAction("Panel");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        public IActionResult Panel()
        {
            return View();
        }
    }
}