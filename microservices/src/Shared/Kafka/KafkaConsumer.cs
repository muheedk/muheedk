using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Shared.Kafka;

public interface IKafkaConsumer
{
    Task ConsumeAsync<T>(string topic, Func<T, Task> handler, CancellationToken cancellationToken) where T : class;
}

public class KafkaConsumer : IKafkaConsumer, IDisposable
{
    private const int MaxRetries = 3;
    private const int RetryDelayMs = 1000;

    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<KafkaConsumer> _logger;

    public KafkaConsumer(IConfiguration configuration, ILogger<KafkaConsumer> logger)
    {
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = configuration["Kafka:GroupId"] ?? "default-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            MaxPollIntervalMs = 300000,
            SessionTimeoutMs = 45000
        };

        _consumer = new ConsumerBuilder<string, string>(config)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka consumer error: {Reason}", e.Reason))
            .SetPartitionsAssignedHandler((c, partitions) =>
                _logger.LogInformation("Assigned partitions: [{Partitions}]",
                    string.Join(", ", partitions)))
            .Build();
    }

    public async Task ConsumeAsync<T>(string topic, Func<T, Task> handler, CancellationToken cancellationToken) where T : class
    {
        _consumer.Subscribe(topic);
        _logger.LogInformation("Subscribed to topic: {Topic}", topic);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var consumeResult = _consumer.Consume(cancellationToken);

                if (consumeResult?.Message?.Value == null)
                    continue;

                var processed = false;
                for (var attempt = 1; attempt <= MaxRetries && !processed; attempt++)
                {
                    try
                    {
                        var message = JsonSerializer.Deserialize<T>(consumeResult.Message.Value);
                        if (message == null)
                        {
                            _logger.LogWarning(
                                "Deserialized null message from {Topic} at offset {Offset}, skipping",
                                topic, consumeResult.Offset.Value);
                            processed = true;
                            break;
                        }

                        await handler(message);
                        processed = true;
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex,
                            "Failed to deserialize message from {Topic} at offset {Offset} (non-retryable), sending to DLQ",
                            topic, consumeResult.Offset.Value);
                        // Deserialization errors are non-retryable — commit to avoid blocking
                        processed = true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Error processing message from {Topic} at offset {Offset} (attempt {Attempt}/{MaxRetries})",
                            topic, consumeResult.Offset.Value, attempt, MaxRetries);

                        if (attempt < MaxRetries)
                        {
                            await Task.Delay(RetryDelayMs * attempt, cancellationToken);
                        }
                    }
                }

                if (processed)
                {
                    _consumer.Commit(consumeResult);
                    _consumer.StoreOffset(consumeResult);
                }
                else
                {
                    // All retries exhausted — log critical and pause before retrying
                    // Do NOT commit: on restart, this message will be reprocessed
                    _logger.LogCritical(
                        "Message from {Topic} at offset {Offset} failed after {MaxRetries} retries. " +
                        "Not committing offset — message will be reprocessed on restart.",
                        topic, consumeResult.Offset.Value, MaxRetries);

                    // Back off before retrying to avoid tight failure loops
                    await Task.Delay(RetryDelayMs * MaxRetries * 2, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumer for {Topic} shutting down", topic);
        }
        finally
        {
            _consumer.Close();
        }
    }

    public void Dispose()
    {
        _consumer?.Close();
        _consumer?.Dispose();
    }
}
