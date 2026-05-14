@echo off
set /p PGPASSWORD=¬ведите пароль пользовател€ postgres: 
createdb -U postgres -h localhost -p 5432 arendadb
psql -U postgres -h localhost -p 5432 -d arendadb -f "%~dp0..\docs\database\schema.sql"
psql -U postgres -h localhost -p 5432 -d arendadb -f "%~dp0..\docs\database\indexes.sql"
psql -U postgres -h localhost -p 5432 -d arendadb -f "%~dp0..\docs\database\seed.sql"
pause
