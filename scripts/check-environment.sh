#!/bin/bash
set -e

echo "============================================"
echo "  SecureLoginHub - Environment Check"
echo "============================================"
echo ""

# Check required tools
check_command() {
    if command -v $1 &> /dev/null; then
        echo "✓ $1 is available"
    else
        echo "✗ $1 is NOT available - please install it"
        FAILED=1
    fi
}

FAILED=0
check_command dotnet
check_command docker
check_command kubectl

echo ""

# Check environment variables
check_env() {
    if [ -z "${!1}" ]; then
        echo "✗ $1 is NOT set"
        FAILED=1
    else
        VALUE="${!1}"
        if [ "$1" = "JWT_SECRET" ]; then
            if [ ${#VALUE} -ge 32 ]; then
                echo "✓ JWT_SECRET is set and has minimum length (${#VALUE} chars)"
            else
                echo "✗ JWT_SECRET is too short (${#VALUE} chars, minimum 32)"
                FAILED=1
            fi
        else
            echo "✓ $1 is set"
        fi
    fi
}

check_env ASPNETCORE_ENVIRONMENT
check_env JWT_ISSUER
check_env JWT_AUDIENCE
check_env JWT_SECRET
check_env CONNECTION_STRING
check_env CORS_ALLOWED_ORIGINS

echo ""

# Check dotnet SDK version
if command -v dotnet &> /dev/null; then
    SDK_VERSION=$(dotnet --version)
    echo "✓ .NET SDK version: $SDK_VERSION"
fi

if [ $FAILED -eq 1 ]; then
    echo "============================================"
    echo "  ENVIRONMENT CHECK FAILED"
    echo "============================================"
    exit 1
else
    echo "============================================"
    echo "  ENVIRONMENT CHECK PASSED"
    echo "============================================"
fi
