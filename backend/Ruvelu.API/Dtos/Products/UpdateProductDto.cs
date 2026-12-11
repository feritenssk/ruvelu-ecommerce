using System.ComponentModel.DataAnnotations;

namespace Ruvelu.API.Dtos.Products
{
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "Ürün adı 10 ile 100 karakter arasında olmalıdır.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ürün açıklaması zorunludur.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Ürün açıklaması 10 ile 2000 karakter arasında olmalıdır.")]
        public string Description { get; set; } = string.Empty;

        [Range(50, 1_000_000, ErrorMessage = "Fiyat 50 ile 1.000.000 TL arasında olmalıdır.")]
        public decimal Price { get; set; }

        [Range(0, 10_000, ErrorMessage = "Stok 0 ile 10.000 arasında olmalıdır.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Ürün görseli zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir görsel adresi giriniz.")]
        [StringLength(500, ErrorMessage = "Görsel adresi en fazla 500 karakter olabilir.")]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
