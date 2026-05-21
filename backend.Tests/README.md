# backend.Tests

## Como rodar os testes unitários

1. Abra o terminal na raiz do projeto (onde está o arquivo `backend.Tests.csproj`).
2. Execute o comando:

    dotnet test

Isso irá compilar e rodar todos os testes unitários do backend.

## Observações
- Os testes não acessam o banco de dados real, utilizando mocks para dependências.
- O framework utilizado é o xUnit, com Moq para mocking.
- Para adicionar novos testes, crie arquivos na pasta `backend.Tests` seguindo as convenções do projeto.
