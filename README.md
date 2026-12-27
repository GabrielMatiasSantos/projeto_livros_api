Um exercício em criação de API, com autenticação via JSON Web Token (C# Asp.Net Web API), sendo testes realizados pelo Swagger.

O projeto simula um sistema de registro de livros, onde apenas usuários autenticados (administradores) podem gerenciar os cadastros.



Outros detalhes:

    .Banco de dados SQL

    .Criação e contato com o banco de dados feitos com Entity Framework Core

    .Mapeamento do banco de dados feito com a interface IEntityTypeConfiguration

    .Armazenamento da senha feitas com Salt e Hash (SHA-256)
  
    .Algoritmo de assinatura usado em JSON Web Token: HMAC-SHA512

    .Criação de arquivos de log contendo mensagens de erros
