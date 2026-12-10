# Oeffnet eine SQL-Konsole im SQL-Server-Container (Passwort kommt aus .env)
$pw = (Get-Content "$PSScriptRoot\.env" | Where-Object { $_ -like 'MSSQL_SA_PASSWORD=*' }) -replace '^MSSQL_SA_PASSWORD=', ''
Set-Location $PSScriptRoot
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P $pw -C
