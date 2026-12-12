using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Shared;

public class Payment
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    [MaxLength(200)] public string Farmer { get; set; } = "";
    public decimal Amount { get; set; }
    [MaxLength(20)] public string PaymentMethod { get; set; } = "";
    [MaxLength(20)] public string PaymentStatus { get; set; } = "Pending";
    [MaxLength(60)] public string TransactionId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaymentDate { get; set; }
    public bool IsDemo { get; set; } = true;
}
