using System.ComponentModel.DataAnnotations;
namespace AgriConnect.Shared;

public class SupplyRequest
{
    public int Id { get; set; }
    public string Farmer { get; set; } = "";
    [Required, MaxLength(100)]
    public string Item { get; set; } = "";
    [Range(1, 1000000)]
    public int Quantity { get; set; }
    [Required, MaxLength(200)]
    public string Location { get; set; } = "";
    [Required, MaxLength(100)]
    public string Region { get; set; } = "Ampara";
    [MaxLength(200)]
    public string? AssignedOfficer { get; set; }
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = "Pending";
    public int? SelectedQuoteId { get; set; }
    public string? Supplier { get; set; }
    public decimal? Total { get; set; }
    public string DeliveryStatus { get; set; } = "Not dispatched";
}

public class Crop
{
    public int Id { get; set; }
    public string Farmer { get; set; } = "";
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";
    [Range(1, 1000000)]
    public int Quantity { get; set; }
    [Range(0.01, 10000000)]
    public decimal Price { get; set; }
    [Required, MaxLength(100)]
    public string Contact { get; set; } = "";
}

public class Inventory
{
    public int Id { get; set; }
    public string Supplier { get; set; } = "";
    [Required, MaxLength(100)]
    public string Item { get; set; } = "";
    [Range(0, 1000000)]
    public int Stock { get; set; }
    [Range(0.01, 10000000)]
    public decimal Price { get; set; }
}

public class Quote
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public string Supplier { get; set; } = "";
    [Range(1, 1000000)]
    public int Stock { get; set; }
    [Range(0.01, 10000000)]
    public decimal UnitPrice { get; set; }
    public DateTime DeliveryDate { get; set; }
}

public class Decision
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public string Officer { get; set; } = "";
    public bool Approved { get; set; }
    [Required, MaxLength(500)]
    public string Notes { get; set; } = "";
    public DateTime Created { get; set; } = DateTime.UtcNow;
}

public class Recommendation
{
    public int Id { get; set; }
    public string Officer { get; set; } = "";
    [Required, MaxLength(100)]
    public string Title { get; set; } = "";
    [Required, MaxLength(1000)]
    public string Advice { get; set; } = "";
}

public class Account
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public bool Active { get; set; } = true;
    [Required, MaxLength(100)]
    public string Region { get; set; } = "Ampara";
    [System.Text.Json.Serialization.JsonIgnore]
    public string PasswordHash { get; set; } = "";
}

public class Reservation
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int QuoteId { get; set; }
    public string Supplier { get; set; } = "";
    public int Quantity { get; set; }
}
