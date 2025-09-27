namespace JaegerDemo.Controllers.Simple;

public class OrderRequest
{
    public string CustomerId { get; set; } = "";
    public List<string> Items { get; set; } = new();
    public string PaymentMethod { get; set; } = "CreditCard";
    public double TotalAmount { get; set; }
}
