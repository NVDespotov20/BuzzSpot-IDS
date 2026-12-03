using BuzzSpotIDS.Engine.BusinessLogic.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Models;

public class RuleCondition : IOperand
{
    public RuleOperatorType Operator { get; set; }
    public string Field { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? StatusCode { get; set; } = string.Empty;
    public bool ignoreCase { get; set; }
}
