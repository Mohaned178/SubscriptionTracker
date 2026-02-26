# Personal Subscription & Financial Calendar Management Platform

A robust, Clean Architecture-based REST API designed for tracking recurring subscriptions, managing personal budgets, and providing financial insights. This platform empowers you to take control of your recurring expenses, organize tasks, and stay within your budget constraints.

## 🌟 What the Project Does (Features)

The project acts as a comprehensive financial backend system that handles:

- **Subscription Management**: Full CRUD operations for tracking various subscriptions with flexible billing cycles. Includes capabilities to pause, resume, cancel, and mark subscriptions as paid.
- **Task Management & Reminders**: Keep track of financial and general tasks with deadlines, completion statuses, and an integrated reminder system.
- **Budgeting & Categories**: Set financial limits and categorize expenses to maintain better control and visibility over your funds.
- **Tagging System**: Organize and filter your subscriptions effortlessly through customizable tags.
- **Background Jobs**: Automated processes (using Hangfire) to check for upcoming subscriptions, update billing dates, send reminders, calculate daily digests, and monitor budget limits.
- **Notifications**: Real-time app notifications regarding reminders and budget thresholds.
- **Analytics & Export**: Insights on expenses and the ability to export subscription data to CSV.

## ⚙️ Properties of the Project

- **Architecture**: Strictly follows Clean Architecture and CQRS principles, ensuring modularity, scalability, and maintainability.
- **Backend Framework**: ASP.NET Core (.NET 10.0)
- **Database**: SQL Server 2022 (via Entity Framework Core)
- **Background Processing**: Hangfire for resilient background job scheduling.
- **Security & Authentication**: Secure JWT-based authentication using ASP.NET Core Identity. Includes rate-limiting to protect against abuse.
- **API Standards**: Comprehensive OpenAPI/Swagger documentation, utilizing generic `ProblemDetails` for standard error responses.
- **Performance**: Provides response compression (Brotli & Gzip) for improved performance.
- **Cross-Origin Configuration**: Allowed origins configured for seamless integration with frontend frameworks (e.g., React on port 5173).

## 🚀 How to Run It

### Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/)
- [SQL Server](https://www.microsoft.com/sql-server/) (LocalDB or Express Edition)

### Backend Setup

1. **Navigate to the API directory**:

    ```bash
    cd src/SubTracker.API
    ```

2. **Configure App Settings** (`appsettings.json`):
    - Update the **Database Connection String** if you are not using `(localdb)\mssqllocaldb`.
    - If utilizing Google Auth, replace `YOUR_GOOGLE_CLIENT_ID_HERE` with your actual OAuth client ID.

3. **Apply Database Migrations**:

    ```bash
    dotnet ef database update
    ```

4. **Run the API**:

    ```bash
    dotnet run
    ```

    - The API will start at **<http://localhost:5003>**.
    - **Swagger Documentation**: [http://localhost:5003/swagger](http://localhost:5003/swagger)
    - **Hangfire Dashboard**: [http://localhost:5003/hangfire](http://localhost:5003/hangfire) (Requires Admin login)

### 🔑 Default Credentials

The database is seeded on startup with standard categories and a default admin account:

- **Admin User**: `Mohanad@admin.com`
- **Password**: `Mohaned123*`

## 📂 Project Structure

```text
Subscription Calendar Tracker/
├── src/
│   ├── SubTracker.API/            # ASP.NET Core Web API, Controllers, Middleware, Settings
│   ├── SubTracker.Application/    # Core Business Logic (CQRS commands/queries, interfaces)
│   ├── SubTracker.Domain/         # Core Entities, Enums, Exceptions
│   ├── SubTracker.Infrastructure/ # EF Core Context, Repositories, Background Jobs
└── Specs/                         # Project Documentation & Plans
```

## 📡 Endpoints

Below is an overview of the key API endpoints exposed by the platform controllers:

### Authentication (`/api/Auth`)

- `POST /register`: Register a new account.
- `POST /login`: Authenticate and receive a JWT.
- `POST /verify-email`: Verify users' email addresses.
- `POST /resend-confirmation`: Resend email confirmation link.
- `POST /forgot-password`: Initiate password reset flow.

### Subscriptions (`/api/Subscriptions`)

- `GET /`, `GET /{id}`: Retrieve all or specific subscriptions.
- `POST /`, `PUT /{id}`, `DELETE /{id}`: Create, update, or remove subscriptions.
- `PATCH /{id}/mark-paid`: Mark a specific subscription billing instance as paid.
- `POST /{id}/pause`, `POST /{id}/resume`, `POST /{id}/cancel`: Manage subscription states.
- `GET /calendar`: Get a calendar aggregate view of subscriptions.
- `GET /overdue`: Get all currently overdue subscriptions.

### Tasks (`/api/Tasks`)

- `GET /`, `GET /{id}`: Retrieve tasks.
- `GET /today`, `GET /upcoming`: Query tasks by timeframe.
- `POST /`, `PUT /{id}`, `DELETE /{id}`: Manage tasks.
- `PATCH /{id}/complete`, `PATCH /{id}/uncomplete`: Update task completion status.
- `POST /{id}/reminders`, `DELETE /{taskId}/reminders/{reminderId}`: Manage task-specific reminders.

### Budgets (`/api/Budgets`)

- `GET /`, `GET /overview`: Retrieve budgets and a summarized overview.
- `POST /`, `PUT /{id}`, `DELETE /{id}`: Manage personal budgets.

### Tags & Categories

- **Tags (`/api/Tags`)**: endpoints to manage tags, assign tags (`POST /subscriptions/{subscriptionId}/assign`), and remove tags.
- **Categories (`/api/Categories`)**: Standard CRUD endpoints for expense categorization.

### Notifications (`/api/Notifications`)

- `GET /`: List user notifications.
- `PUT /{id}/read`, `POST /mark-all-read`: Manage notification read states.
- `DELETE /{id}`: Delete a notification.
- `GET /preferences`, `PUT /preferences`: Manage notification settings.

### Profile & Dashboard

- **Profile (`/api/Profile`)**: View (`GET`), Update (`PUT`) user profile, and `POST /upload-picture` for avatars.
- **Dashboard (`/api/Dashboard/summary`)**: Get a high-level summary of financial status and tasks.

### Analytics & Export

- **Analytics (`/api/Analytics`)**: Endpoints serving analytical data and chart generation.
- **Export (`/api/Export/subscriptions/csv`)**: Export subscriptions to a CSV file.
- **Admin (`/api/Admin`)**, **Audit (`/api/Audit`)**: Administrative and auditing operations for platform managers.

## 🐛 Troubleshooting

- **Database Connection**: Verify your SQL Server instance is running. Ensure `appsettings.json` points to the correct instance.
- **Routing/CORS Issues**: Because CORS is configured for `http://localhost:5173`, make sure the frontend runs on the appropriate port, or update the `AllowedOrigins` in production settings.
- **Job Processing**: If background operations (like billing updates) aren't occurring, access `/hangfire` to ensure the server is actively polling and that jobs aren't failing.

## 📜 License

This project is licensed under the MIT License.
