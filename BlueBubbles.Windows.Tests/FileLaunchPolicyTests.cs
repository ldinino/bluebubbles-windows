using BlueBubbles.Core.Utils;

namespace BlueBubbles.Windows.Tests;

public class FileLaunchPolicyTests
{
    [Theory]
    [InlineData(".bat")]
    [InlineData(".cmd")]
    [InlineData(".exe")]
    [InlineData(".hta")]
    [InlineData(".iso")]
    [InlineData(".js")]
    [InlineData(".library-ms")]
    [InlineData(".lnk")]
    [InlineData(".msi")]
    [InlineData(".ps1")]
    [InlineData(".scr")]
    [InlineData(".search-ms")]
    [InlineData(".settingcontent-ms")]
    [InlineData(".url")]
    [InlineData(".vbs")]
    [InlineData(".vhdx")]
    public void IsDangerous_ProgramsScriptsAndShortcuts_True(string extension)
        => Assert.True(FileLaunchPolicy.IsDangerous(@"C:\invented\file" + extension));

    [Theory]
    [InlineData(@"C:\invented\photo.jpg")]
    [InlineData(@"C:\invented\clip.mov")]
    [InlineData(@"C:\invented\voice.m4a")]
    [InlineData(@"C:\invented\report.pdf")]
    [InlineData(@"C:\invented\no-extension")]
    public void IsDangerous_OrdinaryFiles_False(string path)
        => Assert.False(FileLaunchPolicy.IsDangerous(path));

    [Theory]
    [InlineData(@"C:\invented\file.EXE")]
    [InlineData(@"C:\invented\file.exe.")]
    [InlineData(@"C:\invented\file.exe ")]
    [InlineData(@"C:\invented\photo.jpg.exe")]
    public void IsDangerous_ReadsTheExtensionAsWindowsDoes(string path)
        => Assert.True(FileLaunchPolicy.IsDangerous(path));

    [Theory]
    [InlineData(@"C:\invented\clip.mp4", true)]
    [InlineData(@"C:\invented\clip.MOV", true)]
    [InlineData(@"C:\invented\clip.mov.exe", false)]
    [InlineData(@"C:\invented\report.pdf", false)]
    [InlineData(@"C:\invented\clip", false)]
    public void IsVideoFile_GoesByExtension(string path, bool expected)
        => Assert.Equal(expected, FileLaunchPolicy.IsVideoFile(path));
}
