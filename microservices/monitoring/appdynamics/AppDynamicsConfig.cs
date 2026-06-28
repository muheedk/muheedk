namespace Monitoring.AppDynamics;

/// <summary>
/// AppDynamics configuration helper for .NET Core microservices.
/// The .NET Core agent is injected via the Dockerfile or Kubernetes init container.
/// Environment variables configure the agent at runtime.
/// </summary>
public static class AppDynamicsConfig
{
    /// <summary>
    /// Environment variables required for AppDynamics .NET Core agent.
    /// Set these in your deployment manifests (Helm values, K8s env, Docker env).
    /// </summary>
    public static readonly Dictionary<string, string> RequiredEnvironmentVariables = new()
    {
        // Controller connection
        ["APPDYNAMICS_CONTROLLER_HOST_NAME"] = "Controller hostname (e.g., company.saas.appdynamics.com)",
        ["APPDYNAMICS_CONTROLLER_PORT"] = "443",
        ["APPDYNAMICS_CONTROLLER_SSL_ENABLED"] = "true",
        ["APPDYNAMICS_AGENT_ACCOUNT_NAME"] = "Account name from AppDynamics license",
        ["APPDYNAMICS_AGENT_ACCOUNT_ACCESS_KEY"] = "Account access key (secret)",

        // Application identity
        ["APPDYNAMICS_AGENT_APPLICATION_NAME"] = "ECommerce-Microservices",
        ["APPDYNAMICS_AGENT_TIER_NAME"] = "Tier name (e.g., OrderService)",
        ["APPDYNAMICS_AGENT_NODE_NAME"] = "Unique node name (typically pod name)",

        // .NET Core profiler (Linux)
        ["CORECLR_PROFILER"] = "{57e1aa68-2229-41aa-9931-a6e93bbc64d8}",
        ["CORECLR_ENABLE_PROFILING"] = "1",
        ["CORECLR_PROFILER_PATH"] = "/opt/appdynamics/libappdprofiler.so",

        // Analytics agent
        ["APPDYNAMICS_ANALYTICS_AGENT_URL"] = "http://analytics-agent:9090/v2/sinks/bt"
    };

    /// <summary>
    /// Business transaction detection rules for Kafka consumers.
    /// Configure these in the AppDynamics controller UI or via REST API.
    /// </summary>
    public static readonly Dictionary<string, string> CustomBusinessTransactions = new()
    {
        ["OrderCreated-Consumer"] = "Kafka consumer processing order-created topic",
        ["InventoryReserved-Consumer"] = "Kafka consumer processing inventory-reserved topic",
        ["OrderCompleted-Consumer"] = "Kafka consumer processing order-completed topic"
    };
}
