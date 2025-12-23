# language: pt-BR
Funcionalidade: Gerenciamento da Fila de Execução
  Como um administrador
  Eu quero gerenciar a fila de execução
  Para organizar a ordem de atendimento das ordens de serviço

  Contexto:
    Dado que eu sou um usuário autenticado com role "Admin"

  Cenário: Adicionar ordem à fila
    Quando eu adiciono a ordem "ORD-QUEUE-001" à fila de execução
    Então a resposta deve ter status code 201
    E a ordem deve estar na fila

  Cenário: Listar ordens na fila
    Dado que existem ordens na fila de execução
    Quando eu listo as ordens na fila
    Então a resposta deve ter status code 200
    E a lista da fila não deve estar vazia

  Cenário: Remover ordem da fila
    Dado que existe uma ordem na fila
    Quando eu removo a ordem da fila
    Então a resposta deve ter status code 200
    E a ordem não deve mais estar na fila

  Cenário: Reordenar fila de execução
    Dado que existem múltiplas ordens na fila
    Quando eu reordeno a fila movendo a ordem para a primeira posição
    Então a resposta deve ter status code 200
    E a ordem deve estar na primeira posição

  Cenário: Processar próxima ordem da fila
    Dado que existem ordens na fila de execução
    E que existe um técnico disponível
    E que existe uma estação de trabalho disponível
    Quando eu processo a próxima ordem da fila
    Então a resposta deve ter status code 200
    E uma nova execução deve ser criada

