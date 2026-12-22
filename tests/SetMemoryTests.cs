using IconCli;
using Xunit;

namespace IconCli.Tests;

public sealed class SetMemoryTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("icon-cli-tests-").FullName;
    private readonly SetMemory _memory;

    public SetMemoryTests()
    {
        _memory = new SetMemory(_root);
        Directory.CreateDirectory(Path.Combine(_root, "white"));
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void HasNoLastSetBeforeOneWasApplied()
    {
        Assert.Null(_memory.LastSet);
    }

    [Fact]
    public void ReturnsTheSetAppliedLast()
    {
        _memory.RememberSet("white");
        _memory.RememberSet("midnight");

        Assert.Equal("midnight", new SetMemory(_root).LastSet);
    }

    [Fact]
    public void KeepsTheLookButNotTheOneOffSwitches()
    {
        _memory.RememberExtract("white", ["extract", "white", "--floor", "#A0A0A0", "--force", "--curve", "2", "--refresh"]);

        Assert.Equal(["--floor", "#A0A0A0", "--curve", "2"], _memory.ExtractOptions("white"));
    }

    [Fact]
    public void IgnoresATrialOnOneShortcut()
    {
        _memory.RememberExtract("white", ["extract", "white", "--only", "Postman", "--curve", "2", "--force"]);

        Assert.Empty(_memory.ExtractOptions("white"));
    }

    [Fact]
    public void AddingIconsDoesNotReplaceTheStoredLook()
    {
        _memory.RememberExtract("white", ["extract", "white", "--curve", "2"]);
        _memory.RememberExtract("white", ["extract", "white"]);

        Assert.Equal(["--curve", "2"], _memory.ExtractOptions("white"));
    }

    [Fact]
    public void RebuildingReplacesTheStoredLook()
    {
        _memory.RememberExtract("white", ["extract", "white", "--curve", "2"]);
        _memory.RememberExtract("white", ["extract", "white", "--cut", "10", "--force"]);

        Assert.Equal(["--cut", "10"], _memory.ExtractOptions("white"));
    }
}
