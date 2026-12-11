using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace JITAccessController.Web.Blazor.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public partial class DurationAttribute : ValidationAttribute
{
    public bool AllowNegative { get; set; } = false;

    [GeneratedRegex(@"^(?<sign>[+-])?(?:(?:\d+(?:\.\d+)?|\.\d+)(?:ns|us|µs|ms|s|m|h))+$", RegexOptions.CultureInvariant)]
    private static partial Regex DurationRegex();

    public DurationAttribute()
    {
        ErrorMessage = "Invalid duration format. Use numbers with units (ns, us, µs, ms, s, m, h), e.g. '300ms' or '2h45m'.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Let [Required] handle null or empty strings
        if (value is null || (value is string s && string.IsNullOrWhiteSpace(s)))
        {
            return ValidationResult.Success;
        }

        if (value is not string durationStr)
        {
            return new ValidationResult("Duration must be a string.");
        }

        // Go's time.ParseDuration allows bare "0", "+0", or "-0" without a unit
        if (durationStr is "0" or "+0" or "-0")
        {
            return ValidationResult.Success;
        }

        var match = DurationRegex().Match(durationStr);
        if (!match.Success)
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        if (!AllowNegative && match.Groups["sign"].Value == "-")
        {
            return new ValidationResult($"{validationContext.DisplayName} cannot be negative.");
        }

        return ValidationResult.Success;
    }
}