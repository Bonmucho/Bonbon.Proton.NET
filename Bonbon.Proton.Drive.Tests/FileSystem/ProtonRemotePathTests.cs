using Bonbon.Proton.Drive.FileSystem;

namespace Bonbon.Proton.Drive.Tests.FileSystem;

public sealed class ProtonRemotePathTests
{
    [Fact]
    public void Root_IsRoot()
    {
        Assert.True(ProtonRemotePath.Root.IsRoot);
        Assert.Equal("/", ProtonRemotePath.Root.Value);
    }

    [Fact]
    public void MyFiles_IsNotRoot()
    {
        Assert.False(ProtonRemotePath.MyFiles.IsRoot);
    }

    [Fact]
    public void Constructor_RejectsRelativePath()
    {
        Assert.Throws<ArgumentException>(() => new ProtonRemotePath("my-files"));
    }

    [Fact]
    public void Constructor_RejectsEmptyPath()
    {
        Assert.ThrowsAny<ArgumentException>(() => new ProtonRemotePath(" "));
    }

    [Fact]
    public void Constructor_RejectsNullCharacter()
    {
        Assert.Throws<ArgumentException>(() => new ProtonRemotePath("/my-files/a\0b"));
    }

    [Fact]
    public void Combine_AppendsNames()
    {
        var path = ProtonRemotePath.MyFiles.Combine("folder", "report.txt");

        Assert.Equal("/my-files/folder/report.txt", path.Value);
    }

    [Fact]
    public void Combine_AppendsToRoot()
    {
        var path = ProtonRemotePath.Root.Combine("my-files");

        Assert.Equal("/my-files", path.Value);
    }

    [Fact]
    public void Combine_EscapesForwardSlashInName()
    {
        var path = ProtonRemotePath.MyFiles.Combine("foo/bar");

        Assert.Equal(@"/my-files/foo\/bar", path.Value);
    }

    [Fact]
    public void Combine_WithoutNames_ReturnsSamePath()
    {
        var path = ProtonRemotePath.MyFiles.Combine();

        Assert.Equal(ProtonRemotePath.MyFiles, path);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        Assert.Equal("/devices/phone", new ProtonRemotePath("/devices").Combine("phone").ToString());
    }

    [Fact]
    public void Equality_IsValueBased()
    {
        var first = new ProtonRemotePath("/my-files/file.txt");
        var second = ProtonRemotePath.MyFiles.Combine("file.txt");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}
