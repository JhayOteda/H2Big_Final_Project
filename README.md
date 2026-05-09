# H2BIG
This is the web portal for H2BIG, rebuilt in ASP.NET Core to replace the old WinForms version. 

## Running the system on another device
Setting this up on a new machine is pretty straightforward. You just need to handle the .NET environment and the MySQL database.

### Prerequisites (Windows Setup)
If you're on a new Windows machine, here's the easiest way to get everything ready:

1. **.NET 8 SDK**
   - Go to the [.NET 8 Download page](https://dotnet.microsoft.com/download/dotnet/8.0).
   - Look for **"SDK 8.0.xxx"** and download the **x64 installer** for Windows.
   - Run the `.exe` and follow the prompts.

2. **MySQL Server**
   - Download the [MySQL Installer](https://dev.mysql.com/downloads/installer/).
   - Choose the "Developer Default" or just "Server only" and "Workbench". 
   - During setup, set your `root` password. Keep this handy for the `appsettings.json` later.
   - *Tip: If you prefer phpMyAdmin, you can install XAMPP instead, which includes both MySQL and phpMyAdmin.*

3. **Entity Framework Tools**
   - Once .NET is installed, open PowerShell or CMD and run:
     ```bash
     dotnet tool install --global dotnet-ef
     ```

### Dependencies
The project uses the following main libraries, which will be installed automatically during the build process:
- **Pomelo.EntityFrameworkCore.MySql**: For MySQL database connectivity.
- **Microsoft.EntityFrameworkCore.Design**: Tools for database migrations.
- **BCrypt.Net-Next**: For secure password hashing.

### Setup steps
1. **Clone the project.** 
3. **Restore dependencies.** Open a terminal in the `H2BIG.Web` folder and run:
   ```bash
   dotnet restore
   ```
   This downloads all the NuGet packages listed above.
3. **Database setup.** You have two options for the database:
   - **Option A (The "Pro" way):** Create a database called `h2big_db` and run `dotnet ef database update` in the terminal.
   - **Option B (phpMyAdmin):** Create a database called `h2big_db` in phpMyAdmin, then click **Import** and select the `h2big_db.sql` file located in the root of this project.
4. **Update credentials.** Open `H2BIG.Web/appsettings.json`. If you're using XAMPP, the default `user=root;password=;` is already set. Otherwise, update it to match your local MySQL setup.
5. **Final check.** If you used Option B, you don't need to run migrations. If you used Option A and `dotnet ef` isn't recognized, run `dotnet tool install --global dotnet-ef` first.
6. **Launch.** From the `H2BIG.Web` folder, run `dotnet run` and you're good to go.

The terminal will tell you which local URL it's running on (usually `https://localhost:7000` or `7148`).

## Database script
If you just want to see the queries or import the schema manually, I've generated a [h2big_db.sql](./h2big_db.sql) file in the root folder. This includes all the table structures and a default admin user to get you started.
