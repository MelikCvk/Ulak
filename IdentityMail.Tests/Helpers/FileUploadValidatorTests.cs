using IdentityMail.Web.Helpers;
using Microsoft.AspNetCore.Http;

using Xunit;

namespace IdentityMail.Tests.Helpers;

public class FileUploadValidatorTests
{
    [Theory]
    [InlineData("photo.jpg", "image/jpeg", true)]
    [InlineData("photo.png", "image/png", true)]
    [InlineData("photo.jpg", "image/png", false)]
    [InlineData("photo.exe", "image/jpeg", false)]
    public void IsAllowedImage_ValidatesExtensionAndContentType(
        string fileName,
        string contentType,
        bool expected)
    {
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });
        var file = new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            ContentType = contentType
        };

        Assert.Equal(expected, FileUploadValidator.IsAllowedImage(file));
    }

    [Fact]
    public void IsAllowedImage_RejectsEmptyFiles()
    {
        using var stream = new MemoryStream();
        var file = new FormFile(stream, 0, 0, "file", "empty.png")
        {
            ContentType = "image/png"
        };

        Assert.False(FileUploadValidator.IsAllowedImage(file));
    }

    [Fact]
    public void IsAllowedAttachment_RejectsUnsupportedExtensions()
    {
        using var stream = new MemoryStream(new byte[] { 1 });
        var file = new FormFile(stream, 0, stream.Length, "file", "payload.exe");

        Assert.False(FileUploadValidator.IsAllowedAttachment(file));
    }
}
