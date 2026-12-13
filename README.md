# DISC RH

Sistema de apoio ao RH para aplicar e acompanhar a **avaliação de perfil comportamental DISC**
(Dominância, Influência, Estabilidade e Conformidade).

## O que o sistema faz

- **Cadastros:** empresas, departamentos e colaboradores/candidatos. O CPF é validado e exibido sempre mascarado.
- **Avaliação DISC:** o RH gera um link único com prazo de validade e envia por WhatsApp ou e-mail.
  Com o SMTP configurado, o convite sai pelo próprio sistema e quem não respondeu recebe um lembrete 2 dias antes do vencimento.
  O colaborador responde pelo celular, sem login: são 24 grupos de 4 palavras, e em cada um ele marca a que MAIS e a que MENOS o descreve.
- **Resultado:** pontuação por fator, perfil predominante (ex.: `D`, `IS`, ou `EQ`, equilibrado, se os quatro empatarem), pontos fortes, pontos de atenção,
  como se comunicar, motivadores e ambiente ideal. O relatório pode ser impresso ou salvo em PDF.
- **Cargos e perfil ideal:** o RH define a intensidade desejada de cada fator para um cargo ou vaga (há modelos prontos)
  e vê o ranking de aderência de candidatos e colaboradores. O relatório de cada pessoa mostra a aderência a todos os cargos.
  Aderência: 100 é igual ao ideal, 50 é quem não tem traço marcante e 0 é o oposto; os fatores que o cargo mais exige pesam mais.
  Em cargos com ideal quase neutro, o perfil equilibrado passa de 50.
- **Dashboard:** indicadores, distribuição de perfis e composição de perfis por departamento.
- **LGPD:** o avaliado aceita um termo de consentimento antes de responder (a data fica registrada). O RH pode anonimizar
  um colaborador inativo (apaga nome, e-mail, CPF, telefone e as respostas; o perfil fica só nas estatísticas), e uma rotina
  diária anonimiza quem está inativo há mais de `LGPD_MESES_RETENCAO` meses (padrão 24; 0 desliga).
- **Aviso sobre o método:** o questionário é uma versão própria baseada no modelo DISC, não um instrumento psicológico validado.
  O relatório deixa claro que o resultado é apoio à decisão, não diagnóstico.
- **Acesso:** usuários com perfis `admin` (acesso total) e `rh` (cadastros e avaliações), com recuperação de senha por e-mail. Autenticação com JWT e senhas com hash BCrypt.

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API, EF Core 10 + Migrations, JWT, Swagger |
| Frontend | Angular 22 (standalone, signals, zoneless), Bootstrap 5, SCSS |
| Banco | PostgreSQL (`disc_rh`) |
| Testes | xUnit + EF Core InMemory |

```
backend/          API (.NET 10)
  Controllers/ Services/ Repositories/ Entities/ Models/ Context/ Configurations/ Migrations/
backend.Tests/    testes unitários
frontend/         Angular 22
  src/app/core/  src/app/shared/  src/app/features/
Disc.slnx         solução (.NET)
```

## Como rodar

Pré-requisitos: .NET SDK 10, Node 24 e PostgreSQL.

1. Defina a variável de ambiente `JWT_SECRET`, com pelo menos 32 caracteres.
2. Ajuste a connection string em `backend/appsettings.Development.json`.
3. API (cria o banco, aplica as migrations e cria o usuário inicial):

   ```powershell
   cd backend
   $env:ASPNETCORE_ENVIRONMENT="Development"; dotnet run --launch-profile http
   ```

   Na primeira execução, o login `admin` é criado com a senha da variável `ADMIN_SENHA_INICIAL`.
   Sem essa variável, uma senha aleatória é gerada e exibida no log. Troque-a em **Minha conta**.
   Swagger: http://localhost:23442/swagger

4. Frontend:

   ```powershell
   cd frontend
   npm install
   npm start            # somente neste PC: http://localhost:4200
   npm run start:rede   # acessível por outros aparelhos da rede (celular)
   ```

5. Testes: `dotnet test Disc.slnx`

### Acessar pelo celular

Rode `npm run start:rede` e abra `http://<IP-do-PC>:4200` no celular, conectado ao mesmo Wi-Fi.
O Windows Firewall precisa liberar a porta 4200. Execute uma vez, como administrador:

```powershell
New-NetFirewallRule -DisplayName "DISC RH (dev 4200)" -Direction Inbound -Protocol TCP -LocalPort 4200 -Action Allow -Profile Private,Public
```

Os links de avaliação usam o endereço que está aberto no navegador. Gere os links acessando pelo IP do PC,
e não por `localhost`, para que funcionem no celular de quem vai responder.
