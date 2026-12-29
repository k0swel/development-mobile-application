using System;
using System.Collections.ObjectModel;
using Common;
using FileValidator;
using Microsoft.Maui.Controls;
namespace WebInterface.ViewModel;
public class ViewModelMainPage
{
	public FileCollection files { get; set; } = new();

	public async Task AddFile(FileInformation File) {

        FileValidator.FileImageValidator validator = new();
		FileValidationResult validator_result = validator.IsCorrect(new FileInfo(File.FullName));
		if (validator_result.Error == EFileValidation.FILE_TYPE_IS_NOT_CORRECT) {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Файл {File.FullName} не является изображением.", "Ок");
			return;
        }
		var result = files.Add(File);
		if (result.Error == FileCollectionErrors.AlreadyExists) {
			await Shell.Current.DisplayAlertAsync("Ошибка", $"Файл {File.FullName} уже добавлен в коллекцию.", "Ок");
		}
	}
	public async Task RemoveFile(FileInformation File) {
		var result = files.Remove(File);
		if (result.Error == FileCollectionErrors.NotExists) {
			await Shell.Current.DisplayAlertAsync("Ошибка", $"Удаление файла {File.FullName} невозможно, ибо он не существует в хранилище", "Ок");
		}
	}
	public LinkedList<FileInformation> GetFiles() {
		return files.GetFiles();
	}


}
