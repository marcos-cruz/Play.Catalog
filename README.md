# Play.Catalog

Play.Catalog é um microserviço escrito em dotnet core 8.0 que fornece suporte para operações de crud em um banco de dados MongoDb.

## Ambiente de Desenvolvimento

| TOOL                                                      | DESCRIPTION                                     |
| :-------------------------------------------------------- | :---------------------------------------------- |
| [Ubuntu 24.04.3 LTS](https://ubuntu.com/download/desktop) | Sistema operacional desktop                     |
| [Visual Studio Code](https://aka.ms/vscode)               | IDE para desenvolvimento                        |
| [.Net 8.0 SDK](https://dotnet.microsoft.com/download)     | Kit para desenvolvimento do software            |
| [Docker](https://docs.docker.com/get-started/)            | Serviço provedor de container de infraestrutura |

[Back](#playcatalog)


## Objetivos

### Módulo 1 - Criação da API RESTful

* Criar um microserviço à partir do zero, usando dotnet cli e Visual Studio Code
* Definir as operações REST API do microserviço
* Definir DTOs (Data transfer objects)
* Persistir um catálogo de produtos em memória
* Realizar tratamento de entradas inválidas

### Módulo 2 - Criação do Repositório de dados

* Usar repository pattern para armazenar e pesquisar dados
* Usar banco de dados MongoDB para armazenamento de dados
* Usar Docker para rodar a infraestrutura de serviço, como o MongoDB
* Usar injeção de depedências
* Usar configurações do .Net para especificar settings entre environments

### Módulo 3 - Refatoração do Microserviço de Catálogo

* Usar Postman para interagir com microserviço
* Generalizar o repositório do ctálogo para que seja usado com qualquer entidade
* Criar uma biblioteca de códigos reaproveitaveis por pacotes Nuget
* Usar o Docker compose para rodar a infraestrutura de serviços

### Módulo 4 - Comunicação Assíncrona entre Microservices

* Noções básicas de comunicação assíncrona
* Autonomia de microsserviços e SLA
* Usar um message broker para propagação assíncrona de dados
* Configurar RabbitMQ via Docker Compose.
* Publicar mensagens para RabbiMQ via MassTransit
* Consumir mensagens do RabbitMQ
* Implementar consistência eventual de dados

## REST API Catálogo

Operações definidas e que serão expostas pelo microserviço.

| OPERAÇÃO | ROTA           | DESCRIÇÃO                              |
| :------- | :------------- | :------------------------------------- |
| GET      | api/itens      | Obtém todos os itens do catálogo       |
| GET      | api/itens/{id} | Obtém um item do catálogo pelo seu id  |
| POST     | api/itens      | Adiciona um novo item no catálogo      |
| PUT      | api/itens/{id} | Altera um item do catálogo pelo seu id |
| DELETE   | api/itens/{id} | Apaga um item do catálogo pelo seu id  |


## Executando MongoDb em Docker Container

  ```powershell
  docker run -d --rm --name mongo -p 27017:27017 -v mongodbdata:/data/db mongo
  ```

## Acessando Portal RabbitMQ

Para acessar o [RabbitMQ](https://www.rabbitmq.com/) em localhost, abrir no browser este endpoint `http://localhost:15672/` com as credenciais guest e guest.

![Portal RabbitMQ](./docs/rabbitmq-portal.png)

## Adicionando Documentação do Pacote

Para adicionar documentação da biblioteca é necessário incluir no projeto metadados com as informações e instruções.como por exemplo, assim:

```xml
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <PackageId>Play.Catalog.Contracts</PackageId>
    <Version>1.0.0</Version>
    <EnablePackageValidation>true</EnablePackageValidation>
    <PackageTags>play, catalog, rabbitmq, masstransit</PackageTags>
    <PackageReadmeFile>README.md</PackageReadmeFile>
    <PackRelease>true</PackRelease>
    <Title>Play.Catalog.Contracts, desenvolvida por Bigai Software.</Title>
    <Authors>Marcos Cruz</Authors>
    <Company>Bigai Software, Santo André, SP, Brazil.</Company>
    <Description>Play.Catalog.Contracts é uma biblioteca de código compartilhado nuget, escrita em dotnet core 8.0, que estebelece os contratos para as operações com microserviço de Catalogo da aplicação Play.</Description>
    <RepositoryType>git</RepositoryType>
    <RepositoryUrl>https://github.com/marcos-cruz/Play.Catalog.git</RepositoryUrl>
    <CurrentYear>$([System.DateTime]::Now.ToString(yyyy))</CurrentYear>
    <Copyright>Copyright ©2021-$(CurrentYear) Bigai Software, All rights reserved.</Copyright>
    <NoWarn>$(NoWarn);1591</NoWarn>
  </PropertyGroup>

  <ItemGroup>
    <None Update="README.md">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
      <Pack>true</Pack>
      <PackagePath>\</PackagePath>
    </None>
  </ItemGroup>
```


## Gerando Pacote Nuget

Abrir o terminal na pasta do projeto e executar o comando: `dotnet pack -o /home/marcos-cruz/Projects/Play/Packages`

```powershell
dotnet pack -o /home/marcos-cruz/Projects/Play/Packages
MSBuild version 17.8.43+f0cbb1397 for .NET
  Determining projects to restore...
  All projects are up-to-date for restore.
  Play.Common -> /home/marcos-cruz/Projects/Play/Play.Common/src/Play.Common/bin/Release/net8.0/Play.Common.dll
  Successfully created package '/home/marcos-cruz/Projects/Play/Packages/Play.Common.1.0.0.nupkg'.
```

## Definindo a Localização do Pacote

Para que um pacote nuget gerado possa ser usado, é ncessário definir a localização do pacote. Podemos fazer isto executando o seguinte comando: `dotnet nuget add source /home/marcos-cruz/Projects/Play/Packages -n PlayEconomy`

```powershell
dotnet nuget add source /home/marcos-cruz/Projects/Play/Packages -n PlayEconomy
Package source with Name: PlayEconomy added successfully.
```

## Listando Origens de Pacotes Configurados

Para listar as origens de pacotes configuradas, basta executar no terminal o seguinte comando: `dotnet nuget list source`

```powershell
dotnet nuget list source
Registered Sources:
  1.  nuget.org [Enabled]
      https://api.nuget.org/v3/index.json
  2.  PlayEconomy [Enabled]
      /home/marcos-cruz/Projects/Play/Packages
```