// ============================================================
// Módulo 01: Tipos e Variáveis em C#
// ============================================================
// Analogia: tipos em C# = tipos de dado em SQL Server
//   int     → INT
//   string  → VARCHAR / NVARCHAR
//   decimal → DECIMAL / MONEY
//   bool    → BIT
//   DateTime → DATETIME
// ============================================================

// Tipos numéricos
int    quantidade   = 10;
decimal preco       = 49.90m;   // 'm' para literal decimal
double  taxa        = 0.05;
long    codigoBarra = 7891234567890;

// Texto
string  nomeProduto = "Camiseta Polo";
char    status      = 'A';  // único caractere

// Booleano
bool    ativo       = true;
bool    cancelado   = false;

// Data e hora
DateTime dataVenda  = DateTime.Now;
DateTime dataFutura = new DateTime(2025, 12, 31);

// Interpolação de string (equivalente ao CONCAT no SQL)
Console.WriteLine($"Produto: {nomeProduto} | Preço: {preco:C2} | Ativo: {ativo}");

// Nullable — equivalente a NULL no SQL
int?    clienteId   = null;
string? observacao  = null;

if (clienteId.HasValue)
    Console.WriteLine($"Cliente: {clienteId.Value}");
else
    Console.WriteLine("Sem cliente vinculado");
