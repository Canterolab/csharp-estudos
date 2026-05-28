// ============================================================
// Módulo 04: Dapper — Integração C# com SQL Server
// ============================================================
// Dapper é um micro-ORM: você escreve o SQL, ele mapeia o resultado
// para objetos C# automaticamente.
//
// Instalar via NuGet:
//   dotnet add package Dapper
//   dotnet add package Microsoft.Data.SqlClient
// ============================================================

using Dapper;
using Microsoft.Data.SqlClient;

string connectionString = 
    "Server=localhost;Database=LinxDB;Integrated Security=true;TrustServerCertificate=true;";

// Modelo que mapeia o resultado da query
public class PedidoResumo
{
    public int      PedidoId     { get; set; }
    public DateTime DataPedido   { get; set; }
    public string   NomeCliente  { get; set; } = "";
    public decimal  Total        { get; set; }
}

// Consulta simples
using var conn = new SqlConnection(connectionString);

var pedidos = await conn.QueryAsync<PedidoResumo>(@"
    SELECT 
        p.PedidoId,
        p.DataPedido,
        c.Nome     AS NomeCliente,
        p.Total
    FROM Pedidos p
    INNER JOIN Clientes c ON c.ClienteId = p.ClienteId
    WHERE p.DataPedido >= @DataInicio
    ORDER BY p.DataPedido DESC
", new { DataInicio = DateTime.Today.AddDays(-30) });

foreach (var pedido in pedidos)
    Console.WriteLine($"#{pedido.PedidoId} | {pedido.NomeCliente} | R$ {pedido.Total:N2}");

// Chamada de Stored Procedure
var resultado = await conn.QueryAsync<PedidoResumo>(
    "sp_RelatorioVendasPorPeriodo",
    new { DataInicio = "2024-01-01", DataFim = "2024-12-31" },
    commandType: System.Data.CommandType.StoredProcedure
);

// ExecuteScalar — retorna um único valor
int totalPedidos = await conn.ExecuteScalarAsync<int>(
    "SELECT COUNT(*) FROM Pedidos WHERE CAST(DataPedido AS DATE) = CAST(GETDATE() AS DATE)"
);
Console.WriteLine($"Pedidos hoje: {totalPedidos}");
