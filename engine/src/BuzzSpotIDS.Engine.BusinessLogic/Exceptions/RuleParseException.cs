namespace BuzzSpotIDS.Engine.BusinessLogic.Exceptions;

/// <summary>The rule JSON is malformed or doesn't match the rule format (syntax/shape, not meaning).</summary>
public class RuleParseException : Exception
{
    /// <summary>JSON path of the offending element, e.g. "$.conditions.conditions[1].operator".</summary>
    public string? JsonPath { get; }
    public long? LineNumber { get; }

    public RuleParseException(string message, string? jsonPath = null, long? lineNumber = null, Exception? inner = null)
        : base(message, inner)
    {
        JsonPath = jsonPath;
        LineNumber = lineNumber;
    }
}
