# Calculadora de CDB - Desafio Técnico B3

Projeto desenvolvido para o desafio técnico da B3 com o objetivo de calcular o rendimento bruto e líquido de um investimento em CDB, seguindo as regras propostas no enunciado.

A solução foi dividida em:

- Backend (.NET 8)
- Frontend (Angular)

---

# Tecnologias utilizadas

## Backend

- .NET 8
- ASP.NET Core Minimal API
- Swagger
- xUnit
- FluentAssertions
- Coverlet

## Frontend

- Angular CLI
- TypeScript
- CSS

---

# Estrutura da solução

```txt
B3.Cdb
│
├── B3.Cdb.Api
│
├── B3.Cdb.Tests
│
└── frontend
    └── b3-cdb-web
```

---

# Execução rápida

A aplicação possui **backend (.NET)** e **frontend (Angular)**. Ambos devem estar executando simultaneamente.

## Backend

Na raiz do projeto:

```bash
dotnet restore
dotnet run --project B3.Cdb.Api
```

API disponível em:

```txt
http://localhost:5047
```

Swagger:

```txt
http://localhost:5047/swagger
```

---

## Frontend

Abrir um novo terminal:

```bash
cd frontend/b3-cdb-web
npm install
ng serve
```

Frontend disponível em:

```txt
http://localhost:4200
```

---

# Testes

## Backend (.NET)

Executar os testes:

```bash
dotnet test
```

A cobertura da camada lógica está acima de **90%**, conforme solicitado no desafio.

## Frontend (Angular)

Como **Stretch Goal**, foram adicionados testes unitários no Angular.

Executar os testes:

```bash
cd frontend/b3-cdb-web
ng test
```

---

