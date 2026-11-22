# PRACTICAL 10 - CAMPUS STUDENT RECORDS REST API

## Requirements
- Windows 10/11 (x64 recommended)
- Visual Studio Community **2026**, with **ASP.NET and web development** workload
- **.NET 10 SDK** (usually selected by Visual Studio's workload; verify with `dotnet --list-sdks`)
- Internet only for installing Visual Studio and SDK; no SQL Server, SQL Express or NuGet packages are needed for the project.
- This project uses **net10.0**. Visual Studio 2022 cannot target net10.0 in the IDE.

> Microsoft has Visual Studio 2022 and 2026 products; there is no Visual Studio 2024 product. If you installed Visual Studio in 2024, check Help -> About Microsoft Visual Studio.

## First installation (skip if already installed)
1. Visit https://visualstudio.microsoft.com/downloads/ and download **Visual Studio Community 2026** (free for eligible individual use).
2. Run the Visual Studio Installer (usually `VisualStudioSetup.exe`).
3. On the **Workloads** tab, select **ASP.NET and web development**.
4. On **Individual components**, ensure the **.NET 10 SDK** is selected. Click **Install** or **Modify**.
5. Restart the PC if prompted. Launch Visual Studio and finish initial setup.
6. Optional verification: open a terminal/PowerShell and type `dotnet --list-sdks`; ensure a version beginning with `10.` appears.

## Extract and open
1. Download the zip in ChatGPT.
2. In File Explorer: right-click ZIP -> **Extract All...** -> choose Documents -> **Extract**.
3. Open the extracted `CampusStudentRecords_Practical10` folder.
4. Double-click `CampusStudentRecords.sln`. If Windows asks, choose **Visual Studio 2026**.
   Alternative: Visual Studio -> **Open a project or solution** -> select `CampusStudentRecords.sln`.
5. In **Solution Explorer** verify `CampusStudentRecords.Api` is visible. If the project is unloaded, right-click -> Reload Project. If asked to install .NET 10 components, let the installer add them.
6. Right-click `CampusStudentRecords.Api` -> **Set as Startup Project**.
7. On the toolbar, select the launch profile **http** (project profile). It uses `http://localhost:5068`.
8. Press **Ctrl + F5** (run without debugger) or **F5** (debug).
9. Allow Windows Defender firewall when asked for localhost access (private network only), or cancel if no prompt; localhost often needs no exception.
10. Your default browser should open `http://localhost:5068/`. If not, copy that URL into the browser manually.

## What you should see
- A blue sidebar and a student directory dashboard with **3 sample students**.
- Stats for total students, active students, and departments.
- A working **Add student** form, **Edit** and **Delete** actions, and a search/filter bar.
- All actions call REST endpoints; they are not hardcoded HTML-only responses.

## Test API endpoints
From the browser:
- http://localhost:5068/api/health
- http://localhost:5068/api/students
- http://localhost:5068/api/students/1
- http://localhost:5068/api/students/summary
- http://localhost:5068/api/students?semester=5

From Visual Studio:
1. Expand `CampusStudentRecords.Api` in Solution Explorer.
2. Open `CampusStudentRecords.http`.
3. Start the application with F5 or Ctrl+F5 and leave it running.
4. Above a `GET`/`POST`/`PUT`/`DELETE` request, click **Send Request** (if offered in your Visual Studio installation).
5. Review the JSON response and HTTP status shown in the response view.
6. Try GET list, POST create (201 Created), GET detail, PUT edit (200 OK), DELETE (204 No Content).
7. For failed validation, the provided invalid POST example returns 400. Submitting the same enrollment number twice returns 409 Conflict.

If the `.http` editor does not show Send Request, use the browser dashboard for CRUD or use curl in PowerShell:
`curl.exe http://localhost:5068/api/students`

## Where your data is stored
- The app automatically creates `CampusStudentRecords.Api/App_Data/students.json` on first request.
- Changes persist when you stop/restart. This is a local JSON file, not SQL Server.
- To reset to the 3 demonstration students, stop the server and delete `App_Data/students.json`, then start again.
- Do not commit private/student data to public GitHub repositories. The `.gitignore` ignores `App_Data/`.

## File map
- `Program.cs`: services, middleware ordering, and route mapping.
- `Models/StudentRecord.cs`: stored student entity.
- `Contracts/StudentRequest.cs`: validation and allowed request fields.
- `Controllers/StudentsController.cs`: REST methods and summary/filtering.
- `Repositories/IStudentRepository.cs`: persistence interface.
- `Repositories/JsonStudentRepository.cs`: local JSON CRUD and uniqueness checks.
- `Middleware/RequestAuditMiddleware.cs`: logs method/path/status/time and adds `X-Request-Id`.
- `Middleware/ApiErrorMiddleware.cs`: standardized 409/500 error responses.
- `Errors/DuplicateEnrollmentException.cs`: domain-specific error.
- `wwwroot/`: HTML/CSS/JavaScript dashboard.
- `CampusStudentRecords.http`: ready-to-send example HTTP requests.

## Troubleshooting
**SDK missing / NETSDK1045**: Open Visual Studio Installer -> Modify -> select .NET 10 SDK + ASP.NET and web development. Confirm Visual Studio 2026, not 2022.

**Project opens in Visual Studio 2022**: Install Visual Studio 2026; .NET 10 targets require VS 2026 or newer.

**Port 5068 is in use**: stop previous running instance. Alternatively change `applicationUrl` in `Properties/launchSettings.json` and the host in `.http`.

**Page not opening**: read the URL shown in the terminal/Output window; browse to it. Use Ctrl+F5, and ensure the selected profile is `http`.

**Files do not save**: ensure the extracted folder is writable (Documents/Desktop); avoid running directly from the zip. Check `App_Data` write permissions.

**Code appears with errors**: wait for solution loading/IntelliSense, try Build -> Rebuild Solution. Verify SDK with `dotnet --info`.

## Optional command-line launch
1. Open PowerShell in the folder containing `CampusStudentRecords.sln`.
2. Run `dotnet restore`.
3. Run `dotnet run --project .\CampusStudentRecords.Api\CampusStudentRecords.Api.csproj --launch-profile http`.
4. Visit `http://localhost:5068/`.
5. Press Ctrl+C to stop.

## Capture for your practical document
Take screenshots of (1) dashboard, (2) POST 201 Created, (3) GET list or filter, (4) PUT 200 OK, (5) DELETE 204 No Content, (6) middleware console logs. Paste them below the OUTPUTS heading in the accompanying Word file. Keep GitHub URL empty until you've pushed the solution to your own repository.
