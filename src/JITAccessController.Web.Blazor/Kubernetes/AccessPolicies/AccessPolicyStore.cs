using k8s.Models;

namespace JITAccessController.Web.Blazor.Kubernetes;

public class AccessPolicyStore : CustomResourceStore<AccessPolicy>
{
    public IReadOnlyCollection<AccessPolicy> Requestable(string username, IEnumerable<string> groups)
    {
        return All.Where(p => p.RequesterMatches(username, groups)).ToList().AsReadOnly();
    }
}