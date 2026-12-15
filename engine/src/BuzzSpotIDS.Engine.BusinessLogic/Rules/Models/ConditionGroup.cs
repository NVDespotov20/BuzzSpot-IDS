using System.Text.Json.Serialization;
using BuzzSpotIDS.Engine.BusinessLogic.Rules.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Rules.Models;

public class ConditionGroup : IOperand
{
    public LogicalOperator Operator { get; set; }

    [JsonPropertyName("conditions")]
    public List<IOperand> Operands { get; set; } = new();
}
