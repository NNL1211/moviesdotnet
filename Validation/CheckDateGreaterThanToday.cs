using System;
using System.ComponentModel.DataAnnotations;

namespace MSSV_NguyenNhatLinh.Validation
{
    public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return new ValidationResult(ErrorMessage ?? "Ngày không hợp lệ");
            DateTime dt = (DateTime)value;
            if (dt >= DateTime.UtcNow.Date)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(ErrorMessage ?? "Dữ liệu ngày phải lớn hơn hoặc bằng ngày hôm nay");
        }
    }
}
