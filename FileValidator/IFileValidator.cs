using System;
using System.Collections.Generic;
using System.Text;

namespace FileValidator
{
    public interface IFileValidator {
        public FileValidationResult IsCorrect(FileInfo file);
    }
}
