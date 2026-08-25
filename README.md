<div align="center">

# AutoCheck .NET

### Motor de Vistoria Veicular

Aplicação de console para avaliação técnica de carros, motos e caminhões, com pontuação automática, classificação de aprovação e recomendações de manutenção.

![C#](https://img.shields.io/badge/C%23-13.0-512BD4?style=flat-square&logo=csharp)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![Platform](https://img.shields.io/badge/plataforma-console-2D333B?style=flat-square)
![Status](https://img.shields.io/badge/status-concluído-1F883D?style=flat-square)

</div>

## Sobre o projeto

O AutoCheck simula o processo de inspeção utilizado por concessionárias para avaliar veículos antes de uma compra, troca ou revenda. A aplicação conduz o técnico por um checklist específico para cada categoria de veículo e transforma as respostas em um parecer objetivo.

Ao final da vistoria, o sistema apresenta:

- pontuação obtida e pontuação máxima;
- percentual de aprovação;
- classificação comercial do veículo;
- itens críticos que exigem reparo imediato;
- itens de atenção que exigem revisão preventiva;
- serviços recomendados para cada pendência.

Os dados são mantidos em memória durante a execução, permitindo registrar e consultar várias vistorias na mesma sessão.

## Demonstração

[![Assistir à demonstração](https://img.shields.io/badge/assistir-demonstração-4285F4?style=for-the-badge&logo=googledrive&logoColor=white)](https://drive.google.com/file/d/1HqsNRTBphvoevkVLHlxLUdbu0cS9DITQ/view?usp=drive_link)

O vídeo apresenta o fluxo completo da aplicação, as principais decisões de orientação a objetos e a organização do código.

## Fluxo da aplicação

```text
Menu principal
    |
    +-- 1. Nova vistoria
    |      +-- Seleção do tipo de veículo
    |      +-- Cadastro dos dados
    |      +-- Preenchimento do checklist
    |      +-- Cálculo e relatório imediato
    |
    +-- 2. Relatório das vistorias
    |      +-- Consulta de todos os registros da sessão
    |
    +-- 0. Encerrar
```

## Regras de negócio

### Pontuação dos itens

| Status | Pontuação | Tratamento |
| :--- | ---: | :--- |
| `Bom` | 10 pontos | Item aprovado |
| `Regular` | 5 pontos | Revisão preventiva |
| `Ruim` | 0 pontos | Reparo ou troca obrigatória |

O percentual considera a pontuação obtida em relação ao total possível:

```text
percentual = (pontuação obtida / (quantidade de itens * 10)) * 100
```

### Classificação final

| Percentual | Classificação | Parecer corporativo |
| :--- | :--- | :--- |
| 90% a 100% | Aprovado com Excelência | Liberado para compra ou revenda imediata |
| 60% a 89,9% | Aprovado com Apontamentos | Exige desconto para cobrir os reparos |
| 0% a 59,9% | Reprovado na Vistoria | Recusado pela concessionária |

### Checklists por categoria

Todos os veículos compartilham a verificação de óleo do motor, bateria e sistema elétrico e documentação. Cada subclasse acrescenta itens próprios:

| Categoria | Atributos específicos | Itens específicos |
| :--- | :--- | :--- |
| Carro | Quantidade de portas | Estepe e macaco, triângulo e ar-condicionado |
| Moto | Cilindradas | Kit de transmissão, manetes e pezinho lateral |
| Caminhão | Eixos e capacidade de carga | Tacógrafo, freios a ar e trava/lona da caçamba |

## Arquitetura

A solução separa entrada de dados, domínio e processamento para evitar a concentração das regras no `Program.cs`.

```mermaid
classDiagram
    class ItemVistoria {
        +string Nome
        +string Status
    }

    class Veiculo {
        <<abstract>>
        +string Marca
        +string Modelo
        +int Ano
        +double Quilometragem
        +List~ItemVistoria~ VistoriaRealizada
        +AdicionarItemVistoriado(nome, status)
        +ObterChecklistObrigatorio() List~string~
    }

    class Carro {
        +int QuantidadePortas
    }

    class Moto {
        +int Cilindradas
    }

    class Caminhao {
        +int QuantidadeEixos
        +double CapacidadeCargaToneladas
    }

    class MotorVistoria {
        +CalcularPontuacao(veiculo) int
        +CalcularPercentual(veiculo) double
        +ObterClassificacao(percentual) string
        +ExibirRelatorio(veiculo, indice, total)
    }

    Veiculo "1" *-- "many" ItemVistoria
    Veiculo <|-- Carro
    Veiculo <|-- Moto
    Veiculo <|-- Caminhao
    MotorVistoria ..> Veiculo
```

### Responsabilidades

| Componente | Responsabilidade |
| :--- | :--- |
| `Models/ItemVistoria.cs` | Representar um item e garantir que seu status seja válido |
| `Models/Veiculo.cs` | Concentrar os dados comuns e o checklist base |
| `Models/Carro.cs` | Especializar veículo para automóveis |
| `Models/Moto.cs` | Especializar veículo para motocicletas |
| `Models/Caminhao.cs` | Especializar veículo para veículos pesados |
| `Services/MotorVistoria.cs` | Calcular, classificar e gerar os relatórios |
| `Program.cs` | Controlar o menu, as entradas e a navegação |

## Conceitos de C# aplicados

- classes, objetos e construtores explícitos;
- encapsulamento e composição com `List<ItemVistoria>`;
- herança entre `Veiculo` e suas três subclasses;
- polimorfismo com `virtual` e `override` nos checklists;
- tipos primitivos `string`, `int`, `double` e `bool`;
- condicionais `if/else` para pontuação e classificação;
- laços `for` e `foreach` para processar as coleções;
- validação de entradas com `TryParse`;
- conversão para `double` no cálculo percentual;
- saída formatada e codificação UTF-8 no terminal.

As buscas, os filtros e os cálculos percorrem as listas com laços tradicionais, sem LINQ.

## Estrutura de diretórios

```text
autocheck-dotnet/
├── src/
│   └── AutoCheck.ConsoleApp/
│       ├── Models/
│       │   ├── ItemVistoria.cs
│       │   ├── Veiculo.cs
│       │   ├── Carro.cs
│       │   ├── Moto.cs
│       │   └── Caminhao.cs
│       ├── Services/
│       │   └── MotorVistoria.cs
│       ├── Program.cs
│       └── AutoCheck.ConsoleApp.csproj
├── .gitignore
└── README.md
```

## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git, caso deseje clonar o repositório

Verifique o SDK instalado:

```bash
dotnet --version
```

### Instalação

```bash
git clone https://github.com/brenorebelatto/autocheck-dotnet.git
cd autocheck-dotnet
dotnet restore src/AutoCheck.ConsoleApp/AutoCheck.ConsoleApp.csproj
```

### Execução

```bash
dotnet run --project src/AutoCheck.ConsoleApp/AutoCheck.ConsoleApp.csproj
```

## Limitações atuais

- As vistorias existem somente durante a execução e não são persistidas.
- A aplicação utiliza uma interface de terminal e não expõe API ou interface gráfica.
- Os checklists são definidos no código e não possuem edição pelo usuário.

## Possíveis evoluções

- persistência das vistorias em banco de dados;
- testes automatizados para regras e limites de classificação;
- API HTTP para integração com outros sistemas;
- configuração externa dos checklists e recomendações.

## Transparência

Inteligência artificial foi utilizada como apoio na estruturação, revisão de requisitos e validação técnica. As regras de negócio, a compilação e os fluxos apresentados foram verificados antes da publicação.

## Autor

Desenvolvido por [Breno Rebelatto](https://github.com/brenorebelatto).
