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