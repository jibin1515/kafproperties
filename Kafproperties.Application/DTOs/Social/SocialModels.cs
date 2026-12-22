using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs.Social
{
    public sealed class SocialPageVm
    {
        public string Section { get; init; } = string.Empty;
        public string Path { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public SeoSocial? Saved { get; init; }

        public string DefaultTitle { get; init; } = string.Empty;
        public string DefaultDescription { get; init; } = string.Empty;

        public bool HasCustom => Saved != null && (
            !string.IsNullOrWhiteSpace(Saved.Title) ||
            !string.IsNullOrWhiteSpace(Saved.Description) ||
            !string.IsNullOrWhiteSpace(Saved.Image) ||
            !string.IsNullOrWhiteSpace(Saved.Url));

        public string RowId => "row-" + (Path.Length == 0 || Path == "/" ? "home" : Path.Trim('/').Replace('/', '-'));
    }

    public sealed class SocialSaveRequest
    {
        public string? Path { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }
    }

    public sealed class SocialPathRequest
    {
        public string? Path { get; set; }
    }

    public sealed record SocialUploadVm(string Path, string Label, string? ImagePath, int Width, int Height);

    public sealed record SocialImageResult(string Url, int Width, int Height, List<string> Warnings);

    public sealed record SocialImageCheck(int Width, int Height, long Bytes, List<string> Errors, List<string> Warnings, string Extension = "")
    {
        public bool Ok => Errors.Count == 0;
    }
}
