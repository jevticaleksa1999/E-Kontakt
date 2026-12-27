namespace EKontakt.Services
{
    public static class SearchPattern
    {
        // SQL Server LIKE escape character: ~. Treat wildcard characters as literal input.
        public static string Contains(string keyword)
        {
            string value = (keyword ?? "").Trim()
                .Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[");
            return "%" + value + "%";
        }
    }
}
