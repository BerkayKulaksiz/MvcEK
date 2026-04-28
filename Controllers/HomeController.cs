using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FormKayit.Models;

namespace FormKayit.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    [HttpPost]
    public IActionResult VeriAlGet(string okulno,string ad,string soyad, string bolum, string ders, string not)
    {
        return Content("Okul no = " +okulno +"\n"+ "İsim = "+ ad +"\n"+ "Soyisim = "+ soyad +"\n"+ "Bölüm = "+ bolum +"\n"+ "Ders = "+ ders +"\n"+ "Not = "+ not);
    }
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
