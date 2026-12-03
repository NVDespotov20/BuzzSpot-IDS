using BuzzSpotIDS.Engine.BusinessLogic.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Models;

public class ConditionGroup : IOperand
{
    public LogicalOperator Operator { get; set; }

    public List<IOperand> Operands { get; set; } = new();

}
