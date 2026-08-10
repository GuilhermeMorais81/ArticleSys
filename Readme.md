## ArticleSys

O intuito desse projeto foi praticar o Acesso à dados e criação de Camadas de Persistência (Persistance Layer) utilizando o Entity Framework, um ORM do ecossistema .NET. Dessa forma, esse projeto possui tem como principais destaques:
- Criação e mapeamento do banco de dados através das migrações do Entity Framework;
- Mapeamento de modelos através do Fluent Mapping;
- Desenvolvimento de repositorios para acesso e persistencia de dados, incluindo validação das inserções;
- Desenvolvimento de uma arquitetura limpa por meio de conceitos como modularização, clean code, além de principios de OOP como herança, polimorfismo e Auto coesão;

## Dependencias

- `BCrypt.Net-Next v4.2.0`
- `Microsoft.EntityFrameworkCore.Design v10.0.10`
- `Microsoft.EntityFrameworkCore.SqlServer v10.0.10`
- `Microsoft.Extensions.Configuration v10.0.10`
- `Microsoft.Extensions.Configuration.Json v10.0.10`

## Tecnologias utilizadas

- `SQL Server 2025`
- `.NET 10`
- `C# 14`
- `Docker`

## Banco de dados e como gerar por meio de Migrations

Para esse projeto, foi utilizado o Microsoft SQL Server como DBMS. O arquivo `script.sql` está contido no diretorio raiz, mas é possivel gera-lo com o Migrations do Entity Framework. Para isso, é necessario:


- 1. Clonar o repositorio
>    ```Bash
>    git clone https://github.com/GuilhermeMorais81/ArticleSys.git
>    ```
- 2. Possuir o .NET 10.0 instalado (Disponivel em https://dotnet.microsoft.com/pt-br/download)

- 3. Você deve ter o SQL Server 2025 instalado, além de já possuir uma conexão ativa com o localhost.

- 4. Instalar uma ferramenta do proprio .NET chamada dotnet-ef
>    ```Bash
>    dotnet tool install --global dotnet-ef
>    ```

- 5. Crie um arquivo no diretorio raiz do projeto chamado `appsettings.json` e cole esse codigo:
>```json
>{
>    "ConnectionStrings": {
>        "DefaultConnection": "Server=localhost,1433;Database=ArticleSys;User Id=<NOME>;Password=<SENHA>;Encrypt=True;TrustServerCertificate=True;"
>    }
>}
>```
Em seguida, preencha seu nome de usuario e sua senha na connection string presente no atributo "DefaultConnection"

- 6. instalar as dependencias do projeto
>    ```Bash
>    dotnet restore
>    ```

- 7. Compilar o projeto
>    ```Bash
>    dotnet build
>    ```

- 8. Criar o banco de dados
>``` bash
>   dotnet ef database update
>```
Apartir disso, o banco de dados já deve ter sido criado

--- 

## Docs

O repositorio também inclui uma pasta `docs`, onde existem 2 diagramas UML usados durante o planejamento do projeto

## Contribuição

Caso você deseje reportar um bug, possiveis funcionalidades novas ou fazer comentarios relevantes relacionados ao projeto, pode me contatar pelo email registrado em meu perfil.

## Licenças

Para duvidas em relação à licença e direitos autorais, acesse o arquivo `LICENSE`, presente no diretorio raiz do projeto.
