using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WebsiteBanHang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không quá 100 ký tự")]
        [DisplayName("Tên sản phẩm")]
        public required string Name { get; set; }

        [Range(0, 10000000, ErrorMessage = "Giá sản phẩm phải từ 0 đến 10.000.000")]
        [DisplayName("Giá bán")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả sản phẩm")]
        [DisplayName("Mô tả")]
        public required string Description { get; set; }

        [DisplayName("Danh mục")]
        public int CategoryId { get; set; }

        [DisplayName("Hình ảnh đại diện")]
        public string? ImageUrl { get; set; }

        [DisplayName("Danh sách hình ảnh")]
        public List<string>? ImageUrls { get; set; }
    }
}
