using BuzzSpotIDS.Engine.DataAccess.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Rules.Models;

public class RuleDefinition
{
    /// <summary>Human-readable rule identifier, e.g. "HTTP-001". Stable across versions.</summary>
    public required string Id { get; set; }
    public required int Version { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required AlertSeverity Severity { get; set; }
    public required EventType EventType { get; set; }
    public bool Enabled { get; set; } = true;
    public required ConditionGroup Conditions { get; set; }
}
