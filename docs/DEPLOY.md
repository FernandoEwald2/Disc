# Colocando em produção (VPS do Gateway)

O DISC RH roda na **mesma VPS do Gateway**, em 3 containers próprios, e responde em **https://disc.localinfo.com.br**
(troque o subdomínio se preferir outro: Cloudflare, `docker/gateway/disc.conf` e `docker-compose.prod.yml`).

```
Usuário ─HTTPS─► Cloudflare ─► VPS: Nginx do Gateway (80/443) ──rede "gateway"──► disc-web (painel + /api)
                                                                                    │ rede "disc"
                                                                                    ▼
                                                                disc-api ──► disc-postgres
```

- O banco é **só desta aplicação** (`disc-postgres`, volume `disc-postgres-data`).
- Nenhuma porta nova é aberta na VPS. Quem recebe o acesso é o Nginx do Gateway (certificado `*.localinfo.com.br`
  da Cloudflare, limite por IP e de login).
- Só o `disc-web` entra na rede `gateway`. API e banco ficam na rede interna `disc`.

---

## 1. Cloudflare: novo subdomínio

Em **DNS → Records**:

| Tipo | Nome | Conteúdo | Proxy |
|---|---|---|---|
| A | `disc` | IP da VPS (o mesmo dos outros sistemas) | **Proxied** (nuvem laranja) |

## 2. Gateway: encaminhar o novo domínio

O bloco de [`docker/gateway/disc.conf`](../docker/gateway/disc.conf) já está no fim de
`docker/nginx/producao/servidores.conf.template` do Gateway. Se mudar um, mude o outro. Na VPS:

```bash
cd /opt/gateway
git pull
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d --no-deps --force-recreate nginx
docker exec gateway-nginx nginx -t
```

> O `--force-recreate` é necessário: o Nginx só monta a configuração a partir do template quando o container sobe, e um
> `up -d` simples não o recria quando só o conteúdo do arquivo mudou. Os outros sistemas ficam 1 a 2 s fora do ar.

## 3. Primeira instalação na VPS

```bash
cd /opt
git clone https://github.com/FernandoEwald2/Disc.git disc
cd disc

cp .env.example .env
nano .env
```

No `.env`:

- **descomente** `COMPOSE_FILE=docker-compose.yml:docker-compose.prod.yml` (liga o modo VPS);
- `BANCO_SENHA` → `openssl rand -hex 24`;
- `JWT_SECRET` → `openssl rand -base64 48`;
- `ADMIN_SENHA_INICIAL` → senha do usuário `admin` (8+ caracteres, letras e números);
- `ADMIN_EMAIL` → seu e-mail, para recuperar a senha do `admin`;
- `SMTP_HOST` e `EMAIL_REMETENTE` → servidor de e-mail (mesmos valores usados no Gateway). Vazios, o sistema funciona sem enviar e-mail.

Ou gere os segredos direto no terminal:

```bash
sed -i "s|^BANCO_SENHA=.*|BANCO_SENHA=$(openssl rand -hex 24)|" .env
sed -i "s|^JWT_SECRET=.*|JWT_SECRET=$(openssl rand -base64 48 | tr -d '\n')|" .env
chmod 600 .env
```

Suba:

```bash
docker compose up -d --build
docker compose ps                       # 3 containers "Up"; disc-api "healthy"
docker logs disc-api 2>&1 | grep -i "usuário inicial"
```

Abra **https://disc.localinfo.com.br**, entre com `admin` e a senha do `.env` e troque-a em **Minha conta**.

> A rede `gateway` precisa existir (é criada pelo compose do Gateway). Se aparecer
> `network gateway declared as external, but could not be found`, suba o Gateway primeiro.

## 4. Atualizar (toda vez que tiver versão nova)

```bash
cd /opt/disc
git pull
docker compose up -d --build
```

Só os containers que mudaram são recriados. O banco fica no volume e as migrations são aplicadas pela API ao subir.

## 5. Backup diário do banco

```bash
chmod +x docker/vps/backup.sh
sudo crontab -e
# adicione:
0 4 * * * /opt/disc/docker/vps/backup.sh >> /var/log/disc-backup.log 2>&1
```

## Comandos úteis

```bash
docker compose logs -f api          # logs da API
docker compose restart api
docker exec -it disc-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'
```
