using Microsoft.AspNetCore.Mvc;
using ArabaOtomasyonu.Models;

namespace ArabaOtomasyonu.Controllers
{
    public class AracController : Controller
    {
        // SAHTE VERİTABANI
        public static List<Arac> araclar = new List<Arac>()
        {
            new Arac
            {
                Id = 1,
                Marka = "BMW",
                Model = "M3",
                Fiyat = 5000,
                KiralandiMi = false,
                GunSayisi = 1
            },

            new Arac
            {
                Id = 2,
                Marka = "Mercedes",
                Model = "C200",
                Fiyat = 4000,
                KiralandiMi = false,
                GunSayisi = 1
            }
        };

        // LİSTE
        public IActionResult Index()
        {
            return View(araclar);
        }

        // KİRALA
        public IActionResult Kirala(int id)
        {
            var arac = araclar.FirstOrDefault(x => x.Id == id);

            if (arac != null)
            {
                arac.KiralandiMi = true;
            }

            return RedirectToAction("Index");
        }

        // İADE ET
        public IActionResult IadeEt(int id)
        {
            var arac = araclar.FirstOrDefault(x => x.Id == id);

            if (arac != null)
            {
                arac.KiralandiMi = false;
            }

            return RedirectToAction("Index");
        }

        // SİL
        public IActionResult Sil(int id)
        {
            var arac = araclar.FirstOrDefault(x => x.Id == id);

            if (arac != null)
            {
                araclar.Remove(arac);
            }

            return RedirectToAction("Index");
        }

        // KİRALANANLAR
        public IActionResult Kiralananlar()
        {
            var kiralananlar = araclar
                .Where(x => x.KiralandiMi == true)
                .ToList();

            return View(kiralananlar);
        }

        // EKLE SAYFASI
        public IActionResult Ekle()
        {
            return View();
        }

        // EKLE POST
        [HttpPost]
        public IActionResult Ekle(Arac arac)
        {
            arac.Id = araclar.Count + 1;

            araclar.Add(arac);

            return RedirectToAction("Index");
        }

        // DÜZENLE SAYFASI
        public IActionResult Duzenle(int id)
        {
            var arac = araclar.FirstOrDefault(x => x.Id == id);

            return View(arac);
        }

        // DÜZENLE POST
        [HttpPost]
        public IActionResult Duzenle(Arac guncelArac)
        {
            var arac = araclar.FirstOrDefault(x => x.Id == guncelArac.Id);

            if (arac != null)
            {
                arac.Marka = guncelArac.Marka;
                arac.Model = guncelArac.Model;
                arac.Fiyat = guncelArac.Fiyat;
                arac.GunSayisi = guncelArac.GunSayisi;
            }

            return RedirectToAction("Index");
        }
    }
}