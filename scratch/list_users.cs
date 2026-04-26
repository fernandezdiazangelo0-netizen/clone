using System;
using Npgsql;

var connectionString = "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.wutaaabbrffkhoxrqecg;Password=clondemitienda123;SSL Mode=Require;Trust Server Certificate=true;";

try {
    using var conn = new NpgsqlConnection(connectionString);
    conn.Open();
    using var cmd = new NpgsqlCommand("SELECT email FROM usuario", conn);
    using var reader = cmd.ExecuteReader();
    Console.WriteLine("Usuarios en DB:");
    while (reader.Read()) {
        Console.WriteLine("- " + reader.GetString(0));
    }
} catch (Exception ex) {
    Console.WriteLine("Error: " + ex.Message);
}
