namespace IdentityMail.Web.DTOs.UserMessageDtos
{
    public class SentMessageListDto
    {
        public int Id { get; set; }
        public string ReceiverFullName { get; set; }
        public string ReceiverEmail { get; set; }
        public string Subject { get; set; }
        public DateTime SendDate { get; set; }
        public bool IsRead { get; set; }
    }
}