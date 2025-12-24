# language: pt-BR
Funcionalidade: Gerenciamento de Execuções
  Como um técnico ou administrador
  Eu quero gerenciar execuções de serviços
  Para controlar a execução dos reparos

  Cenário: Admin pode listar execuções com paginação
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo as execuções com paginação
    Então a resposta deve ter status code 200

  Cenário: Técnico pode listar execuções
    Dado que eu sou um usuário autenticado com role "Technician"
    Quando eu listo as execuções com paginação
    Então a resposta deve ter status code 200

  Cenário: Cliente não pode listar execuções
    Dado que eu sou um usuário autenticado com role "Client"
    Quando eu listo as execuções com paginação
    Então a resposta deve ter status code 403

  Cenário: Usuário não autenticado não pode listar execuções
    Dado que eu não estou autenticado
    Quando eu tento listar todas as execuções
    Então a resposta deve ter status code 401

  Cenário: Admin pode criar uma nova execução
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu crio uma execução com os seguintes dados:
      | OrderId                              | ClientName | VehicleDescription |
      | 22222222-2222-2222-2222-222222222222 | Maria Lima | Civic 2021 Preto   |
    Então a resposta deve ter status code 201

  Cenário: Buscar execução por ID inexistente retorna 404
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu busco uma execução com ID "99999999-9999-9999-9999-999999999999"
    Então a resposta deve ter status code 404

  Cenário: Admin pode filtrar execuções por status
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo as execuções com status "InQueue"
    Então a resposta deve ter status code 200

  Cenário: Técnico pode filtrar execuções por status
    Dado que eu sou um usuário autenticado com role "Technician"
    Quando eu listo as execuções com status "Completed"
    Então a resposta deve ter status code 200

