# language: pt-BR
Funcionalidade: Gerenciamento de Técnicos
  Como um administrador
  Eu quero gerenciar técnicos
  Para controlar a equipe de execução

  Contexto:
    Dado que eu sou um usuário autenticado com role "Admin"

  Cenário: Cadastrar um novo técnico
    Quando eu cadastro um técnico com os dados:
      | Nome           | Especialidade    | Disponivel |
      | Carlos Silva   | Mecânica Geral   | true       |
    Então a resposta deve ter status code 201
    E o técnico deve ser cadastrado com nome "Carlos Silva"

  Cenário: Listar todos os técnicos
    Dado que existem técnicos cadastrados
    Quando eu listo todos os técnicos
    Então a resposta deve ter status code 200
    E a lista de técnicos não deve estar vazia

  Cenário: Buscar técnico por ID
    Dado que existe um técnico cadastrado
    Quando eu busco o técnico pelo seu ID
    Então a resposta deve ter status code 200
    E os dados do técnico devem ser retornados

  Cenário: Atualizar disponibilidade do técnico
    Dado que existe um técnico disponível
    Quando eu atualizo a disponibilidade para indisponível
    Então a resposta deve ter status code 200
    E o técnico deve estar indisponível

  Cenário: Listar técnicos disponíveis
    Dado que existem técnicos cadastrados
    Quando eu listo os técnicos disponíveis
    Então a resposta deve ter status code 200
    E todos os técnicos retornados devem estar disponíveis

