# 💻 C# — Estudos e Prática

Repositório de estudos progressivos em C#, do zero à integração com SQL Server.
Contexto: automação de processos e ferramentas internas para o ambiente Linx/varejo.

## 🗺️ Trilhas

| Pasta | Conteúdo | Nível |
|-------|----------|-------|
| `01-fundamentos` | Tipos, variáveis, condicionais, loops, métodos | 🟢 Iniciante |
| `02-orientacao-objetos` | Classes, herança, interfaces, polimorfismo | 🟡 Intermediário |
| `03-avancado-linq` | LINQ, async/await, generics, delegates, JSON | 🔴 Avançado |
| `04-integracao-sqlserver` | ADO.NET, Dapper, Entity Framework | 🔴 Avançado |
| `05-desafios-linx` | Exercícios baseados em cenários reais de varejo | 🔴 Real World |
| `referencias` | Cheat sheets, analogias SQL ↔ C# | 📚 Referência |

## 🧠 Analogia SQL → C# (seu ponto forte)

| SQL Server | C# |
|------------|-----|
| Tabela | `List<T>` ou `IEnumerable<T>` |
| Linha | Objeto (instância de classe) |
| Coluna | Propriedade da classe |
| SELECT com WHERE | `lista.Where(x => condição)` |
| GROUP BY | `lista.GroupBy(x => x.Campo)` |
| Stored Procedure | Método / Função |
| Tipo de dado (INT, VARCHAR) | `int`, `string`, `decimal` |

## 🛠️ Pré-requisitos

- .NET SDK 8.0+
- Visual Studio 2022 ou VS Code + extensão C#
- SQL Server (para os módulos de integração)
