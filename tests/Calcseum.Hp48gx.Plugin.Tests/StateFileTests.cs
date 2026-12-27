namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The file with the memory, without a calculator. The requirements are those of the story "Users find their programs
/// again in the HP 48GX"; the names of the files and the rules for them are own choices in hp48gx-hardware.md, 12.5.
/// </summary>
public sealed class StateFileTests : IDisposable
{
    private static readonly byte[] Earlier = [1, 2, 3];
    private static readonly byte[] Later = [4, 5, 6, 7];

    private readonly DirectoryInfo _temporary = Directory.CreateTempSubdirectory("Calcseum-");

    /// <summary>A folder that does not exist yet, as at the first start of the app.</summary>
    private string Folder => Path.Combine(_temporary.FullName, "Calcseum");

    private string StatePath => Path.Combine(Folder, "hp-48gx-state.bin");

    private string NewPath => Path.Combine(Folder, "hp-48gx-state.tmp");

    public void Dispose() => _temporary.Delete(recursive: true);

    /// <summary>INV-6: beside the other files of the app. This only compares the path.</summary>
    [Fact]
    public void DefaultFolderIsThatOfTheApp() => Assert.Equal(App.LastModelFile.DefaultFolder, StateFile.DefaultFolder);

    /// <summary>REQ-13.</summary>
    [Fact]
    public void LastStateIsKept()
    {
        var file = new StateFile(Folder);
        Assert.Null(file.Read());

        file.Write(Earlier);
        Assert.Equal(Earlier, new StateFile(Folder).Read());
        file.Write(Later);

        Assert.Equal(Later, new StateFile(Folder).Read());
        Assert.Equal([StatePath], Directory.GetFiles(Folder));
    }

    /// <summary>REQ-13: the app ended in the middle of writing.</summary>
    [Fact]
    public void HalfWrittenFileDoesNotCount()
    {
        new StateFile(Folder).Write(Earlier);
        File.WriteAllBytes(NewPath, Later[..2]);

        var file = new StateFile(Folder);
        Assert.Equal(Earlier, file.Read());
        file.Write(Later);

        Assert.Equal(Later, file.Read());
        Assert.Equal([StatePath], Directory.GetFiles(Folder));
    }

    /// <summary>REQ-13: an error while the new file is written leaves the earlier one, and the next try can succeed.</summary>
    [Fact]
    public void EarlierStateStaysIfTheNewOneCannotBeWritten()
    {
        var file = new StateFile(Folder);
        file.Write(Earlier);
        Directory.CreateDirectory(NewPath);

        file.Write(Later);
        Assert.Equal(Earlier, file.Read());

        Directory.Delete(NewPath);
        file.Write(Later);
        Assert.Equal(Later, file.Read());
    }

    /// <summary>REQ-13: a file stands where the folder should be.</summary>
    [Fact]
    public void FolderThatCannotBeCreatedIsNoError()
    {
        File.WriteAllBytes(Folder, Earlier);
        var file = new StateFile(Folder);

        Assert.Null(file.Read());
        file.Write(Later);

        Assert.Equal(Earlier, File.ReadAllBytes(Folder));
    }

    /// <summary>REQ-14: each unusable file gets a name of its own, and only once.</summary>
    [Fact]
    public void UnusableFilesAreAllKept()
    {
        new StateFile(Folder).Write(Earlier);
        File.WriteAllBytes(FindUnusablePath(1), [9]);
        var file = new StateFile(Folder);
        file.Read();
        file.MarkAsUnusable();
        Assert.Equal(Earlier, File.ReadAllBytes(StatePath));

        file.Write(Later);
        file.Write([8]);

        Assert.Equal([9], File.ReadAllBytes(FindUnusablePath(1)));
        Assert.Equal(Earlier, File.ReadAllBytes(FindUnusablePath(2)));
        Assert.Equal([8], file.Read());
        Assert.Equal(3, Directory.GetFiles(Folder).Length);
    }

    /// <summary>
    /// REQ-14: while the file has a lock, nothing is written; later it gets its new name first. Only Windows has such
    /// locks for all programs.
    /// </summary>
    [Fact]
    public void LockedFileIsNeverOverwritten()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows refuses to rename a locked file.");
        new StateFile(Folder).Write(Earlier);
        var file = new StateFile(Folder);
        using (new FileStream(StatePath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.Null(file.Read());
            file.Write(Later);
        }

        Assert.Equal(Earlier, File.ReadAllBytes(StatePath));
        Assert.Equal([StatePath], Directory.GetFiles(Folder));

        file.Write(Later);

        Assert.Equal(Earlier, File.ReadAllBytes(FindUnusablePath(1)));
        Assert.Equal(Later, file.Read());
    }

    private string FindUnusablePath(int number) => Path.Combine(Folder, $"hp-48gx-state.unusable-{number}.bin");
}
