namespace dbProject2._0
{
    public static class Session
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; } // "Admin" or "Employee"

        public static bool IsAdmin()
        {
            return Role == "Admin";
        }

        public static bool IsEmployee()
        {
            return Role == "Employee";
        }

        public static void Clear()
        {
            UserId = 0;
            Username = null;
            Role = null;
        }
    }
}
