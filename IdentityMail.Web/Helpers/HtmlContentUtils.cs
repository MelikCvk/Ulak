using Ganss.Xss;

namespace IdentityMail.Web.Helpers;

public static class HtmlContentUtils
{
    private static readonly string[] AllowedTags =
        { "p", "br", "b", "i", "u", "strong", "em", "ul", "ol", "li", "a", "span", "h1", "h2", "h3", "blockquote" };
    private static readonly string[] AllowedAttributes = { "href", "style" };
    private static readonly string[] AllowedCssProperties = { "color", "background-color", "font-weight", "text-decoration" };

    public static string SanitizeMessageBody(string? html)
    {
        if (string.IsNullOrEmpty(html)) return string.Empty;

        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedTags.Clear();
        foreach (var tag in AllowedTags) sanitizer.AllowedTags.Add(tag);

        sanitizer.AllowedAttributes.Clear();
        foreach (var attr in AllowedAttributes) sanitizer.AllowedAttributes.Add(attr);

        sanitizer.AllowedCssProperties.Clear();
        foreach (var prop in AllowedCssProperties) sanitizer.AllowedCssProperties.Add(prop);

        return sanitizer.Sanitize(html);
    }

    public static string StripTags(string? html)
    {
        if (string.IsNullOrEmpty(html)) return string.Empty;

        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedTags.Clear();
        sanitizer.AllowedAttributes.Clear();
        return sanitizer.Sanitize(html);
    }
}
