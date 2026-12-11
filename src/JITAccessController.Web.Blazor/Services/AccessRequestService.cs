using System;
using System.Threading.Tasks;
using JITAccessController.Web.Blazor.Kubernetes;
using JITAccessController.Web.Blazor.Models;
using JITAccessController.Web.Blazor.Options;
using k8s;
using k8s.Models;
using Microsoft.Extensions.Options;

namespace JITAccessController.Web.Blazor.Services
{
    public interface IAccessRequestService
    {
        Task CreateRequestAsync(CreateRequestModel request);

        Task CreateResponseAsync(BaseAccessRequest request, string response, string username, IEnumerable<string> groups);
    }

    public class AccessRequestService : IAccessRequestService
    {
        private IOptions<JITAccessOptions> _options;
        private IKubernetes _k8sClient;

        public AccessRequestService(IKubernetes k8sClient, IOptions<JITAccessOptions> accessOptions)
        {
            _options = accessOptions;
            _k8sClient = k8sClient;
        }

        public async Task CreateRequestAsync(CreateRequestModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Subject))
                throw new ArgumentException("Request subject is required", nameof(request.Subject));

            KubernetesEntityAttribute? metadata;

            if (string.IsNullOrWhiteSpace(request.Namespace)) {
                metadata = typeof(ClusterAccessRequest).GetKubernetesTypeMetadata();
            } else {
                metadata = typeof(AccessRequest).GetKubernetesTypeMetadata();
            }

            if(metadata == null) {
                return;
            }

            string apiVersion = string.Format("{0}/{1}", metadata.Group, metadata.ApiVersion);
            string kind = metadata.Kind;

            var cr = new AccessRequest() {
                Kind = kind,
                ApiVersion = apiVersion,
                Metadata = new V1ObjectMeta {
                    GenerateName = "request-",
                    NamespaceProperty = request.Namespace
                },
                Spec = new AccessRequestSpec {
                    Subject = request.Subject,
                    Groups = request.Groups,
                    Role = request.DeserializeRoleRef(),
                    Permissions = request.Permissions,
                    Duration = request.Duration,
                    Justification = request.Justification
                }
            };

            var headers = new Dictionary<string, IReadOnlyList<string>>();

            if (_options.Value.UseImpersonation) {
                headers.Add("Impersonate-User", new List<string>([request.Subject]));
                headers.Add("Impersonate-Group", request.Groups);
            }

            if (string.IsNullOrWhiteSpace(cr.Namespace())) {
                var clientResponse = await _k8sClient.CustomObjects.CreateClusterCustomObjectWithHttpMessagesAsync(
                    cr, 
                    metadata.Group, 
                    metadata.ApiVersion,
                    metadata.PluralName,
                    customHeaders: headers);
            }
            else {
                var clientResponse = await _k8sClient.CustomObjects.CreateNamespacedCustomObjectWithHttpMessagesAsync(
                    cr, 
                    metadata.Group, 
                    metadata.ApiVersion, 
                    cr.Namespace(),
                    metadata.PluralName,
                    customHeaders: headers);
            }
        }

        public async Task CreateResponseAsync(BaseAccessRequest request, string response, string username, IEnumerable<string> groups)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("username is required", nameof(username));

            try
            {
                await request.CreateResponseAsync(_k8sClient, username, groups, response, useImpersonation: _options.Value.UseImpersonation);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
