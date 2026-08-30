namespace IdentityMail.Web.DTOs.UserDtos
{
    // AdminUserListDto: Admin panelindeki kullanıcı listesi tablosunda
    // gösterilecek alanları taşıyan görüntüleme modeli (view model).
    public class AdminUserListDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsActive { get; set; }

        // Kullanıcının sahip olduğu roller (genelde "User" veya "User, Admin")
        public IList<string> Roles { get; set; } = new List<string>();
    }
}