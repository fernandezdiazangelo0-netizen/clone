using System;
using Npgsql;

var connectionString = "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.wutaaabbrffkhoxrqecg;Password=clondemitienda123;SSL Mode=Require;Trust Server Certificate=true;";

try {
    using var conn = new NpgsqlConnection(connectionString);
    conn.Open();
    
    // 1. Obtener el ID del rol ADMIN
    using var cmdRol = new NpgsqlCommand("SELECT id_rol FROM rol WHERE nombre_rol = 'ADMIN' LIMIT 1", conn);
    var idRol = cmdRol.ExecuteScalar();
    
    if (idRol != null) {
        // 2. Asignar el rol al usuario (corrigiendo el email a fernandezdiazangelo0@gmail.com)
        using var cmdUpdate = new NpgsqlCommand("UPDATE usuario SET id_rol = @idRol WHERE email = 'fernandezdiazangelo0@gmail.com'", conn);
        cmdUpdate.Parameters.AddWithValue("idRol", idRol);
        int rows = cmdUpdate.ExecuteNonQuery();
        Console.WriteLine($"Permisos de ADMIN asignados a fernandezdiazangelo0@gmail.com. Filas afectadas: {rows}");
    } else {
        Console.WriteLine("Error: No se encontró el rol ADMIN en la tabla de roles.");
    }
} catch (Exception ex) {
    Console.WriteLine("Error: " + ex.Message);
}
