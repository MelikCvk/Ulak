namespace IdentityMail.Web.DTOs.UserDtos
{
    // AssignRoleDto: Rol atama ekranında, hangi kullanıcıya hangi rollerin
    // atanmış/atanmamış olduğunu göstermek ve formdan gelen seçimi taşımak için kullanılır.
    public class AssignRoleDto
    {
        public string UserId { get; set; }
        public string Email { get; set; }

        // Sistemdeki TÜM roller ve bu kullanıcının o role sahip olup olmadığı bilgisi.
        public List<RoleCheckboxDto> Roles { get; set; } = new List<RoleCheckboxDto>();
    }

    // Her rol için checkbox durumunu tutan yardımcı sınıf.
    public class RoleCheckboxDto
    {
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}