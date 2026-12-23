# FamilyBookStore

## Деплой через Docker Compose и Traefik

На целевом хосте откройте checkout FamilyBookStore на выбранном теге или коммите. Compose берёт исходники и конфигурацию из этого checkout. [GitHub Actions](https://github.com/YureZ25/FamilyBookStore/actions/workflows/build.yml) проверяет Docker-сборку.

На Docker-хосте нужен Traefik с включённым Docker provider, HTTPS entrypoint и подключением к внешней сети `traefik`. Направьте DNS-имя приложения на Traefik и настройте сертификат для этого имени. TLS завершается на Traefik. `docker-compose.deploy.yml` включает `ASPNETCORE_FORWARDEDHEADERS_ENABLED`, чтобы ASP.NET Core использовал исходную схему и IP клиента из заголовков прокси. Держите порт приложения внутри Docker и ограничьте доступ к нему доверенными сетями. SQL Server доступен во внутренней сети Compose.

Создайте `app.env` в корне checkout по образцу `.env.example` и ограничьте права на него до `0600`.

- `DB_SA_PASSWORD` — пароль для инициализации SQL Server и проверки его готовности.
- `FBS_SQL_CONNECTION_STRING` — полная строка подключения приложения. Для существующей БД укажите действующий пароль.
- `FBS_HOST` — DNS-имя приложения, указанное в сертификате.
- `TRAEFIK_HTTPS_ENTRYPOINT` — HTTPS entrypoint Traefik, по умолчанию `websecure`.
- `TRAEFIK_CERT_RESOLVER` — имя ACME resolver, если Traefik выдаёт сертификат для маршрута приложения.

Запустите Compose из корня checkout. Для обновления переключите checkout на новую версию и повторите команду.

```sh
docker compose --env-file app.env -f docker-compose.yml -f docker-compose.deploy.yml up -d --build --wait
docker compose --env-file app.env -f docker-compose.yml -f docker-compose.deploy.yml ps
```

Compose ждёт готовности SQL Server и порта приложения. После запуска откройте `/Auth/Login` по HTTPS. Переадресацию с HTTP при необходимости настройте на entrypoint Traefik.

## Подключение к SQL Server

Compose монтирует `FBS_SQL_CONNECTION_STRING` в контейнер приложения как секрет `/run/secrets/ConnectionStrings__SqlServer`. Контейнер SQL Server получает отдельный секрет из `DB_SA_PASSWORD`. Если приложение подключается как `sa`, укажите в строке подключения действующий пароль этой учётной записи.

SQL Server 2022 запускается в редакции Express с лимитом памяти 768 МиБ по умолчанию. Лимит задаётся через `MSSQL_MEMORY_LIMIT_MB`. На старте приложение создаёт отсутствующую БД `adonet-fbs` и применяет SQL-скрипты. Для создания базы и схемы приложение использует `sa`. Демонстрационный пользователь создаётся только при явной настройке `Database:SeedDemoUser=true`. Регистрация в приложении доступна.

SQL Server хранит данные в томе `sql_data`, приложение хранит ключи cookie в томе `data_protection`. Проект `familybookstore` сохраняет их при обновлении. Для переноса старого развёртывания сделайте резервную копию из прежней БД с bind mount, восстановите её в новой конфигурации и проверьте данные перед отключением старого стека. Для смены пароля `sa` в существующей БД обновите его в SQL Server и синхронизируйте оба секрета Compose.

## Локальный запуск

Заполните `DB_SA_PASSWORD` и `FBS_SQL_CONNECTION_STRING` в локальном `.env`. Dev override запускает отдельный Compose-проект со своими томами, привязывает приложение к `127.0.0.1:8080` и включает демонстрационную запись. Чтобы выбрать другой порт, задайте `FBS_LOCAL_PORT`.

```sh
docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d --build --wait
```
