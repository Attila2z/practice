using System.Threading.Channels;
using MobilityTicketing.Application.Abstractions;

namespace MobilityTicketing.Infrastructure.Events;

public sealed class BackgroundQueueEventPublisher : IEventPublisher
{
    private readonly Channel<object> _channel = Channel.CreateUnbounded<object>();

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : notnull
        => _channel.Writer.WriteAsync(message, cancellationToken).AsTask();

    public IAsyncEnumerable<object> ReadAllAsync(CancellationToken cancellationToken = default)
        => _channel.Reader.ReadAllAsync(cancellationToken);
}
