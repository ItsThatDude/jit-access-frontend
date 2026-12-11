using System.ComponentModel.DataAnnotations;
using System.Text.Json;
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

public sealed class CreateRequestModel
{
    [Required]
    public RequestScope Scope { get; set; } = RequestScope.ClusterScoped;

    [Required]
    public RequestType RequestType { get; set; } = RequestType.Role;

    public string Namespace { get; set; } = string.Empty;

    [Required]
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
}