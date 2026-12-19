# DISC RH: funcionalidades

> Atualizado em 19/12/2026. Este arquivo descreve o que o sistema faz, para quem quer conhecê-lo.
> Sempre que houver uma atualização do sistema, este arquivo é revisado.

## O que é

O DISC RH é um sistema de apoio ao RH para aplicar e acompanhar a **avaliação de perfil comportamental DISC**:
**D**ominância, **I**nfluência, E**s**tabilidade e **C**onformidade.

O RH envia um link, a pessoa responde pelo celular em cerca de 10 minutos e o sistema mostra o perfil dela,
como lidar com ela no dia a dia e o quanto ela combina com cada cargo da empresa.

**Para quem é:** empresas e consultorias de RH que fazem recrutamento e seleção, montam equipes ou querem conhecer melhor os colaboradores.

**Situação:** pronto e em fase de publicação.

## Funcionalidades

### 1. Cadastros
- **Empresas:** o sistema atende mais de uma empresa, útil para consultorias de RH.
- **Departamentos** de cada empresa.
- **Colaboradores e candidatos:** nome, e-mail, telefone, CPF, empresa e departamento.
  - O CPF é validado e aparece sempre mascarado na tela.
- Tudo pode ser inativado, sem apagar o histórico.
- Buscas e filtros em todas as listas.

### 2. Envio da avaliação
- O RH escolhe a pessoa e gera um **link único**, com prazo de validade (padrão de 7 dias).
- O link pode ser enviado:
  - por **WhatsApp**, com a mensagem pronta;
  - **por e-mail, pelo próprio sistema**, com convite já formatado;
  - ou copiado para enviar por outro meio.
- **Lembrete automático:** quem recebeu o convite por e-mail e não respondeu recebe um lembrete 2 dias antes do vencimento, só em horário comercial.
- A avaliação pode ser cancelada ou reenviada.
- A lista mostra a situação de cada avaliação (pendente, concluída, expirada ou cancelada), com filtros por empresa, situação e perfil.

### 3. Questionário (para quem responde)
- Respondido pelo **celular ou computador, sem precisar de login ou cadastro**.
- São **24 grupos de 4 palavras**. Em cada um, a pessoa marca a que **mais** e a que **menos** a descreve.
- Antes de começar, a pessoa aceita o **termo de consentimento** (LGPD), e a data do aceite fica registrada.
- Não há respostas certas ou erradas. O link deixa de funcionar depois de respondido ou vencido.

### 4. Resultado e relatório
- Pontuação de cada fator (D, I, S e C) e **perfil predominante**, por exemplo `D`, `IS` ou `EQ` (equilibrado, quando os quatro fatores empatam).
- Descrição prática do perfil:
  - pontos fortes e pontos de atenção;
  - como se comunicar com a pessoa;
  - o que a motiva e qual o ambiente ideal de trabalho.
- **Aderência a todos os cargos** cadastrados.
- Relatório pronto para **imprimir ou salvar em PDF**.
- O relatório deixa claro que o resultado é **apoio à decisão, não diagnóstico**. O questionário é uma versão própria baseada no modelo DISC, e não um teste psicológico validado.

### 5. Cargos e perfil ideal
- Para cada cargo ou vaga, o RH define a intensidade desejada de cada fator DISC. Há **modelos prontos** para cargos comuns, como vendas, atendimento, liderança e análise.
- **Ranking de aderência:** lista candidatos e colaboradores do mais ao menos aderente ao cargo.
- Como ler a nota de aderência:
  - 100 = igual ao perfil ideal;
  - 50 = pessoa sem traço marcante;
  - 0 = perfil oposto ao ideal.
- Os fatores que o cargo mais exige pesam mais na nota, que aparece em verde, amarelo ou vermelho.

### 6. Dashboard
- Indicadores: colaboradores ativos, avaliações pendentes, concluídas no total e nos últimos 30 dias.
- Distribuição dos perfis predominantes.
- Composição de perfis por departamento, para ver o equilíbrio das equipes.

### 7. LGPD e privacidade
- Termo de consentimento aceito antes do questionário, com a data registrada.
- **Anonimização:** o RH pode apagar os dados pessoais de quem saiu da empresa: nome, e-mail, CPF, telefone e respostas. O perfil continua contando só nas estatísticas.
- **Retenção automática:** uma rotina diária anonimiza quem está inativo há mais de 24 meses. O prazo é configurável.
- Só se anonimiza quem já está inativo, para evitar engano.

### 8. Usuários e segurança
- Dois tipos de acesso:
  - **Administrador:** tudo, inclusive usuários e perfis de acesso.
  - **RH:** cadastros, avaliações, cargos e dashboard.
- Na tela "Minha conta", cada pessoa troca a própria senha.
- **Esqueci minha senha:** o link chega por e-mail, vale 30 minutos e só pode ser usado uma vez. A pessoa recebe um aviso quando a senha é alterada.
- Trocar a senha ou inativar um usuário **encerra na hora os acessos abertos** em outros aparelhos.
- Senhas guardadas de forma criptografada (BCrypt) e acesso por token (JWT).
- Limite de tentativas de login contra ataques de força bruta.
- Backup automático diário do banco de dados.

### 9. Uso no celular
- Todas as telas funcionam no celular, tanto o painel do RH quanto o questionário.

## Tecnologia
- **Backend:** C# com .NET 10 (ASP.NET Core Web API) e Entity Framework Core.
- **Frontend:** Angular 22 com Bootstrap 5.
- **Banco de dados:** PostgreSQL.
- **Hospedagem:** Docker, atrás de um gateway com HTTPS, limite de acessos e bloqueio de varreduras.
- **Qualidade:** testes automatizados das regras de cálculo, LGPD, e-mails e segurança.
