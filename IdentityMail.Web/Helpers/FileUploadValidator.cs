namespace IdentityMail.Web.Helpers;

public static class FileUploadValidator
{
    public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public static readonly string[] AllowedImageContentTypes = { "image/jpeg", "image/png", "image/gif", "image/webp" };
    public const long MaxImageSizeBytes = 5 * 1024 * 1024;

    public static readonly string[] AllowedAttachmentExtensions =
        { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".zip" };
    public const long MaxAttachmentSizeBytes = 10 * 1024 * 1024;
    public const int MaxAttachmentsPerMessage = 5;

    public static bool IsAllowedImage(IFormFile file)
    {
        if (file.Length <= 0 || file.Length > MaxImageSizeBytes) return false;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return AllowedImageExtensions.Contains(ext) && AllowedImageContentTypes.Contains(file.ContentType.ToLowerInvariant());
    }

    public static bool IsAllowedAttachment(IFormFile file)
    {
        if (file.Length <= 0 || file.Length > MaxAttachmentSizeBytes) return false;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return AllowedAttachmentExtensions.Contains(ext);
    }
}
