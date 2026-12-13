using System.ComponentModel.DataAnnotations;

namespace Ruvelu.API.Dtos.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 30 karakter arasında olmalıdır.")]
        [RegularExpression("^[a-zA-Z0-9._]+$", ErrorMessage = "Kullanıcı adı yalnızca İngilizce harf, rakam, nokta (.) ve alt çizgi (_) içerebilir.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifre 8 ile 64 karakter arasında olmalıdır.")]
        public string Password { get; set; } = string.Empty;
    }
}
