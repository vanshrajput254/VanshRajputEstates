using System.Text.RegularExpressions;

namespace VanshRajputEstates.Application.Common;

public static class Slugify
{
    public static string ToSlug(string text)
    {
        var slug = text.ToLowerInvariant().Trim();
        slug = Regex.Replace(slug, @"[^a-z0-9]+", "-");
        slug = slug.Trim('-');
        return string.IsNullOrEmpty(slug) ? Guid.NewGuid().ToString("N")[..8] : slug;
    }

    /// <summary>Deterministic small integer derived from text, used to pick a
    /// consistent stock-photo variation for the same project on the frontend.</summary>
    public static int SeedFrom(string text)
    {
        var hash = 0;
        foreach (var c in text)
        {
            hash = (hash * 31 + c) % 9973;
        }
        return hash == 0 ? 1 : hash;
    }
}
