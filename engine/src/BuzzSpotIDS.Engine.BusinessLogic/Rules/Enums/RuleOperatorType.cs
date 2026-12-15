namespace BuzzSpotIDS.Engine.BusinessLogic.Rules.Enums;

public enum RuleOperatorType
{
    Equals = 1, // Method is POST
    NotEquals = 2, // Method is not GET
    Contains = 3, // Query contains a keyword
    StartsWith = 4, // Path starts with /admin
    EndsWith = 5, // Path ends with .php
    Regex = 6, // Path matches a pattern
    GreaterThan = 7, // Duration exceeds 5000 ms
    LessThan = 8, // Status code is below 400
    Exists = 9, // A particular header exists
    In = 10 // Status code is one of several value
}
