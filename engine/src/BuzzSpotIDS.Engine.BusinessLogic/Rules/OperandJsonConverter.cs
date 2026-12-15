using System.Text.Json;
using System.Text.Json.Serialization;
using BuzzSpotIDS.Engine.BusinessLogic.Rules.Models;

namespace BuzzSpotIDS.Engine.BusinessLogic.Rules;

/// <summary>
/// Decides whether a JSON object inside "conditions" is a group or a single condition,
/// based on its shape: has "conditions" => ConditionGroup, has "field" => RuleCondition.
/// </summary>
public sealed class OperandJsonConverter : JsonConverter<IOperand>
{
    public override IOperand Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException($"Expected a condition object but found {reader.TokenType}.");

        // Utf8JsonReader is forward-only: we can't look at the properties and then rewind.
        // So buffer this one object into a JsonDocument, inspect it, then deserialize from it.
        using var document = JsonDocument.ParseValue(ref reader);
        var element = document.RootElement;

        var isGroup = element.TryGetProperty("conditions", out _);
        var isCondition = element.TryGetProperty("field", out _);

        // Deserializing the *concrete* type does not call this converter again for the object itself,
        // only for the IOperand items inside a ConditionGroup's list. That's where the recursion happens.
        return (isGroup, isCondition) switch
        {
            (true, false) => element.Deserialize<ConditionGroup>(options)!,
            (false, true) => element.Deserialize<RuleCondition>(options)!,
            (true, true) => throw new JsonException("A condition cannot have both 'conditions' and 'field'."),
            _ => throw new JsonException("A condition must have either 'conditions' (group) or 'field' (single condition)."),
        };
    }

    public override void Write(Utf8JsonWriter writer, IOperand value, JsonSerializerOptions options)
    {
        // Serialize as the runtime type; serializing as IOperand would write "{}".
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
