namespace Shared.Kernel.Messaging;

public interface ICacheInvalidator
{
    string[] CacheKeys { get; }
    string? CacheSetKey { get; }
}

public interface ICacheInvalidatorCommand : ICommand, ICacheInvalidator { }

public interface ICacheInvalidatorCommand <TResponse> : ICommand<TResponse>, ICacheInvalidator { }
