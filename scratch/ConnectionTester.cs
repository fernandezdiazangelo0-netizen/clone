using System;
using Npgsql;

namespace ConnectionTester
{
    class Program
    {
        static void Main(string[] args)
        {
            var connString = "Host=aws-0-us-west-1.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.wutaaabbrffkhoxrqecg;Password=clondemitienda123;Pooling=true;";
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    Console.WriteLine("Connection successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Connection failed: " + ex.Message);
            }
        }
    }
}
