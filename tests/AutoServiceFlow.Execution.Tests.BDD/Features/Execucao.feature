# language: pt-BR
Funcionalidade: Gerenciamento de Execuções
  Como um técnico ou administrador
  Eu quero gerenciar a execução das ordens de serviço
  Para controlar o progresso dos reparos

  Contexto:
    Dado que eu sou um usuário autenticado com role "Technician"

  Cenário: Criar uma nova execução
    Dado que existe um técnico disponível
    E que existe uma estação de trabalho disponível
    Quando eu crio uma nova execução para a ordem "ORD-001"
    Então a resposta deve ter status code 201
    E a execução deve ser criada com status "Queued"
    E um evento "ExecutionStarted" deve ser publicado

  Cenário: Listar todas as execuções
    Dado que existem execuções cadastradas
    Quando eu listo todas as execuções
    Então a resposta deve ter status code 200
    E a lista de execuções não deve estar vazia

  Cenário: Buscar execução por ID
    Dado que existe uma execução cadastrada
    Quando eu busco a execução pelo seu ID
    Então a resposta deve ter status code 200
    E os dados da execução devem ser retornados

  Cenário: Atualizar progresso da execução
    Dado que existe uma execução em andamento
    Quando eu atualizo o progresso para 50%
    Então a resposta deve ter status code 200
    E a execução deve ter progresso de 50%

  Cenário: Concluir uma execução
    Dado que existe uma execução em andamento com 100% de progresso
    Quando eu concluo a execução
    Então a resposta deve ter status code 200
    E a execução deve ter status "Completed"
    E um evento "ExecutionCompleted" deve ser publicado

  Cenário: Atribuir técnico a uma execução
    Dado que existe uma execução na fila
    E que existe um técnico disponível
    Quando eu atribuo o técnico à execução
    Então a resposta deve ter status code 200
    E a execução deve ter o técnico atribuído

