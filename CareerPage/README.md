# CareerPage Project

This project is a full-stack application for a company's career page, built with Angular on the frontend and .NET 8 with PostgreSQL on the backend.

## Project Requirements

- **Frontend:** Angular
- **Backend:** .NET 8
- **Database:** PostgreSQL

## Backend Setup (.NET)

### Prerequisites

- .NET 8 SDK
- PostgreSQL (running locally or accessible)

### Instructions

1.  **Configure Database Connection:**
    -   Open `src/CareerPage.API/appsettings.json`.
    -   Update the `DefaultConnection` string to point to your PostgreSQL instance. The default is configured for a local instance with standard credentials.
    "ConnectionStrings": {
      "DefaultConnection": "Host=localhost;Port=5432;Database=CareerPageDb;Username=postgres;Password=password"
    }
2.  **Restore Dependencies:**
    -   Navigate to the root directory of the solution (where `CareerPage.sln` is located).
    -   Run the following command:
    dotnet restore
3.  **Apply Migrations & Run the API:**
    -   Navigate to the API project directory:
    cd src/CareerPage.API
    -   The application is configured to automatically apply Entity Framework migrations and seed the database on startup.
    -   Run the API using the following command:
    dotnet run
4.  **Verify API:**
    -   The API will be available at `http://localhost:5000` and `https://localhost:5001`.
    -   You can access the Swagger UI for API documentation at `https://localhost:5001/swagger`.

## Frontend Setup (Angular)

### Prerequisites

- Node.js and npm (or yarn)
- Angular CLI (`npm install -g @angular/cli`)

### Instructions

1.  **Navigate to Frontend Directory:**
    -   From the root of the project, navigate to the Angular application directory:
    cd angular-app 
    *(Note: The Angular project is generated inside a folder named `angular-app` in the root directory)*

2.  **Install Dependencies:**
    -   Run the following command to install all the necessary packages:
    npm install
3.  **Run the Development Server:**
    -   Start the Angular development server:
    ng serve
4.  **Access the Application:**
    -   Open your browser and navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

## API Endpoints

The backend provides the following main endpoints:

-   `GET /api/jobs`: Retrieves a list of all available jobs.
    -   Query Parameters: `keyword`, `location`, `function` for filtering.
-   `GET /api/jobs/{id}`: Retrieves the details for a specific job.
-   `POST /api/candidates/start`: Starts the application process by sending a verification code (simulated).
-   `POST /api/candidates/verify`: Verifies the OTP code.