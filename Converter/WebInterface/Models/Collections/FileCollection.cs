using System;
using System.Collections.ObjectModel;
using Common;

public enum FileCollectionErrors {
	AlreadyExists,
	NotExists
}

public class FileCollection
{
	public ObservableCollection<Common.FileInformation> files { get; private set; } = new();
	public Result<FileCollectionErrors> Add(FileInformation file) {
		bool is_exists = files.Any(f => f.FullName == file.FullName);
		if (is_exists) return Result<FileCollectionErrors>.Failure(FileCollectionErrors.AlreadyExists);
		else { files.Add(file); return Result<FileCollectionErrors>.Success(); }
	}
	public Result<FileCollectionErrors> Remove(FileInformation file) {
        bool is_exists = files.Any(f => f.FullName == file.FullName);
		if (!is_exists) return Result<FileCollectionErrors>.Failure(FileCollectionErrors.NotExists);
		else { 
			var file_object = files.First((file) => file.FullName == file.FullName);
			files.Remove(file_object);
			return Result<FileCollectionErrors>.Success();
		}
    }
	public LinkedList<FileInformation> GetFiles() {
		var linked_list = new LinkedList<FileInformation>(files);
		return linked_list;
	}

}
