using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Utils.Attributes;

public static class FileExtensions
{
    public const string Images = ".jpg, .jpeg, .png, .webp";
    public const string Documents = ".pdf, .doc, .docx, .txt";
    public const string Videos = ".mp4, .mkv, .avi";
    public const string Audio = ".mp3, .wav, .aac";
    public const string Archives = ".zip, .rar, .7z";
    public const string Excel = ".xls, .xlsx, .csv";
    public const string Pdf = ".pdf";
    public const string AllStandard = $"{Images}, {Documents}, {Videos}, {Audio}, {Archives}, {Excel}";
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _extensions;

    // ۱. سازنده پیش‌فرض (بدون ورودی): هر فایلی مجاز است (فقط خالی نبودن چک می‌شود)
    public AllowedExtensionsAttribute()
    {
        _extensions = null;
    }

    // ۲. سازنده پارامتری: دریافت رشته‌های شامل پسوندها (با قابلیت Split خودکار)
    public AllowedExtensionsAttribute(params string[] extensionStrings)
    {
        _extensions = [.. extensionStrings
            // همه رشته‌ها را با کاما جدا می‌کنیم و در یک لیست تخت قرار می‌دهیم
            .SelectMany(s => s.Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(Normalize)
            .Distinct()];
    }
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is IFormFile file)
        {
            return ValidateFile(file);
        }
        else if (value is IEnumerable<IFormFile> files)
        {
            foreach (var f in files)
            {
                var result = ValidateFile(f);
                if (result != ValidationResult.Success)
                    return result;
            }
        }

        return ValidationResult.Success;
    }

    private ValidationResult ValidateFile(IFormFile file)
    {
        if (file == null) return ValidationResult.Success;

        // بررسی فایل خالی (صفر بایتی)
        if (file.Length == 0)
        {
            return new ValidationResult(ErrorMessage ?? "فایل ارسال شده خالی است.");
        }

        // بررسی پسوند
        if (_extensions != null && _extensions.Length > 0)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_extensions.Contains(extension))
            {
                return new ValidationResult(ErrorMessage ?? $"فرمت فایل مجاز نیست. پسوندهای مجاز: {string.Join(", ", _extensions)}");
            }
        }

        return ValidationResult.Success;
    }

    
    private static string Normalize(string s)
    {
        s = s.Trim().ToLowerInvariant();
        return s.StartsWith('.') ? s : $".{s}";
    }
}