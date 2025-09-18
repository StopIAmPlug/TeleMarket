namespace TeleMarket.Core.Enums
{
    public enum UserRole
    {
        User,
        Seller,
        Moderator,
        Administrator
    }

    public enum ShopStatus
    {
        Pending,
        Approved,
        Rejected,
        Suspended
    }

    public enum OrderStatus
    {
        AwaitingPayment,
        Paid,
        Shipping,
        Completed,
        Disputed
    }
}