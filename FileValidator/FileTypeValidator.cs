using System.Security.Cryptography.X509Certificates;
using FileTypeChecker;
using FileTypeChecker.Extensions;
namespace FileValidator
{
    public class FileImageValidator: IFileValidator
    {
        public FileValidationResult IsCorrect(FileInfo file) {
            using (var fileStream = File.OpenRead(file.FullName)) {
                bool is_image = fileStream.IsImage();
                if (is_image)
                {
                    return FileValidationResult.Success();
                }
                else {
                    return FileValidationResult.Failure(EFileValidation.FILE_TYPE_IS_NOT_CORRECT);
                }
            }
        }
    }
}
