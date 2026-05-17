FROM postgres:16-alpine

# Default values — override via docker-compose or -e flags
ENV POSTGRES_DB=bookheaven
ENV POSTGRES_USER=bookheaven_user
ENV POSTGRES_PASSWORD=bookheaven_secret

# PostgreSQL runs all *.sql files in this directory on first startup
COPY init.sql /docker-entrypoint-initdb.d/01_init.sql
