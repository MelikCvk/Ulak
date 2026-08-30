using System.Diagnostics;
using IdentityMail.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Web.Controllers
{
    // HomeController: Visual Studio'nun "ASP.NET Core MVC Web App" �ablonu ile proje 
    // olu�turuldu�unda otomatik olarak gelen varsay�lan (default) controller'd�r.
    // Genelde ana sayfa (Index), gizlilik sayfas� (Privacy) ve hata sayfas� (Error) i�in kullan�l�r.
    // Bu proje "Auth" ve "Message" controller'lar�na odakland��� i�in, bu controller �u an 
    // pek aktif kullan�lm�yor gibi duruyor ama �ablonun standart par�as� oldu�u i�in burada kalm��.
    public class HomeController : Controller
    {
        // ILogger<HomeController>: Loglama (kay�t tutma) servisi. 
        // Uygulama �al���rken olu�an bilgi, uyar� veya hata mesajlar�n� konsola, dosyaya 
        // veya ba�ka bir loglama sistemine yazmak i�in kullan�l�r.
        // Bu servis, Program.cs i�inde ASP.NET Core taraf�ndan otomatik olarak DI (Dependency Injection) 
        // konteynerine eklenir, biz sadece constructor'da isteyip kullan�r�z.
        private readonly ILogger<HomeController> _logger;

        // Constructor Injection: ASP.NET Core, bu controller'� her olu�turdu�unda 
        // ILogger servisini otomatik olarak buraya enjekte eder (DI - Dependency Injection).
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET: /Home/Index (veya sadece "/")
        // Uygulamanın gerçek ana sayfası gelen kutusu olduğu için buraya yönlendirir.
        public IActionResult Index()
        {
            return RedirectToAction("Inbox", "Message");
        }

        // GET: /Home/Privacy
        // Gizlilik politikas� sayfas�n� (Views/Home/Privacy.cshtml) g�sterir.
        // �ablonla birlikte otomatik gelen standart bir sayfad�r.
        public IActionResult Privacy()
        {
            return View();
        }

        // [ResponseCache(...)]: Bu action'�n sonucunun taray�c� veya proxy taraf�ndan 
        // �NBELLE�E ALINMAMASINI (cache'lenmemesini) sa�layan bir attribute.
        // Duration = 0, NoStore = true, Location = None ? "bu sayfay� asla �nbelle�e alma" demektir.
        // Neden �nemli? ��nk� hata sayfas� her seferinde G�NCEL hata bilgisini g�stermeli, 
        // eski (cache'lenmi�) bir hata sayfas� g�sterilmemeli.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Hata olu�tu�unda kullan�c�ya g�sterilecek View'e bir ErrorViewModel g�nderilir.
            // RequestId: Hatan�n hangi iste�e (request) ait oldu�unu benzersiz �ekilde tan�mlayan bir kod.
            // Activity.Current?.Id: .NET'in da��t�k izleme (distributed tracing) sistemi varsa oradan al�nan Id.
            // ?? HttpContext.TraceIdentifier: Activity.Current null ise (yani izleme sistemi aktif de�ilse), 
            // bunun yerine ASP.NET Core'un kendi olu�turdu�u istek kimli�i kullan�l�r.
            // Bu RequestId, kullan�c� "hata olu�tu, destek ekibine bu kodu iletin" dedi�inde i�e yarar, 
            // loglarla e�le�tirip hatay� bulmay� kolayla�t�r�r.
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}