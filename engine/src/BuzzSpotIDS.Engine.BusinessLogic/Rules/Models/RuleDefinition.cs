using BuzzSpotIDS.Engine.DataAccess.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Models;

public class RuleDefinition
{
    public string Id { get; set; }
    public int Version { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public AlertSeverity Severity { get; set; }
    public EventType EventType { get; set; }
    public bool Enabled { get; set; }
    public ConditionGroup Conditions { get; set; }
}