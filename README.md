# Constela

Constela é uma plataforma web de publicações construída durante a modernização de uma aplicação legada Java. O projeto começou como um CRUD de usuários executado por linha de comando e conectado ao MySQL. Ao longo da evolução, o legado foi transformado em uma API Spring Boot, recebeu autenticação JWT e passou a copiar os usuários para o MongoDB.

Sobre essa base foram desenvolvidos uma API em ASP.NET Core para o domínio do fórum e um frontend com Razor Pages. O resultado é uma arquitetura híbrida que demonstra modernização incremental, integração entre tecnologias e coexistência entre bancos relacionais e orientados a documentos.

## Funcionalidades

- Cadastro e autenticação de usuários;
- Proteção de senhas com BCrypt;
- Autorização stateless com JWT;
- Criação, listagem e exclusão de publicações;
- Pesquisa de publicações por título e tópico;
- Listagem das publicações do usuário autenticado;
- Curtir e descurtir publicações;
- Migração inicial de usuários do MySQL para o MongoDB;
- Execução da infraestrutura com Docker Compose.

## Arquitetura

```mermaid
flowchart LR
    U[Usuário] --> F[Frontend ASP.NET<br/>Razor Pages]
    F -->|HTTP + JWT| C[API ASP.NET Core]
    C -->|Login e cadastro| J[API Java<br/>Spring Boot]
    C -->|Posts e curtidas| SQL[(MySQL)]
    J -->|Usuários e autenticação| SQL
    J -.->|Migração na inicialização| MONGO[(MongoDB)]
```

### Frontend ASP.NET Core

O `FrontEndCSharp` contém a interface web do Constela. Ele utiliza Razor Pages e se comunica exclusivamente com a API C#.

Depois do login, o token JWT é armazenado em um cookie `HttpOnly` e enviado como Bearer Token nas operações protegidas. O frontend oferece páginas para feed, cadastro, login, criação de posts, pesquisa, detalhes, curtidas e gerenciamento das publicações do usuário.

### API ASP.NET Core

A `APICSharp` funciona como backend principal e gateway de autenticação:

- Encaminha login e cadastro para a API Java;
- Valida os tokens JWT emitidos pelo serviço Java;
- Gerencia posts e curtidas com Entity Framework Core;
- Persiste o domínio do fórum no MySQL;
- Garante que apenas o autor possa excluir sua publicação.

### API Java legada modernizada

A `APIJava` nasceu como uma aplicação CLI para CRUD de usuários no MySQL. Na versão atual, ela utiliza Spring Boot e Spring Security para disponibilizar:

- Cadastro de usuários;
- Autenticação com login e senha;
- Hash de senhas com BCrypt;
- Emissão e validação de JWT;
- Consulta, edição e exclusão de usuários;
- Integração simultânea com MySQL e MongoDB.

## Migração de MySQL para MongoDB

A migração é executada pelo componente `DataMigration`, que implementa `CommandLineRunner`. Sempre que a API Java inicia, o processo:

1. Consulta os usuários armazenados no MySQL;
2. Converte o UUID relacional para uma `String` compatível com o documento MongoDB;
3. Verifica se o login já existe na coleção `users`;
4. Salva no MongoDB apenas os usuários ainda não migrados.

Essa abordagem torna a carga idempotente por login e evita duplicações durante reinicializações.

> **Estado atual da migração:** o MySQL ainda é a fonte operacional dos usuários. Cadastro, login, consulta, alteração e exclusão continuam usando JPA/MySQL. O MongoDB recebe uma cópia na inicialização, mas ainda não existe sincronização de atualizações e exclusões. Portanto, o projeto representa uma etapa de coexistência dentro de uma migração incremental.

## Tecnologias

| Camada | Tecnologias |
| --- | --- |
| Frontend | C#, ASP.NET Core 9, Razor Pages, HTML, CSS, JavaScript e Bootstrap |
| API do fórum | C#, ASP.NET Core 9, Entity Framework Core e Swagger/OpenAPI |
| API de usuários | Java, Spring Boot, Spring Security, Spring Data JPA e Spring Data MongoDB |
| Autenticação | JWT e BCrypt |
| Bancos de dados | MySQL 8 e MongoDB 6 |
| Infraestrutura | Docker e Docker Compose |

## Estrutura do projeto

```text
.
├── APIJava/             # Usuários, autenticação e migração para MongoDB
├── APICSharp/           # Posts, curtidas e gateway para a API Java
├── FrontEndCSharp/      # Interface web com Razor Pages
├── docker-compose.yml   # MySQL, MongoDB e API Java
└── SD3 Project.sln      # Solução dos projetos .NET
```

## Fluxo de autenticação

1. O usuário envia login e senha pelo frontend;
2. O frontend chama `POST /api/Auth/login` na API C#;
3. A API C# encaminha a solicitação para `POST /auth/login` na API Java;
4. A API Java autentica o usuário no MySQL e emite um JWT;
5. O token retorna ao frontend e é armazenado em cookie;
6. O frontend envia o JWT para acessar os endpoints protegidos de posts;
7. A API C# valida emissor, audiência, assinatura e validade do token.

## Principais endpoints

### API Java — porta `8080`

| Método | Endpoint | Descrição | Acesso |
| --- | --- | --- | --- |
| `POST` | `/auth/register` | Cadastra um usuário | Público |
| `POST` | `/auth/login` | Autentica e retorna um JWT | Público |
| `GET` | `/users` | Lista usuários | Protegido |
| `GET` | `/users/{id}` | Consulta um usuário | Protegido |
| `PUT` | `/users/{id}` | Atualiza um usuário | Protegido |
| `DELETE` | `/users/{id}` | Exclui um usuário | Protegido |
| `POST` | `/api/token/username` | Extrai o usuário de um token | Protegido |

### API C# — portas `5062` e `7049`

| Método | Endpoint | Descrição |
| --- | --- | --- |
| `POST` | `/api/Auth/register` | Encaminha o cadastro para a API Java |
| `POST` | `/api/Auth/login` | Encaminha o login para a API Java |
| `GET` | `/api/Posts` | Lista publicações e curtidas |
| `GET` | `/api/Posts/{id}` | Retorna os detalhes de uma publicação |
| `POST` | `/api/Posts` | Cria uma publicação |
| `DELETE` | `/api/Posts/{id}` | Exclui uma publicação do próprio usuário |
| `GET` | `/api/Posts/user/{username}` | Lista publicações por usuário |
| `POST` | `/api/Posts/{id}/like` | Alterna a curtida do usuário |
| `GET` | `/api/Posts/search` | Pesquisa por título e tópico |

Com exceção dos endpoints de autenticação, as rotas da API C# exigem um JWT válido.

## Como executar

### Pré-requisitos

- Docker e Docker Compose;
- Java 19 ou superior;
- Maven 3.9 ou superior;
- .NET SDK 9.

### 1. Inicie os bancos de dados

O Compose atual deixa os serviços C# comentados. Para desenvolvimento local, inicie MySQL e MongoDB:

```bash
docker compose up -d mysql mongo
```

As configurações de desenvolvimento utilizam:

- MySQL em `localhost:3306`, banco `sd3`;
- MongoDB em `localhost:27017`, banco `sd3`.

### 2. Inicie a API Java

Como a API será executada fora da rede do Docker, indique `localhost` como host do MongoDB:

```bash
cd APIJava
SPRING_DATA_MONGODB_HOST=localhost mvn spring-boot:run
```

A API ficará disponível em `http://localhost:8080`.

### 3. Prepare e inicie a API C#

A API C# espera as tabelas `posts` e `likes` no MySQL. Em uma instalação nova, é necessário criar e aplicar uma migration válida do Entity Framework antes da primeira execução.

```bash
dotnet restore "SD3 Project.sln"
dotnet run --project APICSharp --launch-profile https
```

Endpoints disponíveis em:

- `http://localhost:5062`;
- `https://localhost:7049`;
- Swagger em `https://localhost:7049/swagger` no ambiente de desenvolvimento.

### 4. Inicie o frontend

Em outro terminal:

```bash
dotnet run --project FrontEndCSharp --launch-profile https
```

Acesse `https://localhost:7194`.

## Configuração

As URLs entre os serviços podem ser configuradas por variáveis de ambiente:

| Variável | Serviço | Finalidade |
| --- | --- | --- |
| `SPRING_DATASOURCE_URL` | API Java | Conexão JDBC com o MySQL |
| `SPRING_DATASOURCE_USERNAME` | API Java | Usuário do MySQL |
| `SPRING_DATASOURCE_PASSWORD` | API Java | Senha do MySQL |
| `SPRING_DATA_MONGODB_HOST` | API Java | Host do MongoDB |
| `API_JAVA_BASE_URL` | API C# | URL da API Java |
| `ConnectionStrings__DefaultConnection` | API C# | Conexão com o MySQL |
| `BACKEND_HTTP_URL` | Frontend | URL HTTP da API C# |
| `BACKEND_HTTPS_URL` | Frontend | URL HTTPS da API C# |

As credenciais, chaves JWT e certificados presentes no projeto são configurações de desenvolvimento. Em um ambiente real, devem ser substituídos e fornecidos por variáveis de ambiente ou por um gerenciador de segredos.

## Testes e build

API Java:

```bash
cd APIJava
mvn test
mvn clean package
```

Projetos .NET:

```bash
dotnet restore "SD3 Project.sln"
dotnet build "SD3 Project.sln"
```

## Próximos passos

- Tornar o MongoDB a fonte principal do domínio de usuários;
- Sincronizar criação, atualização e exclusão durante a transição;
- Adicionar controle de versão e relatório da migração;
- Criar uma migration inicial reproduzível para posts e curtidas;
- Habilitar novamente a API e o frontend C# no Docker Compose;
- Externalizar credenciais, certificados e a chave JWT;
- Ampliar a cobertura de testes das APIs e do frontend.

## Contexto acadêmico

Projeto capstone desenvolvido para a disciplina de Software Development 3, com foco em modernização de legado, persistência poliglota, APIs REST, autenticação e integração entre Java e .NET.
