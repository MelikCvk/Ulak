using IdentityMail.Web.Helpers;

using Xunit;

namespace IdentityMail.Tests.Helpers;

public class HtmlContentUtilsTests
{
    [Fact]
    public void SanitizeMessageBody_RemovesScriptElements()
    {
        var result = HtmlContentUtils.SanitizeMessageBody("<p>Safe text</p><script>alert('xss')</script>");

        Assert.Contains("Safe text", result);
        Assert.DoesNotContain("<script", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void SanitizeMessageBody_RemovesJavascriptLinks()
    {
        var result = HtmlContentUtils.SanitizeMessageBody("<a href=\"javascript:alert(1)\">Open</a>");

        Assert.DoesNotContain("javascript:", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void SanitizeMessageBody_PreservesAllowedFormatting()
    {
        var result = HtmlContentUtils.SanitizeMessageBody("<p><strong>Hello</strong></p>");

        Assert.Contains("<strong>", result);
        Assert.Contains("Hello", result);
    }

    [Fact]
    public void StripTags_RemovesMarkupButKeepsText()
    {
        var result = HtmlContentUtils.StripTags("<p>Hello <strong>Ulak</strong></p>");

        Assert.DoesNotContain("<p>", result, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<strong>", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Hello", result);
        Assert.Contains("Ulak", result);
    }
}
