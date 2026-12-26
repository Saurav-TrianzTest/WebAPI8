@echo off
setlocal enabledelayedexpansion

set "NAMESPACE=contoso-logistics"

echo ==================================================
echo   Deploy Contoso Logistics (Fleet) to AWS EKS
echo ==================================================
echo.
set /p "AWS_REGION=Enter AWS region: "
set /p "CLUSTER_NAME=Enter EKS cluster name: "
set /p "IMAGE_URI=Enter image URI (full path with registry and tag): "
set /p "CONNECTIONSTRINGS_FLEETDB=Enter ConnectionStrings__FleetDb: "
echo.

echo Configuring kubectl for cluster !CLUSTER_NAME! in !AWS_REGION!
aws eks update-kubeconfig --region !AWS_REGION! --name !CLUSTER_NAME!
if !ERRORLEVEL! neq 0 (
  echo Failed to configure kubectl for cluster !CLUSTER_NAME!
  echo Rollback no changes were applied
  exit /b 1
)

kubectl cluster-info
if !ERRORLEVEL! neq 0 (
  echo Could not reach the cluster - check kubectl configuration
  echo Rollback no changes were applied
  exit /b 1
)

echo Filling placeholders in kubernetes deployment.yaml
sed -i.bak "s|{{IMAGE_URI}}|!IMAGE_URI!|g" kubernetes/deployment.yaml
sed -i.bak "s|{{NAMESPACE}}|!NAMESPACE!|g" kubernetes/deployment.yaml
if exist kubernetes/deployment.yaml.bak del kubernetes/deployment.yaml.bak

echo Applying namespace
kubectl apply -f kubernetes/namespace.yaml
if !ERRORLEVEL! neq 0 (
  echo Namespace apply failed
  echo Rollback no changes were applied
  exit /b 1
)

echo Creating secrets
kubectl create secret generic contoso-logistics-secrets -n !NAMESPACE! "--from-literal=ConnectionStrings__FleetDb=!CONNECTIONSTRINGS_FLEETDB!" --dry-run=client -o yaml | kubectl apply -f -
if !ERRORLEVEL! neq 0 (
  echo Secret creation failed
  echo Rollback no changes were applied
  exit /b 1
)

echo Applying deployment service and ingress
kubectl apply -f kubernetes/deployment.yaml
if !ERRORLEVEL! neq 0 (
  echo Deployment apply failed
  echo Rollback kubectl rollout undo deployment/contoso-logistics -n !NAMESPACE!
  exit /b 1
)
kubectl apply -f kubernetes/service.yaml
if !ERRORLEVEL! neq 0 (
  echo Service apply failed
  echo Rollback kubectl rollout undo deployment/contoso-logistics -n !NAMESPACE!
  exit /b 1
)
kubectl apply -f kubernetes/ingress.yaml
if !ERRORLEVEL! neq 0 (
  echo Ingress apply failed
  echo Rollback kubectl rollout undo deployment/contoso-logistics -n !NAMESPACE!
  exit /b 1
)

echo Waiting for the rollout
kubectl rollout status deployment/contoso-logistics -n !NAMESPACE!
if !ERRORLEVEL! neq 0 (
  echo Rollout did not complete
  echo Rollback kubectl rollout undo deployment/contoso-logistics -n !NAMESPACE!
  exit /b 1
)

echo Deployment status
kubectl get pods,svc,ingress -n !NAMESPACE!
echo.
echo Application URL
kubectl get ingress -n !NAMESPACE! -o jsonpath={.spec.rules[0].host}
echo.
echo Done deployed to namespace !NAMESPACE!
endlocal
