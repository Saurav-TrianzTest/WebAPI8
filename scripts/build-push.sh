#!/bin/bash
set -e
set -o pipefail

PROJECT_NAME="Contoso.Logistics"

sanitize_name() {
  echo "$1" | tr '[:upper:]' '[:lower:]' | tr -cs 'a-z0-9' '-' | sed 's/^-*//;s/-*$//'
}

sanitize_tag() {
  echo "$1" | tr '[:upper:]' '[:lower:]' | tr -cs 'a-z0-9._-' '-' | sed 's/^-*//;s/-*$//'
}

echo "========================================"
echo "  Build and push - Contoso Logistics"
echo "========================================"
echo
echo "Choose the registry:"
echo "  1) AWS ECR"
echo "  2) Docker Hub"
read -p "Enter choice (1 or 2): " REGISTRY_CHOICE
echo

if [ "$REGISTRY_CHOICE" = "1" ]; then
  read -p "Enter AWS region: " AWS_REGION
  read -p "Enter ECR registry URL (for example 123456789012.dkr.ecr.us-east-1.amazonaws.com): " REGISTRY_URL
  read -p "Enter ECR repository name: " ECR_REPO
elif [ "$REGISTRY_CHOICE" = "2" ]; then
  read -p "Enter Docker Hub username: " DOCKER_USERNAME
  read -s -p "Enter Docker Hub access token or password: " DOCKER_PASSWORD
  echo
  read -p "Enter Docker Hub repository (owner/repo): " DOCKER_REPO
else
  echo "ERROR: invalid registry choice '$REGISTRY_CHOICE' (expected 1 or 2)"
  exit 1
fi

read -p "Enter IMAGE_TAG (or press Enter for latest): " IMAGE_TAG
echo

IMAGE_NAME=$(sanitize_name "$PROJECT_NAME")
IMAGE_TAG=$(sanitize_tag "$IMAGE_TAG")
if [ -z "$IMAGE_TAG" ]; then
  IMAGE_TAG="latest"
fi

if [ "$REGISTRY_CHOICE" = "1" ]; then
  FULL_IMAGE_NAME="${REGISTRY_URL}/${ECR_REPO}:${IMAGE_TAG}"
  echo "Building ${FULL_IMAGE_NAME} (project name ${IMAGE_NAME})"
  docker build -f Dockerfile -t "$FULL_IMAGE_NAME" .
  echo "Logging in to AWS ECR (${REGISTRY_URL})"
  aws ecr get-login-password --region "$AWS_REGION" | docker login --username AWS --password-stdin "$REGISTRY_URL"
  echo "Creating ECR repository if it is missing"
  aws ecr describe-repositories --repository-names "$ECR_REPO" --region "$AWS_REGION" >/dev/null 2>&1 \
    || aws ecr create-repository --repository-name "$ECR_REPO" --region "$AWS_REGION"
else
  FULL_IMAGE_NAME="${DOCKER_REPO}:${IMAGE_TAG}"
  echo "Building ${FULL_IMAGE_NAME} (project name ${IMAGE_NAME})"
  docker build -f Dockerfile -t "$FULL_IMAGE_NAME" .
  echo "Logging in to Docker Hub"
  echo "$DOCKER_PASSWORD" | docker login --username "$DOCKER_USERNAME" --password-stdin
  unset DOCKER_PASSWORD
fi

echo "Pushing ${FULL_IMAGE_NAME}"
docker push "$FULL_IMAGE_NAME"
echo "Done: ${FULL_IMAGE_NAME}"
