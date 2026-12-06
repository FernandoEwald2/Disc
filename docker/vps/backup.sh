#!/usr/bin/env bash
# Backup diário do banco do DISC RH, mantendo os últimos 14 dias.
#
# Agendar (como root):  crontab -e   e adicionar a linha:
#   55 3 * * * /opt/disc/docker/vps/backup.sh >> /var/log/disc-backup.log 2>&1
#
# Usuário e banco vêm das variáveis do próprio container do Postgres; o .env não é lido.
#
# Restaurar:
#   gunzip -c /var/backups/disc/disc-ARQUIVO.sql.gz | docker exec -i disc-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'
set -euo pipefail

DESTINO="${BACKUP_DIR:-/var/backups/disc}"
mkdir -p "$DESTINO"
chmod 700 "$DESTINO"
DATA="$(date +%Y%m%d-%H%M%S)"

umask 077
docker exec disc-postgres sh -c 'pg_dump -U "$POSTGRES_USER" -d "$POSTGRES_DB" --no-owner' | gzip > "$DESTINO/disc-$DATA.sql.gz"

find "$DESTINO" -name 'disc-*.sql.gz' -mtime +14 -delete

echo "$(date '+%F %T') backup criado: $DESTINO/disc-$DATA.sql.gz ($(du -h "$DESTINO/disc-$DATA.sql.gz" | cut -f1))"
