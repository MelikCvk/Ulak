namespace IdentityMail.Web.DTOs.AdminDtos
{
    // DashboardDto: Admin paneli istatistik ekranında gösterilecek tüm sayıları
    // ve listeleri tek bir View Model altında toplar.
    public class DashboardDto
    {
        public int TotalUserCount { get; set; }
        public int ActiveUserCount { get; set; }

        public int TotalMessageCount { get; set; }
        public int TodayMessageCount { get; set; }

        public int UnreadMessageCount { get; set; }
        public int TrashMessageCount { get; set; }

        // En fazla mesaj gönderen kullanıcılar (ad soyad + gönderdiği mesaj sayısı)
        public List<TopSenderDto> TopSenders { get; set; } = new List<TopSenderDto>();

        // En çok kullanılan kategoriler (kategori adı + kaç mesajda kullanıldığı)
        public List<TopCategoryDto> TopCategories { get; set; } = new List<TopCategoryDto>();
    }

    public class TopSenderDto
    {
        public string FullName { get; set; }
        public int MessageCount { get; set; }
    }

    public class TopCategoryDto
    {
        public string CategoryName { get; set; }
        public int MessageCount { get; set; }
    }
}