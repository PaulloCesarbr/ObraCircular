# Banco de dados

O esquema é criado pelas migrations do Entity Framework Core.

Com o projeto aberto na pasta que contém `ObraCircular.csproj`:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Para gerar um script SQL revisável:

```bash
dotnet ef migrations script -o database/ObraCircular.sql
```

Execute o script no banco de destino somente após revisar a connection string e fazer backup quando se tratar de produção.
