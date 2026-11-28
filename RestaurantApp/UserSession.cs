namespace RestaurantApp
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static bool HasAccess(string requiredRole) => Role == requiredRole;
        public static bool CanManageDishes() => Role == "Администратор";
        public static bool CanViewKitchen() => Role == "Повар" || Role == "Администратор" || Role == "Менеджер";
        public static bool CanManageOrders() => Role == "Официант" || Role == "Администратор" || Role == "Менеджер";
    }
}