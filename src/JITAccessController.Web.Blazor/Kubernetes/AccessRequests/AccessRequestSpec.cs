using System.Text.Json.Serialization;
using k8s.Models;

namespace JITAccessController.Web.Blazor.Kubernetes;

public class AccessRequestSpec
{
    [JsonPropertyName("subject")]
    public string Subject { get; set; } = "";

    [JsonPropertyName("groups")]
    public List<string> Groups { get; set; } = new();

    [JsonPropertyName("role")]
    public V1RoleRef? Role { get; set; }

    [JsonPropertyName("permissions")]
    public List<V1PolicyRule> Permissions { get; set; } = new();

    [JsonPropertyName("duration")]
    public string Duration { get; set; } = string.Empty;

    [JsonPropertyName("justification")]
    public string Justification { get; set; } = string.Empty;
}