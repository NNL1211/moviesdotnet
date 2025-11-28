#nullable enable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using MSSV_NguyenNhatLinh.Validation;

namespace MSSV_NguyenNhatLinh.Models
{
    public class Movie
    {
        public int ID { get; set; }

        [Display(Name = "Tiêu Đề")]
        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string? Title { get; set; }

        [Display(Name = "Tóm tắc")]
        [StringLength(200, ErrorMessage = "Tóm tắt không được vượt quá 200 ký tự")]
        [Column(TypeName = "nvarchar(200)")]
        public string? Summary { get; set; }

        [Display(Name = "Ngày phát hành")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [CheckDateGreaterThanToday]
        public DateTime ReleaseDate { get; set; }

        [StringLength(10)]
        [Display(Name = "Thể loại")]
        public string? Genre { get; set; }

        [ForeignKey("GenreObj")]
        [Display(Name = "Thể loại")]
        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        public int? GenreID { get; set; }

        public virtual Genre? GenreObj { get; set; }

        [Display(Name = "Giá")]
        [Range(5000, double.MaxValue)]
        [DisplayFormat(DataFormatString = "{0:0,000}")]
        public decimal Price { get; set; }

        [Column("Rated", TypeName = "nvarchar(50)")]
        public string? RatedDb { get; set; }
        
        [NotMapped]
        [Display(Name = "Xếp hạng")]
        [Range(1, 5)]
        public double Rated
        {
            get
            {
                if (string.IsNullOrEmpty(RatedDb))
                    return 0;
                if (double.TryParse(RatedDb, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
                    return result;
                return 0;
            }
            set
            {
                RatedDb = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        public string? PicturePath { get; set; }

        [NotMapped]
        [Display(Name = "Hình ảnh")]
        public IFormFile? PictureUpload { get; set; }
    }
}
