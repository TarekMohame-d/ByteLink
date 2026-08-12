using ModularOutbox.Abstractions;

namespace Modules.Identity.IntegrationEvents;

public record ForgetPasswordIntegrationEvent(string Email, string Token, string TokenExpiresAt)
    : IntegrationEvent;
