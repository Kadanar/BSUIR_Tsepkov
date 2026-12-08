@echo off
rem Запуск Keycloak из zip-архива (нужна Java 17+). Укажите путь к распакованному Keycloak.
set KC_HOME=C:\keycloak-26.0.7
if not exist "%KC_HOME%\data\import" mkdir "%KC_HOME%\data\import"
copy /Y "%~dp0realm-tsepkov.json" "%KC_HOME%\data\import\realm-tsepkov.json" >nul
set KC_BOOTSTRAP_ADMIN_USERNAME=admin
set KC_BOOTSTRAP_ADMIN_PASSWORD=admin
call "%KC_HOME%\bin\kc.bat" start-dev --import-realm
