# HNG Internship Stage 0: Dynamic Profile API

This project is a solution for the Stage 0 task of the HNG Internship backend track. It is a simple ASP.NET Core Web API that exposes a single endpoint to return a static user profile along with dynamic data: the current UTC time and a random cat fact fetched from an external API.

---

### Features

-   Returns a static user profile (name, email, stack).
-   Integrates with the [Cat Facts API](https://catfact.ninja/fact) to fetch a new fact on every request.
-   Provides the current timestamp in UTC (ISO 8601 format).
-   Containerized using **Docker** for consistent and reliable deployment.

---

### Tech Stack

-   **Backend:** ASP.NET Core Web API, C#
-   **Deployment:** Docker, PXXL

---

### API Endpoint

#### `GET /me`

Returns the user's profile information.

-   **URL:** `https://hng-stage-0-task.pxxl.click/api/me`
-   **Success Response (200 OK):**

```json
{
  "status": "success",
  "user": {
    "email": "youremail@example.com",
    "name": "Your Full Name",
    "stack": "ASP.NET Core, C#"
  },
  "timestamp": "2025-10-18T20:09:28.123Z",
  "fact": "A cat can’t climb head first down a tree because its claws are curved the wrong way."
}
```

---

### How to Run Locally

1.  **Clone the repository:**
    ```sh
    git clone [https://github.com/](https://github.com/)[YOUR_GITHUB_USERNAME]/[YOUR_REPO_NAME].git
    cd [YOUR_REPO_NAME]
    ```

2.  **Restore dependencies:**
    ```sh
    dotnet restore
    ```

3.  **Run the application:**
    ```sh
    dotnet run
    ```

The API will then be available at `http://localhost:5000` or a similar port.