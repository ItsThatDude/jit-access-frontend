using k8s.Models;

namespace JITAccessController.Web.Blazor.Kubernetes;

public class AccessPolicySpec
{
    public List<Rbacv1Subject> Requesters { get; set; } = new();
    public List<V1RoleRef> AllowedRoles { get; set; } = new();
    public List<V1PolicyRule> AllowedPermissions { get; set; } = new();
    public string MaxDuration { get; set; } = string.Empty;

    public List<Rbacv1Subject> Approvers { get; set; } = new();

    public bool AllowSelfApproval { get; set; } = false;
}