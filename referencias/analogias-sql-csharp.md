# Analogias SQL Server ↔ C#

## Estruturas de dados
| SQL Server | C# |
|------------|-----|
| Tabela | `List<T>` / `IEnumerable<T>` |
| Linha (registro) | Objeto (instância de classe) |
| Coluna | Propriedade (`{ get; set; }`) |
| Tipo INT | `int` |
| Tipo VARCHAR | `string` |
| Tipo DECIMAL/MONEY | `decimal` |
| Tipo BIT | `bool` |
| Tipo DATETIME | `DateTime` |
| NULL | `null` / tipo nullable (`int?`) |

## Lógica e controle
| SQL | C# |
|-----|-----|
| `CASE WHEN ... THEN ... END` | `if/else` ou switch expression |
| `WHILE` | `while` / `for` |
| `CURSOR FOR SELECT` | `foreach` |
| Parâmetro de procedure | Parâmetro de método |
| Stored Procedure | Método / função |
| `RETURN` | `return` |

## LINQ ↔ T-SQL
```csharp
// SELECT nome FROM produtos WHERE ativo = 1 ORDER BY preco DESC
produtos
    .Where(p => p.Ativo)
    .OrderByDescending(p => p.Preco)
    .Select(p => p.Nome);

// SELECT COUNT(*), SUM(preco) FROM produtos GROUP BY categoria
produtos
    .GroupBy(p => p.Categoria)
    .Select(g => new { g.Key, Qtd = g.Count(), Total = g.Sum(p => p.Preco) });

// SELECT TOP 1 FROM produtos ORDER BY preco DESC
produtos.MaxBy(p => p.Preco);

// SELECT * FROM produtos WHERE preco BETWEEN 10 AND 100
produtos.Where(p => p.Preco >= 10 && p.Preco <= 100);
```

## Dapper — Padrões de uso
```csharp
// Query → retorna lista
var lista = await conn.QueryAsync<MinhaClasse>("SELECT ...", parametros);

// QueryFirstOrDefault → retorna um ou null (como TOP 1)
var item = await conn.QueryFirstOrDefaultAsync<MinhaClasse>("SELECT ...", new { Id = 1 });

// Execute → INSERT, UPDATE, DELETE (retorna linhas afetadas)
int rows = await conn.ExecuteAsync("UPDATE ...", parametros);

// ExecuteScalar → retorna um valor único
int total = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ...");

// Stored Procedure
var result = await conn.QueryAsync<T>("nome_da_procedure", params,
    commandType: CommandType.StoredProcedure);
```
