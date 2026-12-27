using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Calcseum.App;

/// <summary>Lets the user choose a file. The tests replace it, because the selections of the system need a person.</summary>
public interface IFileChooser
{
    /// <summary>The local path of the file that the user chose to open, or null if they cancelled.</summary>
    Task<string?> ChooseFileToOpen(Window owner, string title);

    /// <summary>The local path of the place that the user chose for a file, or null if they cancelled.</summary>
    Task<string?> ChooseFileToSave(Window owner, string title);
}

/// <summary>The file selections of the system. A file without a local path counts as cancelled.</summary>
public sealed class StorageFileChooser : IFileChooser
{
    public async Task<string?> ChooseFileToOpen(Window owner, string title)
    {
        var files = await owner.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions { Title = title, AllowMultiple = false });
        var path = files.Count == 0 ? null : files[0].TryGetLocalPath();
        foreach (var file in files)
        {
            file.Dispose();
        }

        return path;
    }

    /// <summary>Suggests no file name: the app does not know what the file holds.</summary>
    public async Task<string?> ChooseFileToSave(Window owner, string title)
    {
        using var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = title });
        return file?.TryGetLocalPath();
    }
}
