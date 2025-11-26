# data-assignment --- Semantic Kernel + Gemini + SQL Generator API

This project is a **.NET 8 Web API** that integrates:

-   **Google Gemini (via Semantic Kernel)**
-   **SQL generation (NLQ → SQL)**
-   **Database execution using SQLite**
-   **Natural-language answers from SQL results**

It exposes **three APIs**:

1.  `/api/query` --- Ask a natural-language question → get SQL → execute
    → return final answer\
2.  `/api/generateSql` --- Convert natural-language question → SQL only\
3.  `/api/sql-to-response` --- Execute SQL → convert result → natural
    language

------------------------------------------------------------------------

## Project Structure

    data_assignment/
    │
    ├── Controllers/
    │   ├── KernalController.cs
    │   └── WeatherForecastController.cs
    │
    ├── Data/
    │   ├── database.sqlite
    │   ├── database.sqlite-journal
    │   └── DatabaseService.cs
    │
    ├── Models/
    │   ├── QueryRequest.cs
    │   └── QueryResponse.cs
    │
    ├── Services/
    │   └── KernalService.cs
    │
    ├── appsettings.json
    ├── Program.cs
    └── WeatherForecast.cs

------------------------------------------------------------------------

## Features

### ✔ NLQ → SQL Conversion

Uses **Semantic Kernel + Gemini** to convert natural-language text into
SQL queries.

### ✔ SQL Execution (SQLite)

Executes SQL against `database.sqlite`.

### ✔ SQL → Natural Language Explanation

Returns human-readable responses based on SQL results.

### ✔ Clean Modular Architecture

-   `KernalService` → AI logic\
-   `DatabaseService` → DB logic\
-   `KernalController` → API routing

------------------------------------------------------------------------

## Configuration

Add your Gemini API key in `appsettings.json`:

``` json
{
  "GoogleAI": {
    "ApiKey": "YOUR_API_KEY"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=Data/database.sqlite"
  }
}
```

------------------------------------------------------------------------

## API Endpoints

### 1️⃣ POST `/api/generateSql`

Converts natural language → SQL

**Request**

``` json
{
  "question": "Who won the most matches in 2015?"
}
```

**Response**

``` json
{
  "sql": "SELECT winner, COUNT(*) AS wins FROM matches WHERE year = 2015 GROUP BY winner ORDER BY wins DESC LIMIT 1;"
}
```

------------------------------------------------------------------------

### 2️⃣ POST `/api/sql-to-response`

Executes SQL and returns natural-language answer

**Request**

``` json
{
  "sql": "SELECT * FROM players LIMIT 5;"
}
```

**Response**

``` json
{
  "answer": "Here are the first 5 players from the database."
}
```

------------------------------------------------------------------------

### 3️⃣ POST `/api/query`

Full pipeline: Question → SQL → Execute → Natural Language Answer

**Request**

``` json
{
  "question": "How many players are from India?"
}
```

**Response**

``` json
{
  "answer": "There are 17 players from India."
}
```

------------------------------------------------------------------------

## Running the Project

    dotnet restore
    dotnet build
    dotnet run

Open Swagger:

    https://localhost:7193/swagger

------------------------------------------------------------------------

## Technologies Used

-   .NET 8\
-   C#\
-   Semantic Kernel\
-   Google Gemini\
-   SQLite\
-   Swagger / Swashbuckle

------------------------------------------------------------------------

## License

MIT License
