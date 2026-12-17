# 🎓 School API

Uma aplicação de gerenciamento escolar desenvolvida com C# e ASP.NET Core, com o objetivo de aplicar boas práticas de desenvolvimento backend, arquitetura de software e construção de APIs REST.

> 🚧 **Projeto em desenvolvimento** — Este projeto está sendo construído gradualmente como parte da minha jornada de no ecossistema .NET.

---

## 💻 Sobre o projeto

O **School** é um projeto pessoal desenvolvido em C#, .NET e desenvolvimento de APIs.

A proposta é construir uma aplicação organizada, escalável e de fácil manutenção, utilizando separação de responsabilidades e boas práticas de arquitetura.

Um dos objetivos deste projeto é realizar todo o processo de desenvolvimento utilizando principalmente a **CLI (Command Line Interface)**, desde a criação da Solution e dos projetos até o gerenciamento de dependências e versionamento de código.

---

## 🛠️ Tecnologias e ferramentas

- **C#** — Linguagem de programação.
- **.NET / ASP.NET Core** — Desenvolvimento da API REST.
- **Visual Studio Code** — Editor de código.
- **.NET CLI** — Criação, configuração e gerenciamento dos projetos.
- **Git GitHub** — Controle de versão.

---

## 🏗️ Arquitetura do projeto

A solução está sendo organizada em projetos separados, buscando manter responsabilidades bem definidas.

```text
school-api-dotnet/
│
├── School.API/
│
├── School.Application/
│
├── School.Domain/
│
├── School.Infra.Data/
│
├── School.Infra.Ioc/
│
└── School.slnx
```

### Responsabilidade dos projetos

| Projeto | Responsabilidade |
| :--- | :--- |
| **School.API** | Camada de apresentação e endpoints HTTP. |
| **School.Application** | Casos de uso e lógica de aplicação. |
| **School.Domain** | Entidades e regras de negócio. |
| **School.Infra.Data** | Acesso e persistência de dados. |
| **School.Infra.Ioc** | Configuração e registro das dependências. |

---

## 🚀 Executando o projeto

### Pré-requisitos
- **.NET SDK** compatível com a versão utilizada no projeto.
- **Visual Studio Code** ou outro editor de sua preferência.

### Passo a passo

**1. Clonar o repositório:**
```bash
git clone https://github.com/Reinaldo-rs/school-api-dotnet.git
```

**2. Entrar na pasta:**
```bash
cd school-api-dotnet
```

**3. Restaurar dependências:**
```bash
dotnet restore
```

**4. Compilar:**
```bash
dotnet build
```

**5. Executar a API:**
```bash
dotnet run --project School.API
```


Desenvolvido com 💙 utilizando C#, .NET e CLI.
