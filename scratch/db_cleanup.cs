using System;
using Npgsql;

var connectionString = "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.wutaaabbrffkhoxrqecg;Password=clondemitienda123;SSL Mode=Require;Trust Server Certificate=true;";

try {
    using var conn = new NpgsqlConnection(connectionString);
    conn.Open();
    using var cmd = new NpgsqlCommand("DELETE FROM usuario WHERE email = 'admin@luxuryco.com'; DELETE FROM usuario WHERE email = 'tu@correo.com';", conn);
    int rows = cmd.ExecuteNonQuery();
    Console.WriteLine($"Limpieza completada. Filas eliminadas: {rows}");
} catch (Exception ex) {
    Console.WriteLine("Error: " + ex.Message);
}
