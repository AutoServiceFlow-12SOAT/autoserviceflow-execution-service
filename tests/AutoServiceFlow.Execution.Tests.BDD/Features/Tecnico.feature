# language: pt-BR
Funcionalidade: Gerenciamento de Técnicos
  Como um administrador
  Eu quero gerenciar técnicos
  Para controlar a equipe de trabalho

  Contexto:
    Dado que eu sou um usuário autenticado com role "Admin"

  Cenário: Listar técnicos com paginação
    Quando eu listo os técnicos com paginação
    Então a resposta deve ter status code 200

  Cenário: Criar um novo técnico
    Quando eu crio um técnico com os seguintes dados:
      | Name           | Specialization |
      | Carlos Mecânico | Motor          |
    Então a resposta deve ter status code 201

  Cenário: Técnico comum não pode criar outros técnicos
    Dado que eu sou um usuário autenticado com role "Technician"
    Quando eu tento criar um técnico com nome "Novo Técnico"
    Então a resposta deve ter status code 403


