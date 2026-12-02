namespace SbExplorer.Core.Management;

public enum EntityKind
{
    Queue,
    Topic,
    Subscription,
    Rule,
}

public sealed record MessageCounts(long Active, long DeadLetter, long Scheduled, long Transfer, long TransferDeadLetter)
{
    public long Total => Active + DeadLetter + Scheduled + Transfer + TransferDeadLetter;
}

/// <summary>One row on the properties panel.</summary>
public sealed record EntityProperty(string Group, string Name, string Value);

/// <summary>
/// SDK-independent snapshot of a queue, topic, subscription or rule, including runtime counts when the
/// namespace reports them.
/// </summary>
public sealed record EntityInfo
{
    public required EntityKind Kind { get; init; }

    /// <summary>The entity's name within its parent, e.g. <c>all-events</c> for a subscription.</summary>
    public required string Name { get; init; }

    /// <summary>Unique path: <c>orders</c>, <c>events/Subscriptions/all-events</c>, <c>…/Rules/$Default</c>.</summary>
    public required string Path { get; init; }

    public string Status { get; init; } = "Active";
    public MessageCounts? Counts { get; init; }
    public bool RequiresSession { get; init; }

    /// <summary>Deliveries before Service Bus dead-letters a message (queues and subscriptions).</summary>
    public int? MaxDeliveryCount { get; init; }
    public string? ForwardTo { get; init; }
    public IReadOnlyList<EntityProperty> Properties { get; init; } = [];

    public bool IsDisabled => !string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);

    /// <summary>The topic this subscription or rule belongs to. Topic names may contain '/', so paths are never split on it.</summary>
    public string TopicName => SplitPath(Path).Topic;

    /// <summary>The subscription a rule belongs to, or the subscription itself; null for queues and topics.</summary>
    public string? SubscriptionName => SplitPath(Path).Subscription;

    /// <summary>
    /// Splits <c>topic/Subscriptions/sub[/Rules/rule]</c> into topic and subscription. The topic name may itself
    /// contain slashes (<c>a/b/c</c>), so the markers are searched from the end rather than splitting on '/'.
    /// Queue and topic paths come back as (path, null).
    /// </summary>
    public static (string Topic, string? Subscription) SplitPath(string path)
    {
        const string subscriptions = "/Subscriptions/";
        var rules = path.LastIndexOf("/Rules/", StringComparison.Ordinal);
        var subscriptionPath = rules >= 0 ? path[..rules] : path;
        var marker = subscriptionPath.LastIndexOf(subscriptions, StringComparison.Ordinal);
        return marker < 0
            ? (path, null)
            : (subscriptionPath[..marker], subscriptionPath[(marker + subscriptions.Length)..]);
    }

    public static string SubscriptionPath(string topic, string subscription) => $"{topic}/Subscriptions/{subscription}";

    public static string RulePath(string topic, string subscription, string rule) =>
        $"{SubscriptionPath(topic, subscription)}/Rules/{rule}";
}
