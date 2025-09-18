using TeleMarket.Core.Enums;

namespace TeleMarket.Core.DTOs
{
    public class UserDto
    {
        public long Id { get; set; }
        public string? Username { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public decimal Reputation { get; set; }
    }

    public class CreateShopDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Contacts { get; set; } = string.Empty;
    }
}