Agenda Enterprise - Distributed Event Management System

This project is an Enterprise-grade, distributed microservices-like application built to ensure high availability, eventual consistency, and fault tolerance against transient errors.

The system handles contact management and asynchronous event processing (simulating a heavy background OCR text extraction workflow on attached documents).

🏗️ System Architecture \& Data Flow

The application is split into 3 major components that communicate asynchronously via a message broker:

Frontend (Angular 18+): A modern, reactive UI that securely communicates with the API.

Backend API (.NET 10 REST API): The entry point of the system. It rapidly saves the initial state to the database and delegates heavy tasks to the message queue.

Worker Service (.NET 10 Background Worker): An isolated asynchronous consumer responsible for background business logic (OCR text extraction).

🔄 Data Flow Lifecycle:

The user creates a new event via the Angular UI.

The API saves the event into PostgreSQL with a Pending status.

Utilizing MassTransit, the API publishes an EventCreatedEvent message to RabbitMQ.

The Worker Service consumes the message from the create-event-queue, simulates a heavy 5-second OCR processing delay, extracts text, updates the entity in Postgres, and flips the status to Processed.

The Angular frontend dynamically reflects the updated status directly from the database.

🛠️ Tech Stack \& Architecture Decisions (Design Patterns)

MassTransit \& RabbitMQ: Implemented for loose coupling between components. We utilized the Transactional Outbox \& Inbox Patterns provided by MassTransit to guarantee At-Least-Once Delivery and prevent message loss if the broker or DB goes down mid-transaction.

Polly \& Enterprise Resilience: The Worker is hardened against transient failures (e.g., database micro-outages). An Exponential Backoff with Jitter strategy (UseMessageRetry) is configured directly inside the MassTransit pipeline. The system automatically retries processing 3 times at increasing intervals (2s, 4s, 8s + random variation) before moving bad messages to the Dead Letter Queue (DLQ).

Idempotency (Idempotent Consumer): To avoid processing the same message twice due to network retries, the consumer validates the entity's current state. If the status is already Processed, it gracefully skips the duplicate message.

Clean Architecture: The .NET solution is strictly layered (Api, Infrastructure, Worker, Common Messages) to enforce a clean Separation of Concerns.

Security (JWT Authentication): Sensitive API endpoints are secured using JWT tokens, automatically appended by an Angular HttpInterceptor.

Database: PostgreSQL managed via Entity Framework Core (Code-First Migrations).

🚀 Local Setup \& Installation

1. Infrastructure (Docker)

Ensure Docker Desktop is running, then spin up the database and message broker containers:

# Start PostgreSQL and RabbitMQ

docker run -d --name postgres-agenda -e POSTGRES\_DB=AgendaDb -e POSTGRES\_USER=postgres -e POSTGRES\_PASSWORD=your\_password -p 5432:5432 postgres
docker run -d --name rabbitmq-agenda -p 5672:5672 -p 15672:15672 rabbitmq:3-management

docker run -d --name grafana-agenda -p 3000:3000 grafana/Grafana



RabbitMQ Management Dashboard: http://localhost:15672 (guest / guest)



Grafana Dashboard (Observability): http://localhost:3000 (admin / admin)



2. Backend API \& Migrations

Navigate to the Agenda.Api directory, apply the EF Core migrations, and start the API server:

dotnet ef database update --project ../Agenda.Infrastructure --startup-project .
dotnet run --urls "http://localhost:5238"



OpenAPI Document (JSON): http://localhost:5238/openapi/v1.json



API Documentation (Scalar UI): http://localhost:5238/scalar/v1



3. Background Worker

Open a new terminal inside the Agenda.Worker directory and start the consumer:

dotnet run



4. Frontend (Angular)

Navigate to the agenda-ui directory, install dependencies, and launch the client application:

npm install
ng serve --open



The app will automatically open at: http://localhost:4200

🎯 Chaos Engineering \& Resilience Testing

To demonstrate the architectural stability under load and infrastructure failure, the system was successfully tested against the following disaster scenario:

Event Triggered: An event is triggered from Angular. The Worker picks up the message and begins the 5-second OCR simulation.

Database Shutdown: During this window, the PostgreSQL container is manually stopped using:

docker stop postgres-agenda



Resilience Kick-in: Upon completing the OCR work, the Worker fails to execute SaveChangesAsync(). Instead of crashing, the Retry Policy (Polly/MassTransit) catches the exception and schedules an exponential backoff retry.

Database Recovery: The database container is spun back up using:

docker start postgres-agenda



Self-Healing Resolution: On the next automatic attempt, the Worker successfully commits the data, demonstrating a fully self-healing system.

