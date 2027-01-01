using System.Security.Cryptography;

namespace Utils.Helpers;

public static class StringHelper
{
    // حذف کاراکترهای گیج‌کننده: 0, O, 1, I, L
    private const string ReferralChars = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

    public static bool Eq(this string param1, string param2)
        => param1.Trim().Equals(param2.Trim(), StringComparison.CurrentCultureIgnoreCase);
    
    /// <summary>
    /// تولید کد معرف یکتا، کوتاه و خوانا (مثلاً: 7K9X2MN4)
    /// </summary>
    /// <param name="length">طول کد - پیش‌فرض ۸ کاراکتر (بیش از ۱ تریلیون ترکیب)</param>
    public static string GenerateReferralCode(int length = 8)
    {
        return RandomNumberGenerator.GetString(ReferralChars, length);
    }
}