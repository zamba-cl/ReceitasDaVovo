# Receitas da vovó

Sistema web para exibição de receitas presentes no livro de receitas da vovó Edina, desenvolvido em ASP.NET Web Forms.

## Sobre o projeto

Este projeto consiste em um sistema de exibição de receitas culinárias desenvolvido em ASP.NET, com o objetivo de armazenar, ordenar e filtrar as receitas presentes no livro de receitas da minha avó Edina. O projeto foi desenvolvido com foco em aprendizado prático de ASP.NET Web Forms, C# e SQL Server e como uma forma de eternizar um item afetivo. Para esse projeto, a estilização dos detalhes das receitas foi feita para simular o livro original contando com um fundo que simula um caderno e uma fonte criada exclusivamente para esse sistema que se assemelha bastante com a letra da vovó Edina.

## Funcionalidades

- Visualizar todas as receitas em ordem alfabética.
- Visualizar os ingredientes e modo de preparo de cada receita individualmente.
- Filtrar as receitas pela categoria (doce ou salgado).  

## Tecnologias utilizadas

- ASP.NET Web Forms
- C#
- SQL Server
- Bootstrap
- HTML, CSS e JavaScript

## Como executar o projeto

1. Clone o repositório;
2. Abra o projeto no Visual Studio;
3. Para criar o banco:
    - Criar nova base de dados no SQL Server Management Studio 22 chamada `DbReceitasDaVovo`;
    - Rodar o script `BancoCompleto.sql`.
4. Configure a string de conexão no `Web.config`;
5. Defina o arquivo `FrmInicio.aspx` dentro da pasta Interface como página inicial
6. Execute o projeto com IIS Express.


## Autora

Carol Zambanini
