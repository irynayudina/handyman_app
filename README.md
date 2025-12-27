## Handyman Marketplace – Orders & Payment Webhook

Small demo app that lets you create “orders” and simulate a payment provider calling a secure webhook to mark an order as paid.

- **Backend**: .NET 8 Minimal API + EF Core (SQLite) + SignalR
- **Frontend**: React (Vite) + Material UI, auto-updates via SignalR

No authentication is required **except** the payment webhook (API key header).

## Deployment

### Prerequisites

- **Docker Desktop** (or another Docker Engine) with **Docker Compose** available
- **Ports available** on your machine: `3000` and `8080`

### Required environment variables

Create a `.env` file in the repository root (same folder as `docker-compose.yml`):

```env
WEBHOOK_API_KEY="dev-webhook-key"
```

This value is required by the payment webhook. Requests to the webhook must include the same key in the `X-Webhook-Key` header.

### To start the system using Docker Compose

From the repository root:

```bash
docker compose up
```

What this does:

- Builds and runs the **API** container (ASP.NET Core on port `8080` inside the container)
- Builds and runs the **web** container (nginx serving the React build on port `80` inside the container)
- Creates a named Docker volume to persist the SQLite database for the API

### Exposed ports (and why these ports are exposed)

Docker Compose maps container ports to your machine so you can access the app in a browser and call the API locally:

- **Frontend**: `http://localhost:3000`
  - Docker mapping: `3000` (your machine) → `80` (nginx in the web container)
  - Reason: `3000` is a common local dev port and avoids privileged ports like `80` that may require elevated permissions or be in use.
- **Backend**: `http://localhost:8080`
  - Docker mapping: `8080` (your machine) → `8080` (ASP.NET Core in the API container)
  - Reason: `8080` is a common “non-conflicting HTTP” port for local development; the API is also exposed directly for debugging and Swagger.
  - Swagger UI: `http://localhost:8080/swagger` (the backend root `/` redirects here)

Important: the web container reverse-proxies both `/api/*` and `/hubs/*` to the backend, so the browser uses a **single origin** (no CORS setup needed).

### To test the application

1) Open the UI at `http://localhost:3000`.

2) Create an order using the form.

3) Move an order from **New** → **InProgress** using the UI button.

4) Mark an order as paid by calling the webhook:

- Obtain the order ID  either from the network response shown in your web browser after creating an order (or from the initial orders request when the page reloads). Alternatively, you can find it using Swagger by calling `GET /api/orders`.
- Send the webhook request (replace `PUT-ORDER-ID-HERE` with the `id` of th order):

```bash
curl -X POST http://localhost:8080/api/webhooks/payment \
  -H "Content-Type: application/json" \
  -H "X-Webhook-Key: dev-webhook-key" \
  -d '{ "orderId": "PUT-ORDER-ID-HERE" }'
```

Expected result:

- The webhook returns `200 OK` with the updated order.
- The UI updates automatically to **Paid** (the backend broadcasts `OrderUpdated` over SignalR at `/hubs/orders`).

## Architecture and design decisions

- **Order lifecycle**: `New` → `InProgress` → `Paid`
  - UI can move `New` → `InProgress` (endpoint: `POST /api/orders/{orderId}/in-progress`)
  - Webhook can mark `New` or `InProgress` as `Paid` (endpoint: `POST /api/webhooks/payment`)
  - Webhook is **idempotent**: if an order is already `Paid`, calling the webhook again returns `200 OK` without changing the status further.
- **State propagation**: the backend broadcasts `OrderUpdated` via SignalR; the UI subscribes and updates the list without polling.
- **Persistence**: SQLite file stored at `/data/app.db` inside the API container and mounted as a Docker named volume (`api-data`).
- **Networking**: nginx reverse-proxies `/api/*` and `/hubs/*` to the backend, so the browser talks to a single origin (`http://localhost:3000`).
