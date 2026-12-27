using Dawn.Common.Models;
using FluentAssertions;

namespace Dawn.Common.Tests.Regression;

[TestFixture]
public class StandardLaunchArgsTests
{
    [Test]
    public void ExtractArgumentValue_PreservesValueThatStartsWithPrefixCharacters()
    {
        var args = new[] { "--seq-url=seq.local:1234" };

        var result = StandardLaunchArgs.ExtractArgumentValue("SEQ URL", args);

        result
            .Should().Be("seq.local:1234");
    }

}