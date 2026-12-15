using System.Text.Json;
using System.Text.Json.Serialization;
using BuzzSpotIDS.Engine.BusinessLogic.Exceptions;
using BuzzSpotIDS.Engine.BusinessLogic.Rules.Models;

namespace BuzzSpotIDS.Engine.BusinessLogic.Rules;

/// <summary>
/// Turns rule JSON into RuleDefinitions. Checks syntax and shape only.
/// Meaning (does the field exist, does the operator fit, is the value the right type) is RuleValidator's job.
/// </summary>
public class RuleParser
{
    // Build the options once and reuse them: JsonSerializerOptions caches type metadata,
    // so creating a new instance for every call is slow. Once used, the instance is read-only and thread-safe.
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,   // Id <-> "id"
        PropertyNameCaseInsensitive = false,                 // a wrongly-cased key fails instead of being accepted
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, // unknown keys ("feild") are errors, not silently ignored
        RespectNullableAnnotations = true,                   // "name": null on a non-nullable string is an error
        ReadCommentHandling = JsonCommentHandling.Skip,      // allows // comments in hand-written rule files
        AllowTrailingCommas = true,
        MaxDepth = 32,                                       // limit nesting; deep nesting = deep recursion
        WriteIndented = true,
        Converters =
        {
            // "High" instead of 3. allowIntegerValues: false rejects "severity": 3,
            // which would otherwise also accept undefined numbers like 99.
            new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false),
            new OperandJsonConverter(),
        },
    };

    /// <summary>Parses a single rule object.</summary>
    public RuleDefinition Parse(string json)
    {
        var rule = Deserialize<RuleDefinition>(json);
        return rule ?? throw new RuleParseException("Rule JSON is 'null'.");
    }

    /// <summary>Parses a JSON array of rule objects, e.g. a rule file.</summary>
    public IReadOnlyList<RuleDefinition> ParseMany(string json)
    {
        var rules = Deserialize<List<RuleDefinition?>>(json)
                    ?? throw new RuleParseException("Rule JSON is 'null'.");

        // Nullable annotations aren't enforced on collection elements, so check for `null` entries here.
        var nullIndex = rules.FindIndex(r => r is null);
        if (nullIndex >= 0)
            throw new RuleParseException("Rule entry is 'null'.", $"$[{nullIndex}]");

        return rules!;
    }

    /// <summary>Serialize back to JSON, e.g. for RuleVersion.DefinitionJson.</summary>
    public string Serialize(RuleDefinition rule) => JsonSerializer.Serialize(rule, Options);

    private static T? Deserialize<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new RuleParseException("Rule JSON is empty.");

        try
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException ex)
        {
            // JsonException already carries where it failed; keep that information.
            // Note: LineNumber is 0-based. Paths inside nested conditions are relative to that condition,
            // because OperandJsonConverter deserializes each condition separately.
            throw new RuleParseException($"Invalid rule JSON: {ex.Message}", ex.Path, ex.LineNumber, ex);
        }
    }
}
