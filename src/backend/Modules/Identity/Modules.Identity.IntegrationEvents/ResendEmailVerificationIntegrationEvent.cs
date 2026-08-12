using ModularOutbox.Abstractions;

namespace Modules.Identity.IntegrationEvents;

public record ResendEmailVerificationIntegrationEvent(string Email, string Token, string TokenExpiresAt)
    : IntegrationEvent;
