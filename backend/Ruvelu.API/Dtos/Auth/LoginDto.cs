using System.ComponentModel.DataAnnotations;

namespace Ruvelu.API.Dtos.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
        [StringLength(254, ErrorMessage = "Kullanıcı adı veya e-posta en fazla 254 karakter olabilir.")]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(64, ErrorMessage = "Şifre en fazla 64 karakter olabilir.")]
        public string Password { get; set; } = string.Empty;
    }
}
