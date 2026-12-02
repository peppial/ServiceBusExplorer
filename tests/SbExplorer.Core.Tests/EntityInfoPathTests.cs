using SbExplorer.Core.Management;

namespace SbExplorer.Core.Tests;

public class EntityInfoPathTests
{
    [Theory]
    [InlineData("orders", "orders", null)]
    [InlineData("events/Subscriptions/billing", "events", "billing")]
    [InlineData("previsesystems/events/trade/trade.load/Subscriptions/fee", "previsesystems/events/trade/trade.load", "fee")]
    [InlineData("a/b/Subscriptions/fee/Rules/$Default", "a/b", "fee")]
    public void Splits_paths_without_breaking_topic_names_that_contain_slashes(string path, string topic, string? subscription)
    {
        Assert.Equal((topic, subscription), EntityInfo.SplitPath(path));
    }

    [Fact]
    public void Paths_round_trip_through_the_builders()
    {
        var info = new EntityInfo
        {
            Kind = EntityKind.Rule,
            Name = "r",
            Path = EntityInfo.RulePath("a/b/c", "sub", "r"),
        };
        Assert.Equal("a/b/c", info.TopicName);
        Assert.Equal("sub", info.SubscriptionName);
    }
}
