#!/bin/bash
# Script to reset the database and re-seed data

echo "Stopping containers..."
docker-compose down

echo "Removing database volume..."
docker volume rm note_application_sqlserver-data 2>/dev/null || true

echo "Starting containers..."
docker-compose up -d

echo "Waiting for SQL Server to be ready..."
sleep 10

echo "Database reset complete! Restart your backend application to seed data."
echo ""
echo "Test credentials:"
echo "  Email: john.doe@example.com"
echo "  Password: password123"

