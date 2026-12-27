using System.Diagnostics;
using Dawn.Common.Models;
using Dawn.Common.Windows.Extensions;
using FluentAssertions;

namespace Dawn.Common.Windows.Tests.Integration;

[TestFixture(TestOf = typeof(ProcessEx))]
public class ProcessTests
{
    [Test]
    public void Should_GetParentProcessId()
    {
        // Arrange
        var proc = Process.GetCurrentProcess();
        
        // Act
        var parentId = proc.ParentId;

        // Assert
        parentId.IsSuccess
            .Should().Be(true);
        
        parentId.Value
            .Should().NotBe(-1)
            .And.Subject.Should().NotBe(proc.Id);
        
        Assert.Pass($"Parent id: {parentId}");
    }
    
    [Test]
    public void Should_GetParentProcess()
    {
        // Arrange
        var proc = Process.GetCurrentProcess();
        
        // Act
        var parent = proc.GetParentProcess();

        // Assert
        switch (parent.Value)
        {
            case Process parentProc:
                Assert.Pass($"Parent: {parentProc.ProcessName}");
                return;
            default:
                Assert.Fail(parent.Value!.ToString()!);
                break;
        }
    }

    [Test]
    public void Should_Evict_Oldest_CacheEntry()
    {
        // Arrange
        var sut = new BoundedCache<int, string>(limit: 3);

        // Act
        sut.GetOrAdd(1, _ => "one");
        sut.GetOrAdd(2, _ => "two");
        sut.GetOrAdd(3, _ => "three");
        sut.GetOrAdd(4, _ => "four");

        // Assert
        sut.Count.Should().Be(3);
        sut.ContainsKey(1).Should().BeFalse("the first inserted entry should be evicted");
        sut.ContainsKey(2).Should().BeTrue();
        sut.ContainsKey(3).Should().BeTrue();
        sut.ContainsKey(4).Should().BeTrue();
    }
}