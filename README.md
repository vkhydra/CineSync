# CineSync - Web API

Uma Web API em C# .NET para rastreamento de mídias (filmes, séries e animes) com arquitetura limpa (Clean Architecture).

## 🎯 Características Principais

- **Rastreamento Manual de Status**: O usuário marca manualmente o que assistiu, sem inferência automática
- **Autenticação JWT**: Segurança com tokens JWT
- **Banco de Dados SQLite**: Armazenamento leve e portátil
- **Clean Architecture**: Separação clara de camadas (Domain, Application, Infrastructure, API)
- **Validações Fluentes**: FluentValidation para regras de negócio
- **Entity Framework Core**: ORM moderno para .NET

## 🏗️ Arquitetura

```
CineSync.Domain/
├── Entities (User, Media, MediaViewingRecord)
├── ValueObjects (MediaType, ViewingStatus)
├── Exceptions (Regras de negócio)
└── Aggregates (Interfaces de repositórios)

CineSync.Application/
├── DTOs (Data Transfer Objects)
├── UseCases (Casos de uso)
├── Mappers (AutoMapper)
├── Validators (Validações)
└── Interfaces (Contratos de serviços)

CineSync.Infrastructure/
├── Persistence (DbContext, Repositórios)
├── Security (JWT, BCrypt)
└── DependencyInjection (Configuração)

CineSync.API/
├── Controllers (Endpoints HTTP)
├── Middleware (Tratamento de erros)
├── Extensions (Configuração)
└── Program.cs (Startup)
```

## 🚀 Como Executar

### Pré-requisitos
- .NET 9 SDK
- SQLite (incluído com EF Core)

### Passos

1. **Clonar o repositório**
   ```bash
   cd CineSync
   ```

2. **Restaurar dependências**
   ```bash
   dotnet restore
   ```

3. **Criar banco de dados e migrations**
   ```bash
   dotnet ef migrations add InitialCreate -p src/CineSync.Infrastructure -s src/CineSync.API
   dotnet ef database update -p src/CineSync.Infrastructure -s src/CineSync.API
   ```

4. **Executar a API**
   ```bash
   dotnet run --project src/CineSync.API
   ```

5. **Acessar Swagger UI**
   - Abrir: `http://localhost:5000/swagger`

## 📝 Endpoints Principais

### Autenticação
- `POST /auth/register` - Registrar novo usuário
- `POST /auth/login` - Fazer login e obter token JWT

### Usuários
- `GET /users/me` - Obter perfil do usuário autenticado

### Mídias
- `GET /medias` - Listar todas as mídias
- `POST /medias` - Adicionar nova mídia
- `GET /medias/{id}` - Obter detalhes de uma mídia
- `PUT /medias/{id}` - Atualizar mídia
- `DELETE /medias/{id}` - Deletar mídia

### Rastreamento de Visualização
- `GET /viewing-records` - Listar registros de visualização do usuário
- `POST /viewing-records` - Criar novo registro de visualização
- `PUT /viewing-records/{id}/status` - Atualizar status de visualização
- `DELETE /viewing-records/{id}` - Remover registro de visualização

## 🔒 Autenticação

### Fluxo de Login

1. **Registrar**: `POST /auth/register` com email, senha e nome
2. **Login**: `POST /auth/login` com email e senha
3. **Token**: Recebe JWT token com 24h de validade
4. **Usar**: Incluir `Authorization: Bearer <token>` em requisições autenticadas

## 📦 Dependências

- **Domain**: Nenhuma (apenas BCL do .NET)
- **Application**: AutoMapper, FluentValidation
- **Infrastructure**: Entity Framework Core, SQLite, BCrypt.Net-Next, System.IdentityModel.Tokens.Jwt
- **API**: ASP.NET Core, Serilog, Swagger/OpenAPI

## 🧪 Testes

Executar testes unitários:
```bash
dotnet test
```

## 🎓 Regras de Negócio Críticas

### Rastreamento Manual de Status

> **O sistema NÃO MARCA status automaticamente!**

- ✅ Usuário marca manualmente quando inicia uma série
- ✅ Usuário marca quando termina de assistir
- ✅ Usuário pode mudar status a qualquer momento
- ✅ Usuário pode remover o registro completamente
- ❌ Sistema não auto-marca por data/hora
- ❌ Sistema não sincroniza com dados externos
- ❌ Sistema não infere status por comportamento

**O usuário é DONO absoluto de seus dados de visualização**

## 📄 Licença

MIT

## 👨‍💻 Desenvolvido com Clean Architecture

Seguindo os princípios de Robert C. Martin e Eric Evans (Domain-Driven Design).
