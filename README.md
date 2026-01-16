# 📚 BookManager API

API de gerenciamento de biblioteca construída com **Arquitetura Hexagonal** e **Domain-Driven Design (DDD)** em **.NET 8**.

## 🏗️ Arquitetura

Este projeto implementa a **Arquitetura Hexagonal (Ports & Adapters)** combinada com **DDD**, preparado para ser o primeiro de três microsserviços que se comunicarão no futuro.

```
┌─────────────────────────────────────────────────────────┐
│                    EXTERNAL WORLD                       │
│            (HTTP, gRPC, Message Queues)                 │
└───────────────────────┬─────────────────────────────────┘
                        │
        ┌───────────────▼───────────────┐
        │      ADAPTERS (Inbound)       │
        │   API Controllers             │
        └───────────────┬───────────────┘
                        │
        ┌───────────────▼───────────────┐
        │          APPLICATION          │
        │    Use Cases / Handlers       │
        └───────┬───────────────┬───────┘
                │               │
    ┌───────────▼───────┐ ┌─────▼─────────┐
    │       PORTS       │ │    DOMAIN     │
    │   (Interfaces)    │ │  (Entities,   │
    │                   │ │   VOs, Rules) │
    └───────────┬───────┘ └───────────────┘
                │         
    ┌───────────▼───────┐
    │ ADAPTERS (Outbound)│
    │ PostgreSQL, etc.   │
    └────────────────────┘
```

## 📁 Estrutura do Projeto

```
BookManager/
├── src/
│   ├── BookManager.Domain/           # Core - Entidades, VOs, Regras de Negócio
│   ├── BookManager.Ports/            # Interfaces (Repositories, Services)
│   ├── BookManager.Application/      # Use Cases / Handlers
│   ├── BookManager.Adapters.Persistence/  # Implementação EF Core
│   ├── BookManager.Adapters.Messaging/    # Implementação Mensageria
│   └── BookManager.API/              # Entry Point HTTP
│
└── tests/
    ├── BookManager.Domain.Tests/     # Testes do Domínio
    ├── BookManager.Application.Tests/
    └── BookManager.Architecture.Tests/
```

## 🎯 Funcionalidades

### Usuário (Member)
- ✅ Registrar-se no sistema
- ✅ Fazer login
- ✅ Alugar livros (máx. 3 simultâneos)
- ✅ Devolver livros
- ✅ Solicitar extensão de prazo

### Gestor (Librarian)
- ✅ Registrar novos livros
- ✅ Atualizar quantidade de cópias
- ✅ Remover livros do catálogo
- ✅ Aprovar/rejeitar extensões

## 📋 Regras de Negócio Implementadas

| Regra | Descrição |
|-------|-----------|
| RN01 | Máximo de 3 aluguéis simultâneos por membro |
| RN02 | Prazo padrão de aluguel: 14 dias |
| RN03 | Apenas 1 extensão permitida por aluguel |
| RN04 | Extensão adiciona 7 dias ao prazo |
| RN05 | Não é possível estender aluguel vencido |
| RN06 | Livro só pode ser removido sem aluguéis ativos |
| RN07 | Validação de ISBN-10 e ISBN-13 |

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK

### Executando os Testes

```bash
# Restaurar dependências
dotnet restore

# Executar testes do domínio
dotnet run --project tests/BookManager.Domain.Tests/BookManager.Domain.Tests.csproj
```

### Compilando o Projeto

```bash
# Compilar toda a solution
dotnet build
```

## 🧪 Testes

O projeto inclui **32 testes** cobrindo:
- ✅ Value Objects (ISBN, Email, Title)
- ✅ Book Aggregate (criação, reserva, remoção)
- ✅ Rental Aggregate (aluguel, devolução, extensão)

```
▶ Value Objects Tests
  ✓ Deve criar ISBN-13 válido
  ✓ Deve criar ISBN-10 válido
  ✓ Deve criar email válido
  ...

▶ Book Aggregate Tests
  ✓ Deve criar livro com dados válidos
  ✓ Não deve remover livro com aluguéis ativos
  ...

▶ Rental Aggregate Tests
  ✓ Deve criar aluguel com dados válidos
  ✓ Não deve criar aluguel excedendo limite
  ...

✓ Todos os 32 testes passaram!
```

## 🔌 Preparado para Integração

O projeto já inclui **Integration Events** para comunicação com outros serviços:

```csharp
// Eventos publicados para outros serviços consumirem
BookAvailabilityChangedIntegrationEvent
BookRentedIntegrationEvent
BookReturnedIntegrationEvent
```

## 📚 Tecnologias

- **.NET 8** - Framework
- **DDD** - Domain-Driven Design
- **Hexagonal Architecture** - Ports & Adapters
- **CQRS** - Command Query Responsibility Segregation (simplificado)
- **Result Pattern** - Tratamento de erros sem exceções

## 🛣️ Roadmap

- [x] Domain Layer (Entidades, VOs, Regras)
- [x] Ports Layer (Interfaces)
- [x] Application Layer (Use Cases)
- [x] Testes do Domínio
- [ ] Adapters - Persistência (EF Core + PostgreSQL)
- [ ] Adapters - Mensageria (RabbitMQ)
- [ ] API Controllers
- [ ] Autenticação JWT
- [ ] Docker Compose

## 📝 Licença

Este projeto foi criado para fins educacionais.

---

Desenvolvido com 💜 usando Arquitetura Hexagonal + DDD
