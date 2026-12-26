#!/bin/bash
set -e
set -o pipefail

NAMESPACE="contoso-logistics"

echo "========================================"
echo "  Deploy Contoso Logistics (Fleet) to AWS EKS"
echo "========================================"
echo
read -p "Enter AWS region: " AWS_REGION
read -p "Enter EKS cluster name: " CLUSTER_NAME
read -p "Enter image URI (full path with registry and tag): " IMAGE_URI
echo
read -s -p "Enter ConnectionStrings__FleetDb: " CONNECTIONSTRINGS_FLEETDB
echo
echo

echo "Configuring kubectl for cluster ${CLUSTER_NAME} in ${AWS_REGION}"
if ! aws eks update-kubeconfig --region "$AWS_REGION" --name "$CLUSTER_NAME"; then
  echo "ERROR: failed to configure kubectl for the cluster"
  echo "Rollback: no changes were applied"
  exit 1
fi

if ! kubectl cluster-info; then
  echo "ERROR: could not reach the cluster - check kubectl configuration"
  echo "Rollback: no changes were applied"
  exit 1
fi

echo "Filling placeholders in kubernetes/deployment.yaml"
sed -i.bak 's|{{IMAGE_URI}}|'"$IMAGE_URI"'|g' kubernetes/deployment.yaml
sed -i.bak 's|{{NAMESPACE}}|'"$NAMESPACE"'|g' kubernetes/deployment.yaml
rm -f kubernetes/deployment.yaml.bak

echo "Applying namespace"
if ! kubectl apply -f kubernetes/namespace.yaml; then
  echo "ERROR: could not apply kubernetes/namespace.yaml"
  echo "Rollback: no changes were applied"
  exit 1
fi

echo "Creating secrets"
if ! kubectl create secret generic contoso-logistics-secrets -n "$NAMESPACE" --from-literal=ConnectionStrings__FleetDb="$CONNECTIONSTRINGS_FLEETDB" --dry-run=client -o yaml | kubectl apply -f -; then
  echo "ERROR: could not create the secret"
  echo "Rollback: no changes were applied"
  exit 1
fi

echo "Applying deployment, service and ingress"
if ! kubectl apply -f kubernetes/deployment.yaml; then
  echo "ERROR: could not apply kubernetes/deployment.yaml"
  echo "Rollback: kubectl rollout undo deployment/contoso-logistics -n ${NAMESPACE}"
  exit 1
fi
if ! kubectl apply -f kubernetes/service.yaml; then
  echo "ERROR: could not apply kubernetes/service.yaml"
  echo "Rollback: kubectl rollout undo deployment/contoso-logistics -n ${NAMESPACE}"
  exit 1
fi
if ! kubectl apply -f kubernetes/ingress.yaml; then
  echo "ERROR: could not apply kubernetes/ingress.yaml"
  echo "Rollback: kubectl rollout undo deployment/contoso-logistics -n ${NAMESPACE}"
  exit 1
fi

echo "Waiting for the rollout"
if ! kubectl rollout status deployment/contoso-logistics -n "$NAMESPACE"; then
  echo "ERROR: rollout did not complete"
  echo "Rollback: kubectl rollout undo deployment/contoso-logistics -n ${NAMESPACE}"
  exit 1
fi

echo "Deployment status"
kubectl get pods,svc,ingress -n "$NAMESPACE"
echo
echo "Application URL:"
kubectl get ingress -n "$NAMESPACE" -o jsonpath='{.spec.rules[0].host}'
echo
echo "Done: deployed to namespace ${NAMESPACE}"
