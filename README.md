# C#: estudos e prática

Estudos de C# para quem vem do SQL Server: dos fundamentos ao acesso a banco com Dapper, com exemplos de varejo e comparações com T-SQL.

## Conteúdo

| Pasta | O que tem |
| :--- | :--- |
| [01-fundamentos](01-fundamentos) | Tipos, variáveis, condicionais e loops |
| [02-orientacao-objetos](02-orientacao-objetos) | Classes, propriedades, construtor e métodos |
| [03-avancado-linq](03-avancado-linq) | LINQ: filtro, projeção, agregação e agrupamento |
| [04-integracao-sqlserver](04-integracao-sqlserver) | Dapper: consultas, stored procedures e `ExecuteScalar` |
| [05-desafios-linx](05-desafios-linx) | Desafio de relatório de vendas por produto (em aberto) |
| [referencias](referencias) | Analogias entre SQL e C# |

Estudos em pausa: meu foco agora é IA e dados.

**Temas para a retomada:** herança e interfaces, async/await, generics, ADO.NET e Entity Framework.

## De SQL para C#

| SQL Server | C# |
| :--- | :--- |
| Tabela | `List<T>` ou `IEnumerable<T>` |
| Linha | Objeto (instância de classe) |
| Coluna | Propriedade da classe |
| `SELECT` com `WHERE` | `lista.Where(x => condicao)` |
| `GROUP BY` | `lista.GroupBy(x => x.Campo)` |
| Stored procedure | Método |
| `INT`, `VARCHAR`, `DECIMAL` | `int`, `string`, `decimal` |

## Pré-requisitos

- .NET SDK 8.0 ou superior
- Visual Studio 2022, ou VS Code com a extensão C#
- SQL Server, para o módulo de integração

Os arquivos `.cs` são exemplos avulsos de estudo, não um projeto pronto para compilar.

---

Alef Cantero · [canterolab.com.br](https://canterolab.com.br) · [Perfil no GitHub](https://github.com/Canterolab)
