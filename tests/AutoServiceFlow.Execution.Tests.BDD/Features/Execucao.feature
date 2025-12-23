# language: pt-BR
Funcionalidade: Gerenciamento de Execuções
  Como um técnico ou administrador
  Eu quero gerenciar execuções de serviços
  Para controlar a execução dos reparos

  Cenário: Listar execuções com paginação
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo as execuções com paginação
    Então a resposta deve ter status code 200

  Cenário: Listar técnicos com paginação
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo os técnicos com paginação
    Então a resposta deve ter status code 200

