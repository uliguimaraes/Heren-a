# Heren-a: Herança e Polimorfismo em C#

> Um exercício de modelagem com pessoas físicas, pessoas jurídicas e abertura de conta usando herança.

## Visão geral

O **Heren-a** é um projeto de console em C# voltado para conceitos de **herança**. A classe `Pessoa` concentra atributos comuns, enquanto `PessoaFisica` e `PessoaJuridica` especializam o modelo com CPF e CNPJ. A classe `Conta` recebe uma pessoa e simula a abertura de uma conta, demonstrando como um método pode trabalhar com a classe base.[1]

| Classe | Função |
|---|---|
| `Pessoa` | Guarda dados comuns, como nome e endereço. |
| `PessoaFisica` | Estende `Pessoa` com CPF. |
| `PessoaJuridica` | Estende `Pessoa` com CNPJ. |
| `Conta` | Simula a abertura de conta para qualquer pessoa. |
| `Program` | Cria exemplos e executa o fluxo. |

## Conceito central

O projeto mostra que objetos diferentes podem ser tratados por uma mesma referência base. Assim, tanto uma pessoa física quanto uma pessoa jurídica podem ser enviadas para `AbrirConta(Pessoa pessoa)`.

## Como executar

```bash
git clone https://github.com/uliguimaraes/Heren-a.git
cd Heren-a
dotnet run
```

## Próximos passos

O sistema pode evoluir com encapsulamento, propriedades, validação de CPF/CNPJ, tipos de conta, saldo inicial e métodos de depósito e saque.

## Referências

[1]: https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/inheritance "Inheritance in C#"
