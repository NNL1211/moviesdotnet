using System.ComponentModel.DataAnnotations;
using System.Linq;
using MSSV_NguyenNhatLinh.Data;

namespace MSSV_NguyenNhatLinh.Validation
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult(ErrorMessage ?? "Genre không tồn tại");
            }

            int genreID;
            if (!int.TryParse(value.ToString(), out genreID))
            {
                return new ValidationResult(ErrorMessage ?? "Genre không hợp lệ");
            }

            var _context = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext));
            if (_context.Genres.Any(x => x.ID == genreID))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(ErrorMessage ?? "Genre không tồn tại");
        }
    }
}
