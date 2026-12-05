using System.ComponentModel.DataAnnotations;
using static CinemaApp.GCommon.InputValidationConstants.UserRole;

namespace CinemaApp.Web.Areas.Admin.ViewModels
{
    public class UserRoleInputModel
    {
        [Required]
        [MaxLength(IdentityUserIdMaxLength)]
        public string UserId { get; set; } = null!;

        [Required]
        [MaxLength(IdentityRoleNameMaxLength)]
        public string RoleName { get; set; } = null!;
    }
}
