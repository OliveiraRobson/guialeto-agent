namespace GuialetoAgent.Domain.Entities;

/// <summary>
/// Represents a strategic decision made autonomously by the AI marketing agent.
/// </summary>
public record PostDecision(
    string Topic,
    string Platform,
    string PostType,
    string Reasoning,
    string Angle
);
