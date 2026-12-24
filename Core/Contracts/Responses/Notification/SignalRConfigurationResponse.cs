namespace Core.Contracts.Responses.Notification;

public class SignalRConfigurationResponse
{
    public string HubName { get; set; } = string.Empty;
    public string HubUrl { get; set; } = string.Empty;
    public string ClientMethod { get; set; } = string.Empty;
    public Core.Entities.Notification ClientMethodParameters { get; set; } = new();
    public string Description { get; set; } = string.Empty;
    public string ExampleClientMethodCall { get; set; } = string.Empty;
    public string[] ExampleClientMethodParameters { get; set; } = [];
    public string[] ExampleClientMethodParametersTypes { get; set; } = [];
    public string[] ExampleClientMethodParametersDescription { get; set; } = [];
    public object[] ExampleClientMethodParametersExample { get; set; } = [];
    public string[] ExampleClientMethodParametersExampleDescription { get; set; } = [];
    public string[] ExampleClientMethodParametersExampleJson { get; set; } = [];
    public string[] ExampleClientMethodParametersExampleJsonDescription { get; set; } = [];
}
