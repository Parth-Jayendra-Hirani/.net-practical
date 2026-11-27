# PRACTICAL 11 — CAMPUSPILOT | Step-by-step Windows setup

## What you're building
CampusPilot is a Smart Campus Service Portal extension for **resource and equipment reservations**. It uses **ASP.NET Core MVC + Entity Framework Core + a local SQLite database + REST API**. It is intentionally different from the supplied sample's complaint/service-ticket application.

## 1. Required downloads
1. **Visual Studio Community 2026**: https://visualstudio.microsoft.com/downloads/
2. In **Visual Studio Installer > Workloads**, make sure **ASP.NET and web development** is checked.
3. In **Individual components**, make sure **.NET SDK** including **.NET 10 SDK** is installed.
4. Optional: Visual Studio has a built-in HTTP file editor. **No SQL Server, SSMS, XAMPP, Node.js, Python, Postman, or browser extension is required.**
5. **One NuGet library is used:** `Microsoft.EntityFrameworkCore.Sqlite` version `10.0.12`. Its dependency packages are downloaded automatically when Visual Studio restores packages. You do **not** need to install SQLite separately.

### Check the SDK
- Press **Win + R**, type `cmd`, press Enter.
- Enter `dotnet --list-sdks`.
- Confirm a version starting `10.0.` appears. If not, install the .NET 10 SDK via Visual Studio Installer or https://dotnet.microsoft.com/download/dotnet/10.0

## 2. Extract the ZIP
1. Right-click `Practical11_CampusPilot_Project.zip` in Downloads.
2. Select **Extract All...**.
3. Pick a location such as `Documents\Practical11_CampusPilot` and click **Extract**.
4. Open the extracted folder; locate **`CampusPilot.sln`** (solution file).
5. Keep the folder contents together; do not open just individual `.cs` files.

## 3. Open the project in Visual Studio 2026
1. Start Visual Studio 2026.
2. Choose **Open a project or solution**, navigate to the extracted folder, and open `CampusPilot.sln`.
3. If Visual Studio asks whether to trust this project, choose to trust it only after reviewing the included source code.
4. Wait for solution loading and **NuGet package restore**. Internet access is needed the first time to restore EF Core SQLite.
5. In **Solution Explorer** (View > Solution Explorer), find **`CampusPilot.Web`**.
6. Right-click `CampusPilot.Web` > **Set as Startup Project**.

## 4. Restore the only external NuGet package
The `CampusPilot.Web.csproj` already contains:
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.12" />
```
Restoration normally happens automatically. If it doesn't:
1. In Solution Explorer, right-click the **solution** `CampusPilot`.
2. Click **Restore NuGet Packages** (or use **Build > Restore NuGet Packages**).
3. Wait for Restore succeeded in **View > Output**, choosing **Package Manager** in the "Show output from" dropdown if necessary.
4. If necessary, open **Tools > NuGet Package Manager > Manage NuGet Packages for Solution**, verify source **nuget.org** is enabled in package settings, and retry restore.
5. Do not install Entity Framework 6 or .NET Framework 4.x packages for this .NET 10 project.

## 5. Build
1. Choose **Build > Build Solution** (shortcut **Ctrl + Shift + B**).
2. In **View > Output**, select **Build**.
3. Look for **Build succeeded** and **0 Error(s)**.
4. If the build fails, read the **first actual error** in Output/Error List (not only the last line). See troubleshooting below.

## 6. Run
1. In the toolbar, choose launch profile **`http`** next to the green triangle.
2. Press **Ctrl + F5** (start without debugging) or **F5** (start with debugging).
3. Visual Studio may open your default browser automatically.
4. If not, manually browse to **http://localhost:5176/**.
5. On the first run, an `App_Data/campuspilot.db` SQLite database is created automatically. Five campus resources are preloaded; no reservation is preloaded.
6. Keep Visual Studio/the terminal running while using the website. Press **Shift + F5** (or close the app console) to stop it.

## 7. Demonstrate the MVC website (take screenshots for the Word file)
1. On **Booking Dashboard**, see five resources and the counts (initially 0 bookings).
2. Click **Create reservation**.
3. Enter a full name and enrollment such as `CE26041`.
4. Select **Innovation Lab**.
5. Leave the start/end times suggested by the form (tomorrow, 10:00–11:00); enter a purpose longer than 8 characters.
6. Click **Submit reservation**. You return to the dashboard; status = **Pending**.
7. Try creating a second reservation for the **same resource and same time**: it should reject the booking with a conflict message (business rule).
8. On the dashboard, click **Approve** for the first record; status changes to **Approved**. Then click **Mark complete**; status becomes **Completed**.
9. Use **Search** and **Status Filter** to find records.
10. Save screenshots of dashboard, form, successful booking, conflict validation, and updated status. Insert them into your Word document under **Output:**.

## 8. Demonstrate the REST API in Visual Studio
1. Leave the application running in Visual Studio.
2. In Solution Explorer open `CampusPilot.Web > CampusPilot.http`.
3. Click **Send Request** above a request (if the HTTP editor is available).
4. Run requests in this order:
   - `GET http://localhost:5176/api/resources` — returns the five resources.
   - `GET http://localhost:5176/api/bookings` — returns the reservation list.
   - `POST http://localhost:5176/api/bookings` — creates a booking, typically `201 Created`.
   - Run identical POST again — expect **`409 Conflict`** from overlapping slot.
   - `GET http://localhost:5176/api/bookings/1` — fetch booking #1 (adjust ID to match POST).
   - `PATCH http://localhost:5176/api/bookings/1/status` with `Approved`, then `Completed` — expect `200 OK`.
5. The HTTP POST sample uses the date **2030-02-20**, so the example is still future-dated as of the course. You can change the date/time to any future availability.
6. API JSON field names are `campusResourceId`, `studentName`, `enrollmentNumber`, `purpose`, `startAt`, `endAt`.
7. If **Send Request** is unavailable, use PowerShell (`Invoke-RestMethod`) or VS's HTTP editor; no extra library is needed.

## 9. Project folder guide
```
CampusPilot.sln
CampusPilot.Web/
  CampusPilot.Web.csproj         .NET 10 project; NuGet reference
  Program.cs                     MVC + SQLite + startup and seeding
  Models/                        Resource, booking, form validation
  Data/                          Entity Framework DB context and seed
  Services/                      Booking rules + overlap detection
  Controllers/                   MVC page controller and REST controllers
  ViewModels/                    Dashboard display data
  Views/                          Razor pages and layout
  wwwroot/css/site.css           Complete responsive interface
  CampusPilot.http               REST request examples
  Properties/launchSettings.json Local HTTP port 5176
  appsettings.json               App logging
  App_Data/                      SQLite database (created on run)
```

## 10. Common fixes
- **NETSDK1045 / unsupported framework:** You don't have .NET **10 SDK**; install it and restart Visual Studio.
- **NU1101 / NU1301 / package restore failed:** Connect to Internet; verify NuGet source `https://api.nuget.org/v3/index.json`; try right-click solution > Restore NuGet Packages.
- **Port 5176 is in use:** In `Properties/launchSettings.json`, change `http://localhost:5176` to an unused port (e.g. 5177). Then update the `@host` line in `CampusPilot.http` and browser URL.
- **404 on /**: Set `CampusPilot.Web` as startup project and reopen `http://localhost:5176/`.
- **No resources or old schema error:** Stop the app; delete `CampusPilot.Web/App_Data/campuspilot.db` (this erases bookings), and restart. Database and resource catalog are recreated.
- **HTTPS browser warning:** Use the `http` launch profile and **http** URL as documented; this is a local classroom demo only.
- **Build succeeded but database locked:** Stop any duplicate running instance, then retry.

## 11. Upload to GitHub and finish the Word report
1. Create a new empty GitHub repository (e.g. `campuspilot-practical11`).
2. From the project root, commit and push the source (do not include the generated `bin`, `obj`, `.vs` folders or `App_Data/*.db`; `.gitignore` already excludes these).
3. Copy your repository URL into the empty **GitHub URL:** field in the Word report.
4. Insert your real screenshots into the empty **Output:** section.

## Architecture and scope
`Browser/Razor MVC` → `ResourceBookingsController` → `BookingService` → `CampusDbContext/SQLite`.
`REST HTTP /api/bookings` → `BookingsApiController` → **same** `BookingService` → **same** database.
`GET /api/resources` → `ResourcesApiController` → SQLite.

**Note on security:** This is an educational, single-user demonstration app. Buttons to approve/decline are openly available; authorization, identities, and simultaneous-request locking are outside scope. Do not deploy as an actual campus system without addressing these issues.

**Source files are editable; no prebuilt executable is included.** Open and build the solution in Visual Studio 2026 with .NET 10 installed.
