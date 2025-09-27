namespace JaegerDemo.Classes.Core;

public static class SpanNames
{
    // API
    public const string Api_CreateOrder = "Api.Order.Create";
    public const string Api_GetOrder = "Api.Order.Get";

    // Service
    public const string Service_Order_Create = "Service.Order.Create";
    public const string Service_Order_Validate = "Service.Order.Validate";

    // Repository
    public const string Repository_Order_Save = "Repository.Order.Save";
    public const string Repository_Order_Get = "Repository.Order.Get";

    // Integration
    public const string Integration_Payment_Process = "Integration.Payment.Process";

    // Messaging
    public const string Messaging_Order_Published = "Messaging.Order.Published";
}
