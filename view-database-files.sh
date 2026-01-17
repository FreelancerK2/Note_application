#!/bin/bash

echo "=== SQL Server Database Files ==="
echo ""
echo "Container: noteapp-sqlserver"
echo "Data directory: /var/opt/mssql/data/"
echo ""
echo "Database files:"
docker exec noteapp-sqlserver ls -lh /var/opt/mssql/data/ | grep NoteApplicationDb
echo ""
echo "To access the directory interactively, run:"
echo "  docker exec -it noteapp-sqlserver bash"
echo ""
echo "Then inside the container:"
echo "  cd /var/opt/mssql/data/"
echo "  ls -lh"

