using AgriConnect.Shared;
namespace AgriConnect.Mvc.Models;

public class Dashboard
{
    public List<SupplyRequest> Requests { get; set; } = [];
    public List<Inventory> Inventory { get; set; } = [];
    public List<Crop> Crops { get; set; } = [];
    public List<Quote> Quotes { get; set; } = [];
    public List<Decision> Decisions { get; set; } = [];
    public List<Recommendation> Recommendations { get; set; } = [];
    public List<Account> Accounts { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
    public List<string> Errors { get; set; } = [];
}
