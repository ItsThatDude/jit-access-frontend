using System.ComponentModel.DataAnnotations;
using System.Reflection;
using JITAccessController.Web.Blazor.Kubernetes;
using k8s.Models;
using Microsoft.VisualBasic;

namespace JITAccessController.Web.Blazor;

public static class AccessPolicyExtensions
{

    public static bool RequesterMatches(this BaseAccessPolicy policy, string username, IEnumerable<string> groups)
    {
        if (policy.Spec == null)
            return false;

        return policy.Spec.Requesters.Any(r => 
            (r.Kind == "User" && r.Name == username) || 
            (r.Kind == "Group" && groups.Any(g => r.Name == g))
        );
    }
    public static bool CanIRequestRole(this BaseAccessPolicy policy, V1RoleRef role, string username, IEnumerable<string> groups)
    {
        if (policy.Spec == null)
            return false;

        if (!policy.RequesterMatches(username, groups))
            return false;

        if (policy.Spec.AllowedRoles.Any(r => r == role))
            return true;
        
        return false;
    }
    
    public static bool CanIRequestPermissions(this BaseAccessPolicy policy, IEnumerable<V1PolicyRule> permissions, string username, IEnumerable<string> groups)
    {
        if (policy.Spec == null || !policy.RequesterMatches(username, groups))
            return false;

        return permissions.All(permission =>
            policy.Spec.AllowedPermissions.Any(rule =>
                permission.ApiGroups.All(pg =>
                    rule.ApiGroups.Contains("*") || rule.ApiGroups.Contains(pg)) &&
                permission.Verbs.All(pv =>
                    rule.Verbs.Contains("*") || rule.Verbs.Contains(pv)) &&
                permission.Resources.All(pr =>
                    rule.Resources.Contains("*") || rule.Resources.Contains(pr)) &&
                (rule.ResourceNames.Count == 0 ||
                    (permission.ResourceNames.Count > 0 &&
                    permission.ResourceNames.All(rule.ResourceNames.Contains)))
        ));
    }
}