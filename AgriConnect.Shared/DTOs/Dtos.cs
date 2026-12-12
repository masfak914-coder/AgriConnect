namespace AgriConnect.Shared;
public record Credentials(string Email,string Password);
public record Registration(string Name,string Email,string Password,string Role,string Region = "Ampara");
public record Actor(string Email,string Role);
public record Selection(int QuoteId);
public record Delivery(string Status);
public record AccountStatus(bool Active);
public record Review(bool Approved,string Notes);
public record ErrorMessage(string Error);

public record OfficerAssignment(string Email);
public record RegionChange(string Region);

public record PaymentSelection(int RequestId, string PaymentMethod);
