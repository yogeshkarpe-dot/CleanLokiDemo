# CleanLokiDemo

[![.NET 9](https://img.shields.io/badge/.NET-9-blue)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue)](https://www.docker.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A .NET 9 Web API demo project using **Serilog** for structured logging, with logs sent directly to **Grafana Loki**.  
Includes Swagger UI, in-memory data storage, and custom middleware.

---

## Table of Contents

- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
  - [1. Clone the Repository](#1-clone-the-repository)
  - [2. Start Loki and Grafana with Docker](#2-start-loki-and-grafana-with-docker)
  - [3. Configure Environment Variable (Optional)](#3-configure-environment-variable-optional)
  - [4. Restore Dependencies](#4-restore-dependencies)
  - [5. Run Web API](#5-run-web-api)
  - [6. View Logs in Grafana](#6-view-logs-in-grafana)
- [Project Structure](#project-structure)
- [Logging](#logging)
- [Useful Commands](#useful-commands)
- [License](#license)

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker](https://www.docker.com/get-started)
- [Git](https://git-scm.com/)

---

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/clean-loki-demo.git
cd clean-loki-demo
```

### 2. Start Loki and Grafana with Docker

Create a `docker-compose.yml` file in the project root with the following content:

<details>
<summary>docker-compose.yml</summary>

```yaml
version: '3.7'
services:
  loki:
    image: grafana/loki:latest
    ports:
      - "3100:3100"
    command: -config.file=/etc/loki/local-config.yaml

  grafana:
    image: grafana/grafana:latest
    ports:
      - "3000:3000"
    environment:
      - GF_SECURITY_ADMIN_PASSWORD=admin
    depends_on:
      - loki
```
</details>

Start the services:

```bash
docker compose up -d
```

- Loki will be available at `http://localhost:3100`
- Grafana will be available at `http://localhost:3000` (login: `admin` / `admin`)

### 3. Configure Environment Variable (Optional)

By default, the app sends logs to `http://localhost:3100`.  
To use a different Loki URL, set the `LOKI_URL` environment variable:

**Windows (PowerShell):**
```bash
$env:LOKI_URL="http://localhost:3100"
```

**Linux/macOS:**
```bash
export LOKI_URL="http://localhost:3100"
```

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Run the Web API

```bash
dotnet run --project src/WebApi
```

- The API will be available at `http://localhost:5000` (or as shown in the console).
- Swagger UI is available at `/swagger` in development mode.

### 6. View Logs in Grafana

1. Open Grafana at [http://localhost:3000](http://localhost:3000)
2. Add Loki as a data source (should auto-detect at `http://loki:3100`)
3. Use the "Explore" tab to query logs (e.g., `{app="clean-loki-demo"}`)

## Project Structure

- `src/WebApi` - Main Web API project
- `src/Application` - Application abstractions
- `src/Infrastructure` - In-memory data storage
- `src/Domain` - Domain entities

## Logging

- Uses Serilog for structured logging.
- Logs are sent directly to Grafana Loki (no Promtail required).

## Useful Commands

- Stop Docker services:  
  `docker compose down`

---

## License

MIT



