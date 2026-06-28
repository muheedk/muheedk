namespace Shared.Kafka;

public static class KafkaTopics
{
    public const string OrderCreated = "order-created";
    public const string InventoryReserved = "inventory-reserved";
    public const string OrderCompleted = "order-completed";
    public const string NotificationRequested = "notification-requested";
}
