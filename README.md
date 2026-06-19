# ☔ Controle de Índices Pluviométricos (Arrays Unidimensionais)

Este é um projeto em **C#** (Console Application) desenvolvido como parte das atividades de estudo sobre **Arrays Unidimensionais (Vetores)**. O objetivo principal do sistema é registrar e analisar o volume de chuva (precipitação) ao longo de um mês (30 dias).

---

## 📌 Funcionalidades

O sistema oferece um console interativo com as seguintes opções:

1. **Inserir chuva de um dia específico (Manualmente):**
   Permite informar o dia do mês (de 1 a 30) e o volume de chuva correspondente em milímetros (mm).
   
2. **Inserir chuva sequencialmente:**
   Permite registrar em sequência o volume de chuva para todos os 30 dias do mês de uma única vez.

3. **Exibir relatório:**
   Apresenta uma análise completa dos dados coletados, contendo:
   - Média mensal de chuva (em mm).
   - O dia com a **maior precipitação** e a quantidade registrada.
   - O dia com a **menor precipitação** (desconsiderando dias sem chuva, ou seja, maiores que 0 mm).
   - Opção para listar detalhadamente todos os dias em que a chuva ficou **acima da média mensal**.

4. **Sair:** Encerra a aplicação.

---

## ⚙️ Tecnologias Utilizadas

- **Linguagem:** C# (.NET 8.0 / ou superior)
- **Tipo de Projeto:** Console Application (Aplicativo de Console)
- **Estruturas de Dados:** Arrays Unidimensionais (vetores para armazenamento de índices pluviais)

---

## 📂 Estrutura do Projeto

O projeto possui a seguinte estrutura de arquivos simples:

```text
Arrays Unidimensionais/
├── 01- Arrays Unidimensionais.csproj   # Arquivo de configuração do projeto .NET
├── Program.cs                         # Código principal com a lógica do sistema
└── README.md                          # Documentação do projeto
```

---

## 🚀 Como Executar o Projeto

Para executar esta aplicação em sua máquina local, siga os passos abaixo:

### Pré-requisitos
Você precisará ter instalado em sua máquina:
* [SDK do .NET](https://dotnet.microsoft.com/download) (versão 6.0 ou superior recomendada).
* Um terminal (PowerShell, Command Prompt ou Terminal do VS Code).

### Passo a Passo

1. **Abra o terminal** e navegue até o diretório do projeto:
   ```bash
   cd "Arrays Unidimensionais"
   ```

2. **Execute a aplicação** usando o comando do .NET CLI:
   ```bash
   dotnet run
   ```

3. **Interaja com o console** seguindo o menu de opções numeradas exibido na tela.

---

## 📝 Exemplo de Uso

Ao executar o projeto, você verá o seguinte menu inicial:

```text
=-=-=-= Console do Sistema =-=-=-= 

1 - Inserir chuva de um dia específico
2 - Inserir chuva sequencialmente
3 - Exibir relatório
4 - Sair

Escolha o número correspondente à sua opção: 
```

Ao registrar os índices pluviais e gerar o relatório, você terá informações precisas sobre a distribuição de chuva mensal para análises estatísticas básicas!
