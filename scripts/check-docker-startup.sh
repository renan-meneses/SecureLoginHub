#!/bin/bash
set -e

echo "============================================"
echo "  SecureLoginHub - Docker Startup Check"
echo "============================================"
echo ""

FAILED=0

# Check Docker
if ! docker info &> /dev/null; then
    echo "✗ Docker is not running"
    FAILED=1
else
    echo "✓ Docker is running"
fi

# Check Docker Compose
if command -v docker-compose &> /dev/null; then
    echo "✓ Docker Compose is available"
else
    echo "✗ Docker Compose is NOT available"
    FAILED=1
fi

# Check ports
check_port() {
    if ss -tlnp | grep -q ":$1 "; then
        echo "✗ Port $1 is already in use"
        FAILED=1
    else
        echo "✓ Port $1 is free"
    fi
}

check_port 5432
check_port 8080
check_port 5050

echo ""

# Attempt docker compose up
if [ $FAILED -eq 0 ]; then
    echo "Starting containers with Docker Compose..."
    docker-compose -f src/docker-compose.yml up -d --build

    echo "Waiting for API to be ready..."
    for i in {1..30}; do
        if curl -s http://localhost:8080/health &> /dev/null; then
            echo "✓ API health endpoint responded"
            break
        fi
        if [ $i -eq 30 ]; then
            echo "✗ API health endpoint did not respond"
            FAILED=1
        fi
        sleep 2
    done

    echo "Checking PostgreSQL health..."
    docker exec secure-login-hub-postgres pg_isready -U postgres &> /dev/null && \
        echo "✓ PostgreSQL health check passed" || \
        echo "✗ PostgreSQL health check failed"

    docker-compose -f src/docker-compose.yml down
fi

if [ $FAILED -eq 1 ]; then
    echo "============================================"
    echo "  DOCKER STARTUP CHECK FAILED"
    echo "============================================"
    exit 1
else
    echo "============================================"
    echo "  DOCKER STARTUP CHECK PASSED"
    echo "============================================"
fi
