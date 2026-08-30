using System.Diagnostics;
using IdentityMail.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Web.Controllers
{
    // HomeController: Visual Studio'nun "ASP.NET Core MVC Web App" þablonu ile proje 
    // oluþturulduðunda otomatik olarak gelen varsayýlan (default) controller'dýr.
    // Genelde ana sayfa (Index), gizlilik sayfasý (Privacy) ve hata sayfasý (Error) için kullanýlýr.
    // Bu proje "Auth" ve "Message" controller'larýna odaklandýðý için, bu controller þu an 
    // pek aktif kullanýlmýyor gibi duruyor ama þablonun standart parçasý olduðu için burada kalmýþ.
    public class HomeController : Controller
    {
        // ILogger<HomeController>: Loglama (kayýt tutma) servisi. 
        // Uygulama çalýþýrken oluþan bilgi, uyarý veya hata mesajlarýný konsola, dosyaya 
        // veya baþka bir loglama sistemine yazmak için kullanýlýr.
        // Bu servis, Program.cs içinde ASP.NET Core tarafýndan otomatik olarak DI (Dependency Injection) 
        // konteynerine eklenir, biz sadece constructor'da isteyip kullanýrýz.
        private readonly ILogger<HomeController> _logger;

        // Constructor Injection: ASP.NET Core, bu controller'ý her oluþturduðunda 
        // ILogger servisini otomatik olarak buraya enjekte eder (DI - Dependency Injection).
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET: /Home/Index (veya sadece "/")
        // Uygulamanýn ana sayfasýný (Views/Home/Index.cshtml) gösterir.
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Privacy
        // Gizlilik politikasý sayfasýný (Views/Home/Privacy.cshtml) gösterir.
        // Þablonla birlikte otomatik gelen standart bir sayfadýr.
        public IActionResult Privacy()
        {
            return View();
        }

        // [ResponseCache(...)]: Bu action'ýn sonucunun tarayýcý veya proxy tarafýndan 
        // ÖNBELLEÐE ALINMAMASINI (cache'lenmemesini) saðlayan bir attribute.
        // Duration = 0, NoStore = true, Location = None ? "bu sayfayý asla önbelleðe alma" demektir.
        // Neden önemli? Çünkü hata sayfasý her seferinde GÜNCEL hata bilgisini göstermeli, 
        // eski (cache'lenmiþ) bir hata sayfasý gösterilmemeli.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Hata oluþtuðunda kullanýcýya gösterilecek View'e bir ErrorViewModel gönderilir.
            // RequestId: Hatanýn hangi isteðe (request) ait olduðunu benzersiz þekilde tanýmlayan bir kod.
            // Activity.Current?.Id: .NET'in daðýtýk izleme (distributed tracing) sistemi varsa oradan alýnan Id.
            // ?? HttpContext.TraceIdentifier: Activity.Current null ise (yani izleme sistemi aktif deðilse), 
            // bunun yerine ASP.NET Core'un kendi oluþturduðu istek kimliði kullanýlýr.
            // Bu RequestId, kullanýcý "hata oluþtu, destek ekibine bu kodu iletin" dediðinde iþe yarar, 
            // loglarla eþleþtirip hatayý bulmayý kolaylaþtýrýr.
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}