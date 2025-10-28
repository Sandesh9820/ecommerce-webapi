using System.Text.Json.Serialization;

namespace ECommerceWebApplication.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RefundMethod
    {
        Original,   
        PayPal,
        Stripe,
        BankTransfer,
        Manual
    }
}
