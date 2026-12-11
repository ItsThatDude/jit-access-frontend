using k8s;
using k8s.Autorest;
using k8s.Models;

namespace JITAccessController.Web.Blazor.Kubernetes;

public class CustomResourceClient<T> : GenericClient where T : IKubernetesObject
{
    private readonly IKubernetes _kubernetes;

    public static KubernetesEntityAttribute Metadata = typeof(T).GetKubernetesTypeMetadata();

    public CustomResourceClient(
        IKubernetes kubernetes,
        bool disposeClient = true)
        : base(kubernetes, Metadata.Group, Metadata.ApiVersion,
            Metadata.PluralName, disposeClient)
    {
        _kubernetes = kubernetes;
    }

    public IAsyncEnumerable<(WatchEventType, T)> WatchFromAsync(
        string? resourceVersion,
        Action<Exception>? onError = null,
        CancellationToken cancel = default)
    {
        Task<HttpOperationResponse<T>> responseTask = _kubernetes.CustomObjects
            .ListClusterCustomObjectWithHttpMessagesAsync<T>(
                Metadata.Group,
                Metadata.ApiVersion,
                Metadata.PluralName,
                resourceVersion: resourceVersion,
                watch: true, 
                cancellationToken: cancel);
        return responseTask.WatchAsync<T, T>(onError, cancel);
    }
}