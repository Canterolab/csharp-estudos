// ============================================================
// Módulo 03: LINQ — Language Integrated Query
// ============================================================
// LINQ é praticamente SQL dentro do C#!
//
// SQL                          | LINQ
// -----------------------------|-------------------------------
// SELECT nome FROM produtos    | produtos.Select(p => p.Nome)
// WHERE preco > 100            | .Where(p => p.Preco > 100)
// ORDER BY preco DESC          | .OrderByDescending(p => p.Preco)
// GROUP BY categoria           | .GroupBy(p => p.Categoria)
// TOP 5                        | .Take(5)
// COUNT(*)                     | .Count()
// SUM(preco)                   | .Sum(p => p.Preco)
// AVG(preco)                   | .Average(p => p.Preco)
// ============================================================

using System.Linq;

var produtos = new List<Produto>
{
    new(1, "Camiseta", 59.90m)  { Estoque = 100, Ativo = true },
    new(2, "Calça",    149.90m) { Estoque = 50,  Ativo = true },
    new(3, "Tênis",    299.90m) { Estoque = 0,   Ativo = true },
    new(4, "Boné",     39.90m)  { Estoque = 200, Ativo = false },
    new(5, "Jaqueta",  499.90m) { Estoque = 30,  Ativo = true },
};

// WHERE + ORDER BY
var ativosComEstoque = produtos
    .Where(p => p.Ativo && p.TemEstoque())
    .OrderByDescending(p => p.Preco)
    .ToList();

// SELECT (projeção)
var resumo = produtos.Select(p => new { p.Nome, p.Preco }).ToList();

// Agregações
decimal totalEstoque = produtos.Sum(p => p.Preco * p.Estoque);
decimal precoMedio   = produtos.Average(p => p.Preco);
var     maisCaro     = produtos.MaxBy(p => p.Preco);

Console.WriteLine($"Total em estoque: R$ {totalEstoque:N2}");
Console.WriteLine($"Preço médio: R$ {precoMedio:N2}");
Console.WriteLine($"Produto mais caro: {maisCaro?.Nome}");

// GROUP BY
var porFaixaPreco = produtos
    .GroupBy(p => p.Preco < 100 ? "Econômico" : p.Preco < 300 ? "Médio" : "Premium")
    .Select(g => new { Faixa = g.Key, Quantidade = g.Count(), Total = g.Sum(p => p.Preco) });

foreach (var grupo in porFaixaPreco)
    Console.WriteLine($"{grupo.Faixa}: {grupo.Quantidade} produtos, R$ {grupo.Total:N2}");
