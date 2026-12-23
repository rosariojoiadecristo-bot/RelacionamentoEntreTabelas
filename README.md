# Entity Relationships API

Uma API REST desenvolvida com **C# e ASP.NET Core 8**, utilizando **Entity Framework Core e SQL Server**, com o objetivo de demonstrar a implementação e gestão de relacionamentos entre entidades em uma base de dados relacional.

O projeto simula um sistema de gestão de casas, endereços, quartos e moradores, aplicando diferentes tipos de relacionamentos entre tabelas: **One-to-One, One-to-Many e Many-to-Many**.

Além disso, utiliza uma arquitetura organizada em Controllers, Services e Interfaces, DTOs para transferência de dados e Docker para containerização da aplicação.

---

## Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| ASP.NET Core 8 | Desenvolvimento da API REST |
| Entity Framework Core 8 | Mapeamento objeto-relacional (ORM) |
| SQL Server 2022 | Gestão da base de dados |
| LINQ | Consultas e manipulação de dados |
| Swagger / OpenAPI | Documentação e testes da API |
| Docker | Containerização da aplicação |
| Docker Compose | Orquestração dos containers |
| Git / GitHub | Controlo de versões |

---

## Objetivo do projeto

O principal objetivo é aplicar conhecimentos de desenvolvimento Backend, com foco na modelagem de dados relacionais e na implementação de relacionamentos entre entidades utilizando Entity Framework Core.

O projeto permite compreender como diferentes entidades se relacionam, como os dados são persistidos na base de dados e como essas informações podem ser disponibilizadas através de endpoints REST.

## Relacionamentos entre entidades

Um dos principais objetivos deste projeto é demonstrar três tipos de relacionamentos:

### 1. One-to-One (Um para Um)

**Casa ↔ Endereço**

Cada casa possui um único endereço, e cada endereço está associado a uma única casa.

- Uma casa não pode possuir vários endereços.
- Um endereço não pode estar associado a várias casas.

### 2. One-to-Many (Um para Muitos)

**Casa → Quartos**

Uma casa pode possuir vários quartos, mas cada quarto pertence a apenas uma casa.

- Uma casa pode ter vários quartos.
- Cada quarto possui uma chave estrangeira que identifica a casa à qual pertence.

### 3. Many-to-Many (Muitos para Muitos)

**Casa ↔ Moradores**

Uma casa pode possuir vários moradores e um morador pode estar associado a várias casas.

- Uma casa pode ter vários moradores.
- Um morador pode estar associado a diferentes casas.
- O Entity Framework Core gere a tabela intermédia responsável por este relacionamento.

### Diagrama conceitual

```mermaid
erDiagram
    CASA ||--|| ENDERECO : possui
    CASA ||--o{ QUARTO : contem
    CASA }o--o{ MORADOR : associa

    CASA {
        int Id PK
        string Descricao
    }

    ENDERECO {
        int Id PK
        string Rua
        int Numero
        int CasaId FK
    }

    QUARTO {
        int Id PK
        string Descricao
        int CasaId FK
    }

    MORADOR {
        int Id PK
        string Nome
    }
```

---

## Funcionalidades implementadas

### Gestão de casas

- Cadastro de casas com endereço.
- Associação de vários quartos a uma casa.
- Associação de moradores existentes.
- Cadastro e associação de novos moradores.
- Listagem de todas as casas com os respetivos relacionamentos.
- Consulta de uma casa através do seu identificador.
- Atualização das informações de uma casa.
- Eliminação de casas.

### Gestão de moradores

- Listagem de moradores registados.
- Pesquisa de moradores através do nome.
- Reutilização de moradores já cadastrados em outras casas.

### Gestão de quartos

- Cadastro de vários quartos associados a uma casa.
- Listagem dos quartos pertencentes a uma casa.

### Outras funcionalidades técnicas

- Utilização de DTOs para entrada e saída de dados.
- Separação de responsabilidades através de Controllers, Services e Interfaces.
- Operações assíncronas com Entity Framework Core.
- Consultas otimizadas com `AsNoTracking()`.
- Tratamento global de exceções.
- Migrações automáticas na inicialização da aplicação.
- Containerização com Docker e Docker Compose.

---

## Estrutura do projeto

```text
RelacionamentoEntreTabelas/
│
├── RelacionamentoEntreTabelas/
│   │
│   ├── Controllers/
│   │   ├── CasasController.cs
│   │   └── MoradoresController.cs
│   │
│   ├── Data/
│   │   └── AppDbContext.cs
│   │
│   ├── Dtos/
│   │   └── CasaDtos.cs
│   │
│   ├── Interfaces/
│   │   └── ICasaInterface.cs
│   │
│   ├── Migrations/
│   │   ├── InitialCreate.cs
│   │   └── AppDbContextModelSnapshot.cs
│   │
│   ├── Models/
│   │   ├── CasaModel.cs
│   │   ├── EnderecoModel.cs
│   │   ├── QuartoModel.cs
│   │   └── MoradorModel.cs
│   │
│   ├── Services/
│   │   └── CasaService.cs
│   │
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Dockerfile
│   └── RelacionamentoEntreTabelas.csproj
│
├── docker-compose.yml
├── docker-compose.override.yml
├── .env.example
├── .dockerignore
└── README.md
```

---

## Endpoints da API

### Casas

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| POST | `/api/Casas/CriarCasa` | Criar uma casa |
| GET | `/api/Casas/ListarCasas` | Listar todas as casas |
| GET | `/api/Casas/ConsultarCasa/{id}` | Consultar casa por ID |
| PUT | `/api/Casas/AtualizarCasa/{id}` | Atualizar uma casa |
| DELETE | `/api/Casas/EliminarCasa/{id}` | Eliminar uma casa |
| GET | `/api/Casas/ListarQuartosCasa{id}` | Listar quartos de uma casa |

### Moradores

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Moradores/ListarMoradores` | Listar moradores |
| GET | `/api/Moradores/ListarMoradores?nome=João` | Pesquisar moradores por nome |

---

## Exemplos de utilização

### 1. Criar uma casa

**Método:** POST

**Endpoint:**

```http
/api/Casas/CriarCasa
```

**Corpo da requisição (JSON):**

```json
{
  "descricao": "Casa Principal",
  "endereco": {
    "rua": "Rua da Independência",
    "numero": 125
  },
  "quartos": [
    "Quarto Principal",
    "Quarto Secundário",
    "Quarto de Visitas"
  ],
  "moradorIds": [],
  "novosMoradores": [
    "João Silva",
    "Maria Fernandes"
  ]
}
```

Neste exemplo, a aplicação:

1. Cria uma nova casa.
2. Regista o respetivo endereço.
3. Cria três quartos associados à casa.
4. Regista dois novos moradores.
5. Estabelece o relacionamento entre a casa e os moradores.
6. Guarda todas as informações na base de dados.

### 2. Associar moradores existentes

Também é possível associar moradores que já estejam registados na base de dados.

```json
{
  "descricao": "Casa Secundária",
  "endereco": {
    "rua": "Avenida Principal",
    "numero": 250
  },
  "quartos": [
    "Quarto 1",
    "Quarto 2"
  ],
  "moradorIds": [
    1,
    2
  ],
  "novosMoradores": []
}
```

Neste caso, os moradores identificados pelos IDs 1 e 2 são associados à nova casa, sem criar novos registos.

### 3. Consultar uma casa

**Método:** GET

```http
/api/Casas/ConsultarCasa/1
```

A resposta disponibiliza as informações da casa, incluindo endereço, quartos e moradores associados.

### 4. Pesquisar moradores

**Método:** GET

```http
/api/Moradores/ListarMoradores?nome=João
```

Permite pesquisar moradores através de parte do nome.

---

## Estrutura das respostas

A API utiliza um modelo genérico `ServiceResponse<T>` para padronizar as respostas.

Exemplo:

```json
{
  "sucesso": true,
  "mensagem": "Casa encontrada.",
  "dados": {
    "id": 1,
    "descricao": "Casa Principal",
    "endereco": {
      "rua": "Rua da Independência",
      "numero": 125
    },
    "quartos": [
      {
        "id": 1,
        "descricao": "Quarto Principal"
      }
    ],
    "moradores": [
      {
        "id": 1,
        "nome": "João Silva"
      }
    ]
  }
}
```

---

## Documentação Swagger

A API utiliza Swagger / OpenAPI para disponibilizar uma documentação interativa dos endpoints.

Através do Swagger é possível:

- Visualizar os endpoints disponíveis.
- Consultar os parâmetros necessários.
- Enviar requisições HTTP.
- Testar operações de criação, consulta, atualização e eliminação.
- Visualizar as respostas devolvidas pela API.

**Acesso à documentação:**

```text
http://localhost:8080/swagger
```

---

## Como executar o projeto localmente

### 1. Pré-requisitos

Antes de executar o projeto, certifica-te de que tens instalado:

- .NET 8 SDK.
- SQL Server 2022 ou compatível.
- Visual Studio 2022 ou Visual Studio Code.
- Git.
- Docker Desktop (opcional, para execução em containers).

### 2. Clonar o repositório

```bash
git clone https://github.com/SEU-UTILIZADOR/RelacionamentoEntreTabelas.git
```

Entrar na pasta do projeto:

```bash
cd RelacionamentoEntreTabelas
```

### 3. Restaurar os pacotes NuGet

O projeto utiliza os seguintes pacotes:

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Design
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Swashbuckle.AspNetCore

Para restaurar as dependências:

```bash
dotnet restore
```

### 4. Configurar a conexão com SQL Server

Configura a connection string através de User Secrets ou de uma variável de ambiente.

Exemplo de connection string para uma instância local:

```text
Server=localhost;Database=RelacionamentoEntreTabelas;Trusted_Connection=True;TrustServerCertificate=True
```

Não publiques credenciais ou informações sensíveis no repositório.

### 5. Aplicar as migrações

O projeto já contém a migração inicial `InitialCreate`.

Para aplicar as migrações manualmente:

```powershell
dotnet ef database update
```

Caso sejam realizadas alterações futuras nas entidades, cria uma nova migração:

```powershell
dotnet ef migrations add NomeDaMigracao
```

**Nota:** o `Program.cs` já está configurado para aplicar automaticamente as migrações pendentes através de `Database.MigrateAsync()` quando a aplicação inicia.

### 6. Executar a aplicação

A partir da pasta que contém o ficheiro `.csproj`:

```bash
dotnet run
```

A aplicação estará disponível no endereço indicado pelo perfil de execução.

---

## Executar com Docker

O projeto também pode ser executado através de Docker, utilizando Docker Compose para gerir a API e o SQL Server.

### 1. Configurar as variáveis de ambiente

Na raiz do projeto, copia o ficheiro `.env.example` e cria um ficheiro chamado `.env`.

Exemplo:

```env
ASPNETCORE_ENVIRONMENT=Development

MSSQL_SA_PASSWORD=CHANGE_ME_STRONG_PASSWORD

ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=RelacionamentoEntreTabelas;User Id=sa;Password=CHANGE_ME_STRONG_PASSWORD;Encrypt=True;TrustServerCertificate=True;
```

Substitui `CHANGE_ME_STRONG_PASSWORD` por uma palavra-passe forte, utilizando o mesmo valor nas duas configurações.

O ficheiro `.env` não deve ser enviado para o GitHub.

### 2. Validar a configuração

No terminal PowerShell, na pasta onde está o `docker-compose.yml`, executa:

```powershell
docker compose -f docker-compose.yml config
```

Este comando verifica a configuração dos serviços e as variáveis de ambiente.

### 3. Construir e iniciar os containers

```powershell
docker compose -f docker-compose.yml up --build -d
```

Este comando constrói a imagem da API e inicia os serviços necessários.

### 4. Verificar os containers

```powershell
docker compose -f docker-compose.yml ps
```

### 5. Consultar os logs

Logs da API:

```powershell
docker compose -f docker-compose.yml logs -f relacionamentoentretabelas
```

Logs do SQL Server:

```powershell
docker compose -f docker-compose.yml logs -f sqlserver
```

### 6. Aceder à documentação Swagger

Depois de os containers iniciarem corretamente, acede:

```text
http://localhost:8080/swagger
```

O Swagger está habilitado no ambiente Development.

### 7. Parar os containers

```powershell
docker compose -f docker-compose.yml down
```

Para eliminar também o volume persistente da base de dados:

```powershell
docker compose -f docker-compose.yml down -v
```

**Atenção:** a utilização de `-v` elimina os dados armazenados no volume do SQL Server.

---

## Migrações automáticas

A aplicação está configurada para verificar e aplicar automaticamente as migrações pendentes no arranque.

Implementação no `Program.cs`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<Program>>();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    try
    {
        await dbContext.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(
            ex,
            "Falha ao aplicar migrations automaticamente no arranque."
        );

        throw;
    }
}
```

Esta implementação facilita a inicialização do ambiente Docker, permitindo que a estrutura da base de dados seja atualizada automaticamente.

---

## Conhecimentos aplicados

Durante o desenvolvimento deste projeto, foram aplicados e aprofundados conhecimentos relacionados com:

- Programação orientada a objetos com C#.
- Desenvolvimento de APIs REST com ASP.NET Core.
- Modelagem de bases de dados relacionais.
- Relacionamentos One-to-One, One-to-Many e Many-to-Many.
- Entity Framework Core e LINQ.
- Data Transfer Objects (DTOs).
- Arquitetura em camadas e separação de responsabilidades.
- Injeção de dependência.
- Operações assíncronas.
- Migrações e persistência de dados.
- Documentação de APIs com Swagger.
- Containerização com Docker e Docker Compose.

## Autor

**Rosário de Cristo**

Desenvolvedor em evolução contínua, com interesse em desenvolvimento Backend, tecnologias .NET, bases de dados relacionais e construção de soluções de software.

---

Se este projeto foi útil ou interessante, deixa uma ⭐ no repositório!