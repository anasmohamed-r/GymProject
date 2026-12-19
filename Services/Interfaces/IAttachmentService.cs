namespace GymProject.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsunc(Stream fileStream , string folderName , string fileName , CancellationToken ct = default);

        bool Delete(string fileName, string folderName);

        (Stream stream , string contentType)? GetFile(string fileName, string folderName);
    } // Tuple => allows to return more than one data type
}
