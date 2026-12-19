using GymProject.Services.Interfaces;

namespace GymProject.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
       
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtension = [".png", ".jpg", ".png"];
        private readonly IWebHostEnvironment env;
        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }

       
        public async Task<string?> UploadAsunc(Stream fileStream, string folderName, string fileName, CancellationToken ct = default)
        {
            // 1) chech if the stream is null
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length < 0) return null;

            // 2) Check File Size
            //by default the length is in bytes soo u should change it to mb.
            if (fileStream.Length > MaxFileSize) return null;

            // 3) Check File extension [.jpg , .jpeg , .png]
            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) || !AllowedExtension.Contains(Extension)) return null;

            // 4) locate the folder
            var uploadFilePath = GetFolderPath(folderName);

            //Ask app to create folder automatic
            Directory.CreateDirectory(uploadFilePath);

            // 5) make file name UNIQUE => Guid.NewGuid()
            // this variable will store the photoName that will go to the DB.
            var storedFileName = $"{Guid.NewGuid()} {Extension}";

            // 6) Build Full Path
            var fileFullPath = Path.Combine(uploadFilePath, storedFileName);


            try
            {
                // 7) copy to file Stream
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

                await fileStream.CopyToAsync(fs);

                return storedFileName;
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
                    return null;
            }

           



        }

        private string GetFolderPath(string foldrName)
        {
            return Path.Combine(env.ContentRootPath, foldrName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName) , Path.GetFileName(fileName));

                if (!File.Exists(fullPath))
                {
                    return false;
                }

                File.Delete(fullPath);
                return false;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return (stream, contentType);
        }
    }
}
