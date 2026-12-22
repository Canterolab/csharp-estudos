// ============================================================
// Módulo 01: Condicionais e Loops
// ============================================================
// Analogia: if/else → CASE WHEN no SQL
//           foreach  → cursor (mas muito mais simples)
// ============================================================

// if / else if / else
decimal totalVenda = 1500m;
string categoria;

if (totalVenda >= 5000)
    categoria = "VIP";
else if (totalVenda >= 1000)
    categoria = "Ouro";
else if (totalVenda >= 300)
    categoria = "Prata";
else
    categoria = "Bronze";

Console.WriteLine($"Categoria: {categoria}");

// switch expression (moderno)
string descricaoStatus = status switch
{
    "A" => "Ativo",
    "I" => "Inativo",
    "B" => "Bloqueado",
    _   => "Desconhecido"
};

// for — quando você sabe quantas vezes vai iterar
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Iteração {i}");
}

// foreach — para percorrer coleções (análogo ao cursor)
var produtos = new[] { "Camisa", "Calça", "Tênis" };

foreach (var produto in produtos)
{
    Console.WriteLine($"Produto: {produto}");
}

// while — repete enquanto condição for verdadeira
int tentativas = 0;
while (tentativas < 3)
{
    Console.WriteLine($"Tentativa {tentativas + 1}");
    tentativas++;
}
