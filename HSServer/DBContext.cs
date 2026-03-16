namespace HSServer
{
    public static class DBContext
    {
        public static string GetConnectionString()
        {
            return "Data Source=localhost;Initial Catalog=HomeSettlementDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
        }
    }
}
