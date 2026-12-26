@echo off
setlocal enabledelayedexpansion

set "PROJECT_NAME=Contoso.Logistics"

echo ==================================================
echo   Build and push - Contoso Logistics
echo ==================================================
echo.
echo Choose the registry
echo   1) AWS ECR
echo   2) Docker Hub
set /p "REGISTRY_CHOICE=Enter choice (1 or 2): "

if "!REGISTRY_CHOICE!"=="1" (
  set /p "AWS_REGION=Enter AWS region: "
  set /p "REGISTRY_URL=Enter ECR registry URL: "
  set /p "ECR_REPO=Enter ECR repository name: "
)
if "!REGISTRY_CHOICE!"=="2" (
  set /p "DOCKER_USERNAME=Enter Docker Hub username: "
  set /p "DOCKER_PASSWORD=Enter Docker Hub access token or password: "
  set /p "DOCKER_REPO=Enter Docker Hub repository (owner/repo): "
)
if not "!REGISTRY_CHOICE!"=="1" (
  if not "!REGISTRY_CHOICE!"=="2" (
    echo ERROR Invalid registry choice
    exit /b 1
  )
)

set /p "RAW_TAG=Enter IMAGE_TAG (blank for latest): "
set "SAN_TAG="
powershell -NoProfile -Command "$t = '!RAW_TAG!'.Trim().ToLower() -replace '[^a-z0-9._-]+','-'; $t = $t.Trim('-'); Set-Content -Path _tag_sanitize.tmp -Value $t -Encoding ascii -NoNewline"
set /p SAN_TAG=<_tag_sanitize.tmp
if exist _tag_sanitize.tmp del _tag_sanitize.tmp
if "!SAN_TAG!"=="" (set "SAN_TAG=latest")

set "IMAGE_NAME=contoso-logistics"
if "!REGISTRY_CHOICE!"=="1" (
  set "FULL_IMAGE_NAME=!REGISTRY_URL!/!ECR_REPO!:!SAN_TAG!"
)
if "!REGISTRY_CHOICE!"=="2" (
  set "FULL_IMAGE_NAME=!DOCKER_REPO!:!SAN_TAG!"
)

echo Building !FULL_IMAGE_NAME!
docker build -f Dockerfile -t "!FULL_IMAGE_NAME!" .
if !ERRORLEVEL! neq 0 (
  echo Docker build failed
  exit /b 1
)

if "!REGISTRY_CHOICE!"=="1" (
  echo Logging in to AWS ECR
  aws ecr get-login-password --region !AWS_REGION! | docker login --username AWS --password-stdin !REGISTRY_URL!
  if !ERRORLEVEL! neq 0 (
    echo ECR login failed
    exit /b 1
  )
  aws ecr describe-repositories --repository-names !ECR_REPO! --region !AWS_REGION! >nul 2>&1
  if !ERRORLEVEL! neq 0 (
    echo Creating ECR repository
    aws ecr create-repository --repository-name !ECR_REPO! --region !AWS_REGION!
    if !ERRORLEVEL! neq 0 (
      echo ECR repository creation failed
      exit /b 1
    )
  )
)
if "!REGISTRY_CHOICE!"=="2" (
  echo Logging in to Docker Hub
  echo !DOCKER_PASSWORD! | docker login --username !DOCKER_USERNAME! --password-stdin
  if !ERRORLEVEL! neq 0 (
    echo Docker Hub login failed
    exit /b 1
  )
)

echo Pushing !FULL_IMAGE_NAME!
docker push !FULL_IMAGE_NAME!
if !ERRORLEVEL! neq 0 (
  echo Docker push failed
  exit /b 1
)
echo Done !FULL_IMAGE_NAME!
endlocal
