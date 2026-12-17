namespace GroomEase.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Groomer = "Groomer";
    public const string Customer = "Customer";
    public static readonly string[] All = { Admin, Groomer, Customer };
}

public static class Statuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public static readonly string[] All = { Pending, Confirmed, Completed, Cancelled };
}
