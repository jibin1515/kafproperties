namespace Kafproperties.Application.Interfaces
{
    public interface IFileStorageService
    {
        bool IsAllowedImage(string fileName);
        bool IsAllowedVideo(string fileName);
        Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string subFolder, CancellationToken cancellationToken = default);
        void DeleteFile(string? relativeWebPath);
    }
}
