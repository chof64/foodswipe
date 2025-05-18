# FoodSwipe

FoodSwipe is a web application that allows users to browse and like food recipes. It's built using ASP.NET Core and SQLite.

## Technologies Used

*   ASP.NET Core 9.0
*   Entity Framework Core (with SQLite)
*   Cookie Authentication
*   HTML, CSS, JavaScript

## Getting Started

Follow these instructions to get a copy of the project up and running on your local machine for development and testing purposes.

### Prerequisites

*   [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
*   A code editor like Visual Studio Code or Visual Studio

### Installation

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/your-username/foodswipe.git
    cd foodswipe
    ```

2.  **Restore .NET dependencies:**
    This command will restore the NuGet packages required for the project.
    ```powershell
    dotnet restore
    ```

3.  **Database Migrations:**
    The application uses Entity Framework Core for database management. To set up the database and apply migrations:
    ```powershell
    dotnet ef database update
    ```
    This will create a `foodswipe.db` file in the `database/` directory if it doesn't exist, and apply any pending migrations.

### Running the Application

1.  **Run the application:**
    ```powershell
    dotnet run
    ```
    This will start the web server. By default, the application will be accessible at `https://localhost:5001` or `http://localhost:5000`. The specific port can be found in the `Properties/launchSettings.json` file.

2.  **Open in your browser:**
    Navigate to the URL provided in the terminal output (e.g., `https://localhost:5001`).

## Project Structure

*   `Controllers/`: Contains the MVC controllers that handle incoming requests.
*   `Data/`: Contains the `ApplicationDbContext` for database interactions.
*   `database/`: Contains the SQLite database file (`foodswipe.db`).
*   `Migrations/`: Contains Entity Framework Core database migration files.
*   `Models/`: Contains the data models and view models.
*   `Views/`: Contains the CSHTML views for the application.
*   `wwwroot/`: Contains static assets like CSS, JavaScript, and images.
*   `Program.cs`: The main entry point of the application.
*   `foodswipe.csproj`: The project file containing project settings and dependencies.
