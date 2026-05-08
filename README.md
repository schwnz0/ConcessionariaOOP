# 🚗 Juninho Motors - Sistema de Gestão de Concessionária

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

O **Juninho Motors** é uma aplicação de console robusta e intuitiva desenvolvida em C# para o gerenciamento de estoque de uma concessionária. O sistema utiliza conceitos de Programação Orientada a Objetos (POO) para organizar o fluxo de entrada, saída e consulta de veículos.

## 🚀 Funcionalidades

O sistema oferece um menu interativo com as seguintes operações:

*   **Cadastrar Veículos:** Adicione novos carros ao banco de dados interno.
*   **Listagem Completa:** Visualize todos os veículos disponíveis no pátio.
*   **Busca Inteligente:** Localize veículos específicos rapidamente.
*   **Filtros de Estado:** Separação clara entre **Carros Novos** e **Carros Usados**.
*   **Gestão de Vendas:** Marque veículos como vendidos para manter o estoque atualizado.

## 🛠️ Tecnologias Utilizadas

*   **Linguagem:** C#
*   **Framework:** .NET (Console Application)
*   **Arquitetura:** Programação Orientada a Objetos (POO)

## 📂 Estrutura do Projeto

O coração da lógica reside no namespace `ConcessionariaOOP`, onde a classe `GerenciaCarros` coordena as ações do banco de dados e as regras de negócio.

```csharp
// Exemplo do loop principal de execução
switch (opcao)
{
    case "1": gerenciador.Cadastrar(); break;
    case "2": gerenciador.ListarCarros(); break;
    // ... e demais funções
}
```
## 📝 Exemplo de Uso

Ao iniciar o programa, você será recebido pelo menu principal:
```text
##### JUNINHO MOTORS ####

 --- OPÇÕES ---
1 - Cadastrar carro
2 - Listar carros no estoque
3 - Buscar carro no estoque
...
 Escolha uma opção:
 >>>
