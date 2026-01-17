#!/bin/bash

# Test script to verify JWT token authentication
# Usage: ./test-token.sh <your-token>

if [ -z "$1" ]; then
    echo "Usage: ./test-token.sh <your-jwt-token>"
    echo "Example: ./test-token.sh eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    exit 1
fi

TOKEN=$1
API_URL="http://localhost:5000"

echo "Testing token: ${TOKEN:0:50}..."
echo ""

# Test GET /api/auth/me
echo "Testing GET /api/auth/me..."
curl -X GET "${API_URL}/api/auth/me" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -w "\nStatus Code: %{http_code}\n" \
  -s

echo ""
echo ""

# Test POST /api/notes
echo "Testing POST /api/notes..."
curl -X POST "${API_URL}/api/notes" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Test Note",
    "description": "Test via curl",
    "content": "<p>Test content</p>",
    "folderId": null
  }' \
  -w "\nStatus Code: %{http_code}\n" \
  -s

echo ""

