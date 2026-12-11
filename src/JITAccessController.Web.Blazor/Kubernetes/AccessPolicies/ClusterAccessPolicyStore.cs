using k8s.Models;

namespace JITAccessController.Web.Blazor.Kubernetes;

public class ClusterAccessPolicyStore : CustomResourceStore<ClusterAccessPolicy>
{
    public IReadOnlyCollection<ClusterAccessPolicy> Requestable(string username, IEnumerable<string> groups)
    {
        return All.Where(p => p.RequesterMatches(username, groups)).ToList().AsReadOnly();
    }
}