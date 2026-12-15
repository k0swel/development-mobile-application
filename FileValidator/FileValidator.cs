using System;
using System.Collections.Generic;
using System.Text;

namespace FileValidator
{
    public enum EFileValidation {
        FILE_TYPE_IS_NOT_CORRECT,

    };
    public sealed class FileValidationResult {
        public bool Result { get; init; }
        public EFileValidation? Error { get; init; }
        private FileValidationResult() { }
        private FileValidationResult(bool result, EFileValidation? error) {
            this.Result = result;
            this.Error = error;
        }
        public static FileValidationResult Success() { return new(true, null); }
        public static FileValidationResult Failure(EFileValidation err) { return new(false, err); }
    };
}
