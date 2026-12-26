# Deployment Guide — Contoso Logistics (Fleet module) to AWS EKS

This guide covers the containerization and deployment of **Contoso Logistics — Fleet API** (`Contoso.Logistics.Fleet.Api`), one of four independent ASP.NET Core 8 Web API modules in the `Contoso.Logistics` solution (Fleet, Shipments, Tracking, Billing). The containerization covers the Fleet module: it has no intra-solution dependencies (Fleet is the base module that Shipments calls), and it is the module the analysis report's single blocker names. The other three modules remain in the source tree and are not containerized by this package — they can be built and deployed the same way.

## Prerequisites and system requirements

- **Docker** (or a compatible registry build environment) — build and push the image.
- **AWS CLI** (`aws`) — used for ECR login, repository creation, and EKS kubeconfig.
- **kubectl** — used for the Kubernetes deployment.
- **eksctl** — optional, for creating the EKS cluster (see below).
- AWS credentials with permissions for ECR (`ecr:GetAuthorizationToken`, `ecr:DescribeRepositories`, `ecr:CreateRepository`, `ecr:BatchCheckLayerAvailability`, `ecr:GetDownloadUrlForLayer`, `ecr:PutImage`) and EKS (`eks:UpdateKubeConfig`, and RBAC for the namespace/deployment/service/ingress/secret).
- Local development machines: .NET 8 SDK (build only), and the SQL Server that the `ContosoLogistics` database lives on (reached through the `ConnectionStrings__FleetDb` environment variable — never hard-coded).
- Runtime image is `mcr.microsoft.com/dotnet/runtime:6.0`. The application is ASP.NET Core 8, so the build publishes it **self-contained** (`dotnet publish -c Release -r linux-x64 --self-contained true`); the runtime image only provides the OS layer, not the .NET 8 shared framework. The app listens on `http://+:8080` (non-root container).

## Local setup with Docker Compose

1. Start from the repo root. Set the connection string the container needs (the app reads the `ConnectionStrings:FleetDb` configuration key, which travels as the `ConnectionStrings__FleetDb` environment variable):

   ```bash
   export ConnectionStrings__FleetDb="Server=<your-server>;Database=ContosoLogistics;Integrated Security=True;TrustServerCertificate=True;Application Name=Contoso.Logistics.Fleet.Api"
   ```

2. Build and start:

   ```bash
   docker compose up --build
   ```

   The compose file runs one service (`contoso-logistics`): the Fleet API image, published on `8080` (`ASPNETCORE_URLS=http://+:8080`), with `ASPNETCORE_ENVIRONMENT=Production`, the logs volume (`contoso-logistics-logs`, mounted at `/app/logs`) and the `appsettings.json` configuration file mounted read-only (`./src/Modules/Fleet/appsettings.json`). Logs go to the container stdout/stderr as well.

3. Check the health endpoint from the host:

   ```bash
   curl http://localhost:8080/health
   ```

   `/health` is the module's existing health endpoint (`AddHealthChecks().AddDbContextCheck<FleetDbContext>()` + `MapHealthChecks("/health")`). It answers from start-up for as long as the process runs, on port 8080, and is what the Kubernetes probes use.

The compose service does **not** include a database. Fleet reaches SQL Server only through the environment variable above; each module reaches the other modules through `Modules__<Name>__BaseUrl` environment variables (not needed by Fleet, which is the base module).

## How to build and push

`scripts/build-push.sh` (Linux/macOS) and `scripts/build-push.bat` (Windows) run from the repository root and build `<registry>/<repo>:<tag>` with the root `Dockerfile`, with the build context `.`.

They ask, in order:

1. **Registry** — `1) AWS ECR` or `2) Docker Hub` (then only the chosen one's details):
   - AWS ECR: `AWS_REGION`, `REGISTRY_URL`, `ECR_REPO` — then the script logs in with `aws ecr get-login-password --region <region> | docker login --username AWS --password-stdin <registry-url>` and creates the repository when it is missing (`aws ecr describe-repositories ... || aws ecr create-repository ...`).
   - Docker Hub: `DOCKER_USERNAME`, `DOCKER_PASSWORD` (password entry, use a token), `DOCKER_REPO` — then `echo <password> | docker login --username <user> --password-stdin`.
2. **IMAGE_TAG** — left empty, it becomes `latest`.

The image name is sanitized from the project name (`contoso-logistics` — uppercase/punctuation runs collapse to a single hyphen, no hyphen at either end); tags are sanitized to lowercase alphanumerics plus `._-`. The full image name is built as `<registry>/<repo>:<tag>`, the image is built, then logged in, then pushed.

```bash
./scripts/build-push.sh     # Linux / macOS
scripts\build-push.bat      # Windows
```

Required tools: `docker` and the AWS CLI (for ECR) or just Docker (for Docker Hub).

## AWS EKS deployment

### Prerequisites

- An **EKS cluster** (for example via `eksctl`): see `cluster setup` below. The cluster must support the AWS Load Balancer Controller (for the ALB Ingress).
- `aws` credentials with EKS/ECR access (IAM permissions as listed in the prerequisites).
- `kubectl` installed and configured for the cluster.
- The AWS Load Balancer Controller installed in the cluster (the `ingress.yaml` uses `kubernetes.io/ingress.class: alb`).
- On Windows, the `.bat` deploy scripts invoke `sed` (Git for Windows, with its `sed.exe` on the PATH, or Git Bash).

### EKS cluster setup and kubectl configuration

Create the cluster (one option):

```bash
eksctl create cluster --name contoso-logistics --region us-east-1 \
  --nodegroup-name contoso-logistics-ng \
  --node-type t3.medium --nodes 2
```

Configure kubectl for the cluster:

```bash
aws eks update-kubeconfig --region <aws-region> --name contoso-logistics
kubectl cluster-info
```

### Deployment walkthrough

`scripts/deploy-image.sh` (Linux/macOS) and `scripts/deploy-image.bat` (Windows) deploy the image. They run from the repository root and ask for:

1. `AWS_REGION` and `CLUSTER_NAME` — then configure kubectl with `aws eks update-kubeconfig --region <region> --name <name>` and check the cluster with `kubectl cluster-info` (exiting on failure).
2. The image URI (full path with registry and tag).
3. The credential `ConnectionStrings__FleetDb` (read without echoing it where the shell can — `read -s`).

The script then:

1. Fills the `{{IMAGE_URI}}` and `{{NAMESPACE}}` placeholders in `kubernetes/deployment.yaml` with `sed -i.bak 's|{{IMAGE_URI}}|<value>|g'` and removes the `.bak` copy (the tag and variables are placeholders in the same file).
2. Applies `kubernetes/namespace.yaml`.
3. Creates the `contoso-logistics-secrets` Secret (`kubectl create secret generic contoso-logistics-secrets -n contoso-logistics --from-literal=ConnectionStrings__FleetDb="<value>" --dry-run=client -o yaml | kubectl apply -f -`) — one key per credential.
4. Applies `kubernetes/deployment.yaml`, `kubernetes/service.yaml` and `kubernetes/ingress.yaml` (in that order).
5. Waits for the rollout with `kubectl rollout status deployment/contoso-logistics -n contoso-logistics`.
6. Prints the pods, services and ingress (`kubectl get pods,svc,ingress -n contoso-logistics`) and the application URL from the ingress (`kubectl get ingress -n contoso-logistics -o jsonpath='{.spec.rules[0].host}'`).

Rollback instructions are printed for every failure; the canonical rollback is:

```bash
kubectl rollout undo deployment/contoso-logistics -n contoso-logistics
```

### The manifests

- **kubernetes/namespace.yaml** — namespace `contoso-logistics`, labeled `name: contoso-logistics`.
- **kubernetes/deployment.yaml** — Deployment `contoso-logistics` in that namespace, 2 replicas, labels `app: contoso-logistics`. The single container `contoso-logistics` uses image `{{IMAGE_URI}}` (filled in by the deploy script), listens on port 8080, and sets `ASPNETCORE_ENVIRONMENT=Production` and `ASPNETCORE_URLS=http://+:8080`. The connection string comes from `valueFrom.secretKeyRef` of `contoso-logistics-secrets` (key `ConnectionStrings__FleetDb`) — never a plain value. Resources: requests 250m CPU / 512Mi memory, limits 500m CPU / 1Gi memory. Liveness and readiness probes use `httpGet` on `/health` (port 8080) with intervals that fit the module's start-up time.
- **kubernetes/service.yaml** — Service `contoso-logistics-service`, type ClusterIP, port 80 (TCP) → target port 8080, selector `app: contoso-logistics`.
- **kubernetes/ingress.yaml** — Ingress `contoso-logistics-ingress` with the AWS Load Balancer Controller annotations (`kubernetes.io/ingress.class: alb`, `alb.ingress.kubernetes.io/scheme: internet-facing`) and a rule for `contoso-logistics.example.com` (`path: /`, `pathType: Prefix`) → the `contoso-logistics-service` on port 80.

## Configuration management and environment variables

The Fleet module reads:

| Variable | Meaning |
|---|---|
| `ConnectionStrings__FleetDb` | SQL Server connection string (`ConnectionStrings:FleetDb`). Comes from the `contoso-logistics-secrets` Secret in Kubernetes and from the shell environment in Docker Compose. Not stored in the image — the tracked `appsettings.json` ships an empty value and the environment variable sets it at run time. |
| `ASPNETCORE_ENVIRONMENT` | `Production` (also in the Dockerfile and the compose file). |
| `ASPNETCORE_URLS` | `http://+:8080` (all versions read this from `.NET 6+`; `ASPNETCORE_HTTP_PORTS` exists only from .NET 8 on and takes port numbers, never URLs). |

Environment-specific configuration (`appsettings.Development.json`) is development-only and uses a local SQL Server LocalDB connection with a trusted connection — no credentials. Plain values are not kept in the tracked files for the deployed path: the container's `appsettings.json` ships empty and is always overridden by the environment variable.

Other modules (Shipments, Tracking, Billing) additionally read `Modules__Fleet__BaseUrl` / `Modules__Shipments__BaseUrl` and (for Billing) the `Billing__Currency`, `Billing__TaxRate`, `Billing__PaymentTermsDays` settings — not used by Fleet.

## Security considerations and best practices

- **No plain values in the image**: the tracked `appsettings.json` values are empty; the environment variable (Docker Compose shell environment, `contoso-logistics-secrets` in Kubernetes) is the single source of truth.
- **Non-root container**: the image runs `USER app` (a dedicated system user), not root.
- **Health check without a shell**: no `curl`, `wget` or package manager is installed in the runtime stage; the platform probes `/health` directly.
- **TLS termination** at the ALB (internet-facing Ingress). The app itself listens on HTTP 8080 inside the cluster; the container is not exposed directly.
- **HTTPS redirection**: the host code uses `UseHttpsRedirection()`. With an HTTP-only container (and the ALB terminating TLS), the redirect is a no-op at the edge; if you serve HTTPS from the app directly, mount a certificate and map `ASPNETCORE_URLS` to `https://+:8081` plus `https_only` redirection.
- **Secrets**: never commit connection strings, tokens or passwords. Store them in Kubernetes secrets (or AWS Secrets Manager through the Secrets Store CSI Driver) and inject via `secretKeyRef`.
- **Container hardening**: the image contains no build tools (multi-stage), no package manager, and no `HEALTHCHECK` instruction (the platform owns the probe).
- **Rate limiting, authentication, rate headers**: the API gateway in front of the modules applies authentication and rate limiting — do not duplicate them here.

## .NET notes

- **Runtime settings and tuning**: the app runs on Kestrel (`ASPNETCORE_URLS=http://+:8080`). The .NET 8 garbage collector reads container memory limits automatically (`512Mi`–`1Gi` of limits per the Deployment). `DOTNET_RUNNING_IN_CONTAINER=true` is set so the runtime applies container-aware policies; `DOTNET_GCConserveMemory` / heap hard limits can be tuned further only with measurements. For Kestrel tuning beyond defaults, adjust `ASPNETCORE_Kestrel__Limits__MaxConcurrentConnections` and `ASPNETCORE_Kestrel__Limits__MaxConcurrentUpgradedConnections` through the platform's `env` injection.
- **Monitoring**: add Application Insights (or an equivalent APM/collector) per the module's `Program.cs` — this is not wired here and is not required by the containerization. Health and telemetry flow through `/health` and the gateway; log to stdout (the container does not write log files) — the logs volume is reserved for the module's own log output.
- **Culture and timezone**: `TZ=UTC` and `LANG=C.UTF-8` are pinned in the image so persistence and logs are UTC and unambiguous.
- **Signal handling**: the .NET 8 host listens for `SIGTERM` and shuts down gracefully (honors the container's stop grace period); no `STOPSIGNAL` override is used.

## Troubleshooting

- **Pods fail to start**: check `kubectl describe pod <pod> -n contoso-logistics` and `kubectl get events -n contoso-logistics`. Most fleet issues are the connection string: confirm the Secret key `ConnectionStrings__FleetDb` is present and points at a reachable SQL Server.
- **Healthcheck fails** (liveness/readiness): confirm the pod is listening on 8080 (`kubectl exec <pod> -- curl -v http://localhost:8080/health` — install curl in your local tooling; the container itself ships no probe tools). In the deployment the probe uses `/health` with `initialDelaySeconds` 20/5 and `failureThreshold` 6/3 — raise the start-up delay if the DB connection needs longer.
- **Service issues**: `kubectl describe svc contoso-logistics-service -n contoso-logistics` and confirm the selector (`app: contoso-logistics`) matches the pod labels.
- **Ingress problems**: `kubectl describe ingress contoso-logistics-ingress -n contoso-logistics` and check the ALB controller is installed; confirm the host `contoso-logistics.example.com` resolves to the ALB.

## Scaling and management

- **HPA**: for automatic scaling, add a HorizontalPodAutoscaler:

  ```yaml
  apiVersion: autoscaling/v2
  kind: HorizontalPodAutoscaler
  metadata:
    name: contoso-logistics-hpa
    namespace: contoso-logistics
  spec:
    scaleTargetRef:
      apiVersion: apps/v1
      kind: Deployment
      name: contoso-logistics
    minReplicas: 2
    maxReplicas: 6
    metrics:
      - type: Resource
        resource:
          name: cpu
          target:
            type: Utilization
            averageUtilization: 60
  ```

- **Rolling updates**: change the deployment's image or configuration and apply the manifest — the Deployment rolls out by default (Deployment `contoso-logistics` has 2 replicas and `RollingUpdate` strategy).
- **Rollbacks**: `kubectl rollout undo deployment/contoso-logistics -n contoso-logistics` (or `kubectl rollout status` to confirm). The deploy script prints this on failure.
