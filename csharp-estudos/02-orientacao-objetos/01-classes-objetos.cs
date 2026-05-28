// ============================================================
// Módulo 02: Classes e Objetos
// ============================================================
// Analogia: classe → estrutura de uma tabela (schema)
//           objeto → uma linha da tabela (um registro)
//           propriedade → coluna
//           método → stored procedure
// ============================================================

namespace LinxVarejo.Models;

public class Produto
{
    // Propriedades = colunas da tabela
    public int     ProdutoId   { get; set; }
    public string  Nome        { get; set; } = string.Empty;
    public decimal Preco       { get; set; }
    public int     Estoque     { get; set; }
    public bool    Ativo       { get; set; } = true;

    // Construtor
    public Produto(int id, string nome, decimal preco)
    {
        ProdutoId = id;
        Nome      = nome;
        Preco     = preco;
    }

    // Métodos = lógica encapsulada (como procedures)
    public bool TemEstoque() => Estoque > 0;

    public decimal CalcularPrecoComDesconto(decimal percentual)
    {
        if (percentual < 0 || percentual > 100)
            throw new ArgumentException("Percentual inválido");

        return Preco * (1 - percentual / 100);
    }

    public override string ToString() =>
        $"[{ProdutoId}] {Nome} - R$ {Preco:F2} | Estoque: {Estoque}";
}

// Usando a classe
var produto = new Produto(1, "Camiseta Polo", 89.90m);
produto.Estoque = 50;

Console.WriteLine(produto);
Console.WriteLine($"Tem estoque: {produto.TemEstoque()}");
Console.WriteLine($"Com 10% de desconto: R$ {produto.CalcularPrecoComDesconto(10):F2}");
