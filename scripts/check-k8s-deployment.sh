#!/bin/bash
set -e

echo "============================================"
echo "  SecureLoginHub - K8s Deployment Check"
echo "============================================"
echo ""

FAILED=0

# Check kubectl
if ! command -v kubectl &> /dev/null; then
    echo "✗ kubectl is NOT available"
    exit 1
else
    echo "✓ kubectl is available"
fi

# Check namespace
if kubectl get namespace secure-login-hub &> /dev/null; then
    echo "✓ Namespace 'secure-login-hub' exists"
else
    echo "✗ Namespace 'secure-login-hub' does NOT exist"
    FAILED=1
fi

# Check ConfigMap
if kubectl get configmap secure-login-hub-config -n secure-login-hub &> /dev/null; then
    echo "✓ ConfigMap exists"
else
    echo "✗ ConfigMap does NOT exist"
    FAILED=1
fi

# Check Secret
if kubectl get secret secure-login-hub-secrets -n secure-login-hub &> /dev/null; then
    echo "✓ Secret exists"
else
    echo "✗ Secret does NOT exist"
    FAILED=1
fi

# Check Pods
echo ""
echo "Checking pod status..."
kubectl get pods -n secure-login-hub

# Check API readiness
if kubectl get pod -n secure-login-hub -l app=secure-login-hub-api -o jsonpath='{.items[0].status.containerStatuses[0].ready}' 2>/dev/null | grep -q true; then
    echo "✓ API readiness probe is healthy"
else
    echo "✗ API readiness probe is NOT healthy"
    FAILED=1
fi

# Check API liveness
if kubectl get pod -n secure-login-hub -l app=secure-login-hub-api -o jsonpath='{.items[0].status.containerStatuses[0].started}' 2>/dev/null | grep -q true; then
    echo "✓ API liveness probe is healthy"
else
    echo "✗ API liveness probe is NOT healthy"
    FAILED=1
fi

# Check PostgreSQL pod
if kubectl get pod -n secure-login-hub -l app=postgres -o jsonpath='{.items[0].status.containerStatuses[0].ready}' 2>/dev/null | grep -q true; then
    echo "✓ PostgreSQL pod is ready"
else
    echo "✗ PostgreSQL pod is NOT ready"
    FAILED=1
fi

# Check Ingress
if kubectl get ingress secure-login-hub-ingress -n secure-login-hub &> /dev/null; then
    echo "✓ Ingress exists"
else
    echo "✗ Ingress does NOT exist"
    FAILED=1
fi

if [ $FAILED -eq 1 ]; then
    echo "============================================"
    echo "  K8S DEPLOYMENT CHECK FAILED"
    echo "============================================"
    exit 1
else
    echo "============================================"
    echo "  K8S DEPLOYMENT CHECK PASSED"
    echo "============================================"
fi
