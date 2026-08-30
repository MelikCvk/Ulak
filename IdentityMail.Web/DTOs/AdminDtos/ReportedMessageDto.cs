namespace IdentityMail.Web.DTOs.AdminDtos
{
    // ReportedMessageDto: Admin panelindeki "Şikayet Edilen Mesajlar" tablosunda
    // gösterilecek bilgileri taşır.
    public class ReportedMessageDto
    {
        public int ReportId { get; set; }

        public int MessageId { get; set; }
        public string Subject { get; set; }
        public string SenderFullName { get; set; }
        public string ReceiverFullName { get; set; }

        public string ReportedByFullName { get; set; }
        public DateTime ReportDate { get; set; }
    }
}