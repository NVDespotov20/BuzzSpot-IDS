using System.Text.Json;
using BuzzSpotIDS.Engine.BusinessLogic.Rules.Enums;

namespace BuzzSpotIDS.Engine.BusinessLogic.Rules.Models;

public class RuleCondition : IOperand
{
    public RuleOperatorType Operator { get; set; }
    public string Field { get; set; } = string.Empty;

    // JsonElement keeps the raw JSON type (string / number / array / ...).
    // The validator checks it against the field's type; the compiler converts it once.
    // Optional because `Exists` needs no value.
    public JsonElement? Value { get; set; }

    public bool IgnoreCase { get; set; }
}
