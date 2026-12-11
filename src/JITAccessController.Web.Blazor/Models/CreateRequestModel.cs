using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using JITAccessController.Web.Blazor.Validation;
using k8s.Models;

namespace JITAccessController.Web.Blazor.Models;

public enum RequestScope
{
    [Display(Name = "Cluster")]
    ClusterScoped,

    [Display(Name = "Namespaced")]
    NamespaceScoped
}

public enum RequestType
{
    [Display(Name = "Role")]
    Role,

    [Display(Name = "Permissions")]
    Permissions
}

public sealed class CreateRequestModel : IValidatableObject
{
    [Required]
    public RequestScope Scope { get; set; } = RequestScope.ClusterScoped;

    [Required]
    public RequestType RequestType { get; set; } = RequestType.Role;

    public string Namespace { get; set; } = string.Empty;

    [Required]
    [Duration]
    public string Duration { get; set; } = "5m";

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public List<string> Groups {get; set;} = new List<string>();

    [Required]
    public string Justification { get; set; } = string.Empty;

    public string? Role { get; set; }

    public List<V1PolicyRule> Permissions { get; set; } = new();

    public V1RoleRef? DeserializeRoleRef()
    {
        if (string.IsNullOrWhiteSpace(Role))
            return null;

        return JsonSerializer.Deserialize<V1RoleRef>(Role);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var hasRole = !string.IsNullOrWhiteSpace(Role);
        var hasPermissions = Permissions != null && Permissions.Count > 0;

        if (!hasRole && !hasPermissions)
        {
            yield return new ValidationResult(
                "Either Role or Permissions must be provided in the request.",
                [nameof(Role), nameof(Permissions)]
            );
        }

        if (hasRole == hasPermissions)
        {
            yield return new ValidationResult(
                "Please provide either a Role or a set of Permissions, but not both.",
                [nameof(Role), nameof(Permissions)]
            );
        }
    }
}