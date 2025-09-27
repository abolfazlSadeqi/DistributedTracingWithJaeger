using System.Diagnostics;

namespace JaegerDemo.Classes.Core;

public static class ActivitySources
{
    public static readonly ActivitySource Api = new("Test.Api");
    public static readonly ActivitySource Services = new("Test.Services");
    public static readonly ActivitySource Repository = new("Test.Repository");
    public static readonly ActivitySource Integration = new("Test.Integration");
    public static readonly ActivitySource Messaging = new("Test.Messaging");
}

