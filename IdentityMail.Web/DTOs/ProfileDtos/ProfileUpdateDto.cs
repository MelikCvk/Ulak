using Microsoft.AspNetCore.Http;

namespace IdentityMail.Web.DTOs.ProfileDtos
{
    // DTO (Data Transfer Object): Veritabanı (Entity) ile View (Kullanıcı Arayüzü) arasında 
    // sadece istenilen verileri taşımak için kullanılan basit sınıflardır.
    // Bu DTO, kullanıcının sadece "Ad, Soyad ve Profil Fotoğrafı" verilerini taşıyacak.
    public class ProfileUpdateDto
    {
        // Kullanıcının güncelleyebileceği Ad bilgisi.
        // View tarafında <input asp-for="FirstName" /> ile eşleşecek.
        public string FirstName { get; set; }

        // Kullanıcının güncelleyebileceği Soyad bilgisi.
        // View tarafında <input asp-for="LastName" /> ile eşleşecek.
        public string LastName { get; set; }

        // ExistingImageUrl (Mevcut Resim Yolu): Kullanıcının halihazırda var olan 
        // profil fotoğrafının yolunu arayüzde (View) gösterebilmek için bu alanı kullanıyoruz. 
        // Kullanıcı "Güncelle" butonuna bastığında bu alana formdan yeni bir veri GELMEZ.
        // Sadece sayfayı ilk açarken (GET metodunda) mevcut resmi ekrana basmak içindir.
        // "?" işareti, kullanıcının daha önce hiç fotoğraf yüklememiş olabileceğini (null olabileceğini) belirtir.
        public string? ExistingImageUrl { get; set; }

        // IFormFile: ASP.NET Core'da HTTP isteği üzerinden gelen DOSYALARI (resim, pdf, belge vb.) 
        // sunucu tarafında yakalamak ve işlemek için kullanılan standart arayüzdür. 
        // Kullanıcı <input type="file" /> üzerinden yeni bir profil fotoğrafı seçtiğinde, 
        // bu dosyanın tüm fiziksel içeriği (boyutu, uzantısı, stream verisi) bu property içine dolar.
        // "?" işareti nullable olduğunu gösterir; çünkü kullanıcı sadece adını/soyadını 
        // değiştirmek isteyip, yeni bir fotoğraf yüklemeden (boş) formu gönderebilir.
        public IFormFile? ProfileImage { get; set; }
    }
}