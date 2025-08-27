using System.Text;
using System.Globalization;

namespace Platform.Shared.Extensions;

public static class StringExtensions
{
    /// <summary>
    /// Truncate Long String
    /// </summary>
    /// <param name="str">String</param>
    /// <param name="maxLength">Max Length</param>
    /// <returns>String</returns>
    public static string TruncateLongString(this string str, int maxLength) =>
        str[0..Math.Min(str.Length, maxLength)];

    /// <summary>
    /// Get File Extension From Url
    /// </summary>
    /// <param name="url">Url</param>
    /// <returns>File Extension</returns>
    public static string GetFileExtensionFromUrl(this string url)
    {
        url = url.Split('?')[0];
        url = url.Split('/').Last();
        return url.Contains('.') ? url[url.LastIndexOf('.')..] : "";
    }

    /// <summary>
    /// Creates a URL And SEO friendly slug
    /// </summary>
    /// <param name="text">Text to slugify</param>
    /// <param name="maxLength">Max length of slug</param>
    /// <returns>URL and SEO friendly string</returns>
    public static string ToUrlFriendly(this string text, int maxLength = 0)
    {
        // Return empty value if text is null
        if (text == null) return "";

        var normalizedString = text
            // Make lowercase
            .ToLowerInvariant()
            // Normalize the text
            .Normalize(NormalizationForm.FormD);

        var stringBuilder = new StringBuilder();
        var stringLength = normalizedString.Length;
        var prevdash = false;
        var trueLength = 0;

        char c;

        for (int i = 0; i < stringLength; i++)
        {
            c = normalizedString[i];

            switch (CharUnicodeInfo.GetUnicodeCategory(c))
            {
                // Check if the character is a letter or a digit if the character is a
                // international character remap it to an ascii valid character
                case UnicodeCategory.LowercaseLetter:
                case UnicodeCategory.UppercaseLetter:
                case UnicodeCategory.DecimalDigitNumber:
                    if (c < 128)
                        stringBuilder.Append(c);
                    else
                        stringBuilder.Append(c.RemapInternationalCharToAscii());

                    prevdash = false;
                    trueLength = stringBuilder.Length;
                    break;

                // Check if the character is to be replaced by a hyphen but only if the last character wasn't
                case UnicodeCategory.SpaceSeparator:
                case UnicodeCategory.ConnectorPunctuation:
                case UnicodeCategory.DashPunctuation:
                case UnicodeCategory.OtherPunctuation:
                case UnicodeCategory.MathSymbol:
                    if (!prevdash)
                    {
                        stringBuilder.Append('-');
                        prevdash = true;
                        trueLength = stringBuilder.Length;
                    }
                    break;
            }

            // If we are at max length, stop parsing
            if (maxLength > 0 && trueLength >= maxLength)
                break;
        }

        // Trim excess hyphens
        var result = stringBuilder.ToString().Trim('-');

        // Remove any excess character to meet maxlength criteria
        return maxLength <= 0 || result.Length <= maxLength ? result : result.Substring(0, maxLength);
    }

    /// <summary>
    /// Remaps international characters to ascii compatible ones
    /// </summary>
    /// <param name="c">Character to remap</param>
    /// <returns>Remapped character</returns>
    public static string RemapInternationalCharToAscii(this char c)
    {
        string s = c.ToString().ToLowerInvariant();
        if ("àåáâäãåą".Contains(s))
        {
            return "a";
        }
        else if ("èéêëę".Contains(s))
        {
            return "e";
        }
        else if ("ìíîïı".Contains(s))
        {
            return "i";
        }
        else if ("òóôõöøőð".Contains(s))
        {
            return "o";
        }
        else if ("ùúûüŭů".Contains(s))
        {
            return "u";
        }
        else if ("çćčĉ".Contains(s))
        {
            return "c";
        }
        else if ("żźž".Contains(s))
        {
            return "z";
        }
        else if ("śşšŝ".Contains(s))
        {
            return "s";
        }
        else if ("ñń".Contains(s))
        {
            return "n";
        }
        else if ("ýÿ".Contains(s))
        {
            return "y";
        }
        else if ("ğĝ".Contains(s))
        {
            return "g";
        }
        else if (c == 'ř')
        {
            return "r";
        }
        else if (c == 'ł')
        {
            return "l";
        }
        else if (c == 'đ')
        {
            return "d";
        }
        else if (c == 'ß')
        {
            return "ss";
        }
        else if (c == 'þ')
        {
            return "th";
        }
        else if (c == 'ĥ')
        {
            return "h";
        }
        else if (c == 'ĵ')
        {
            return "j";
        }
        else
        {
            return "";
        }
    }

    /// <summary>
    /// Converts a greek string to a greeklish string
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static string ToGreeklish(this string source)
    {
        var result = new StringBuilder();
        foreach (var letter in source)
        {
            if (ConvertedGreekLetters.TryGetValue(letter, out string? value))
                result.Append(value);
            else result.Append(letter);
        }
        return result.ToString();
    }

    // A dictionary that maps each greek letter to a greeklish equivalent
    private static readonly Dictionary<char, string> ConvertedGreekLetters = new()
    {
        {'α', "a"}, {'β', "b"}, {'γ', "g"}, {'δ', "d"}, {'ε', "e"}, {'ζ', "z"}, {'η', "i"}, {'θ', "th"}, {'ι', "i"}, {'κ', "k"}, {'λ', "l"}, {'μ', "m"}, {'ν', "n"}, {'ξ', "ks"}, {'ο', "o"}, {'π', "p"}, {'ρ', "r"}, {'σ', "s"}, {'τ', "t"}, {'υ', "y"}, {'φ', "f"}, {'χ', "x"}, {'ψ', "ps"}, {'ω', "o"},
        {'ά', "a"}, {'έ', "e"}, {'ή', "i"}, {'ί', "i"}, {'ό', "o"}, {'ύ', "y"}, {'ώ', "o"}, {'ς', "s"},
        {'Α', "A"}, {'Β', "B"}, {'Γ', "G"}, {'Δ', "D"}, {'Ε', "E"}, {'Ζ', "Z"}, {'Η', "I"}, {'Θ', "Th"}, {'Ι', "I"}, {'Κ', "K"}, {'Λ', "L"}, {'Μ', "M"}, {'Ν', "N"}, {'Ξ', "Ks"}, {'Ο', "O"}, {'Π', "P"}, {'Ρ', "R"}, {'Σ', "S"}, {'Τ', "T"}, {'Υ', "Y"}, {'Φ', "F"}, {'Χ', "X"}, {'Ψ', "Ps"}, {'Ω', "O"},
        {'Ά', "A"}, {'Έ', "E"}, {'Ή', "I"}, {'Ί', "I"}, {'Ό', "O"}, {'Ύ', "Y"}, {'Ώ', "O"}
    };
}
