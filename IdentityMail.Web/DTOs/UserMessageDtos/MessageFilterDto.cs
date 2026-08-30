namespace IdentityMail.Web.DTOs.UserMessageDtos
{
    // MessageFilterDto: Gelen Kutusu ekranındaki arama/filtreleme/sıralama/sayfalama
    // parametrelerini tek bir yerde toplayan DTO. View'daki form bu alanlara bind olacak.
    public class MessageFilterDto
    {
        // Gönderen adına göre arama (FirstName + LastName içinde geçen kelime)
        public string? SenderName { get; set; }

        // Konuya göre arama (Subject içinde geçen kelime)
        public string? Subject { get; set; }

        // Tarih aralığı filtresi
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // Kategoriye göre filtre
        public int? CategoryId { get; set; }

        // Okunma durumu: null = hepsi, true = sadece okunanlar, false = sadece okunmayanlar
        public bool? IsRead { get; set; }

        // Önemli mesaj filtresi: null = hepsi, true = sadece önemliler
        public bool? IsImportant { get; set; }

        // Sıralama: "desc" (yeni -> eski, varsayılan) veya "asc" (eski -> yeni)
        public string SortOrder { get; set; } = "desc";

        // Sayfalama
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}