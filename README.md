# 🐾 PetApi

API REST de cadastro de pets desenvolvida em C# / ASP.NET Core, com persistência em banco SQLite via Entity Framework Core.

Projeto desenvolvido para fins de estudo e portfólio, demonstrando os fundamentos de:
- Arquitetura de APIs RESTful
- Operações CRUD completas
- Persistência de dados com EF Core e SQLite
- Documentação automática com OpenAPI

---

## 🛠️ Tecnologias

- **C#** (.NET 9)
- **ASP.NET Core Web API**
- **Entity Framework Core 9.0**
- **SQLite**
- **OpenAPI / Swagger**

---

## 📋 Funcionalidades

A API expõe 5 endpoints para gerenciamento de pets:

| Método | Rota          | Descrição                       |
|--------|---------------|---------------------------------|
| GET    | `/Pets`       | Lista todos os pets             |
| GET    | `/Pets/{id}`  | Busca um pet pelo ID            |
| POST   | `/Pets`       | Cadastra um novo pet            |
| PUT    | `/Pets/{id}`  | Atualiza os dados de um pet     |
| DELETE | `/Pets/{id}`  | Remove um pet                   |

### Modelo de dados (Pet)

```json
{
  "id": 1,
  "nome": "Barto",
  "especie": "Cachorro",
  "idade": 15,
  "dono": "Natalí"
}
```

---

## ▶️ Como rodar

### Pré-requisitos
- .NET 9 SDK ou superior
- Visual Studio 2022 (ou VS Code)

### Passos

1. Clone o repositório:
```bash
git clone https://github.com/natalidelgaudio/PetApi.git
cd PetApi
```

2. Restaure as dependências:
```bash
dotnet restore
```

3. Aplique as migrations (cria o banco SQLite):
```bash
dotnet ef database update
```

4. Rode o projeto:
```bash
dotnet run
```

5. Acesse a documentação OpenAPI:
```
https://localhost:7166/openapi/v1.json
```

---

## 📂 Estrutura do projeto

```
PetApi/
├── Controllers/
│   └── PetsController.cs       # Endpoints da API
├── Models/
│   ├── Pet.cs                  # Modelo de dados
│   └── PetContext.cs           # DbContext (EF Core)
├── Migrations/                 # Migrations do EF Core
├── Program.cs                  # Configuração da aplicação
├── appsettings.json            # Configurações (connection string)
└── PetApi.http                 # Arquivo de testes HTTP
```

---

## 🎯 Próximos passos do projeto

- [ ] Implementar paginação no endpoint GET /Pets
- [ ] Adicionar validação de dados (FluentValidation)
- [ ] Criar testes unitários com xUnit
- [ ] Adicionar autenticação JWT
- [ ] Containerizar com Docker
- [ ] Deploy em Azure ou Render

---

## 👩‍💻 Autora

**Natalí Del Gaudio**
Estudante de Análise e Desenvolvimento de Sistemas, focada em desenvolvimento backend com C# / .NET.

[LinkedIn](https://www.linkedin.com/in/natal%C3%AD-del-gaudio-890767198/) • [GitHub](https://github.com/natalidelgaudio)