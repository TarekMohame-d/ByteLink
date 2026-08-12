using ModularOutbox.Abstractions;

namespace Modules.Identity.IntegrationEvents;

public record UserRegisteredIntegrationEvent(Guid UserId, string Email, string Token, string TokenExpiresAt)
    : IntegrationEvent;
