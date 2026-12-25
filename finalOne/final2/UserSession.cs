<<<<<<< HEAD
namespace test1
{
    public static class UserSession
    {
        public static int UserID { get; set; } = 0;
        public static string Username { get; set; } = "Guest";
        public static string FullName { get; set; } = "Guest User";
        public static string Role { get; set; } = "Staff"; // 'Admin', 'Staff'

        public static bool IsAdmin => Role == "Admin";
        public static bool IsStaff => Role == "Staff" || Role == "Staff/Cashier" || Role == "Admin";

        public static void Clear()
        {
            UserID = 0;
            Username = "Guest";
            FullName = "Guest User";
            Role = "Staff";
        }
    }
}
=======
namespace test1
{
    public static class UserSession
    {
        public static int UserID { get; set; } = 0;
        public static string Username { get; set; } = "Guest";
        public static string FullName { get; set; } = "Guest User";
        public static string Role { get; set; } = "Staff"; // 'Admin', 'Staff'

        public static bool IsAdmin => Role == "Admin";
        public static bool IsStaff => Role == "Staff" || Role == "Staff/Cashier" || Role == "Admin";

        public static void Clear()
        {
            UserID = 0;
            Username = "Guest";
            FullName = "Guest User";
            Role = "Staff";
        }
    }
}
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76
