using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace portfolio.Validation;

public static class ImageUrlParser
{
    public const int MaxImages = 12;

    /// <summary>
    /// Splits the textarea into lines and checks EACH line with Regex.IsMatch.
    /// Duplicates are deliberately NOT removed here: the database (UNIQUE) refuses them and the transaction rolls back.
    /// </summary>
    public static List<string> Parse(string? raw, ModelStateDictionary modelState, string key)
    {
        var urls = new List<string>();
        if (string.IsNullOrWhiteSpace(raw)) return urls;

        var lines = raw.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0) continue;

            if (!Regex.IsMatch(line, Patterns.ImageUrl))
                modelState.AddModelError(key,
                    $"Line {i + 1} is not a valid image URL. Use https://… ending in .png, .jpg, .gif, .webp or .svg.");
            else if (line.Length > 500)
                modelState.AddModelError(key, $"Line {i + 1} is longer than 500 characters.");
            else
                urls.Add(line);
        }

        if (urls.Count > MaxImages)
            modelState.AddModelError(key, $"A project can have at most {MaxImages} images.");

        return urls;
    }
}
