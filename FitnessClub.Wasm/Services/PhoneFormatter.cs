namespace FitnessClub.Wasm.Services;

/// <summary>
/// Приведение телефонных номеров к единому формату: +7 (999) 123-45-67
/// </summary>
public static class PhoneFormatter
{
    /// <summary>
    /// Извлекает из строки только цифры и форматирует их как +7 (999) 123-45-67.
    /// Если номер не распознан возвращает исходную строку.
    /// </summary>
    public static string Format(string? phone)
    {
        var digits = new string((phone ?? "").Where(char.IsDigit).ToArray());

        if (digits.Length == 11 && (digits[0] is '7'))
        {
            digits = digits[1..];
        }

        if (digits.Length != 10)
        {
            return phone ?? string.Empty;
        }

        return $"+7 ({digits[..3]}) {digits[3..6]}-{digits[6..8]}-{digits[8..]}";
    }
}