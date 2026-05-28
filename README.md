# Process Manager

Process Manager is a simple Windows Forms application developed in C# as part of an Operating Systems laboratory project. The application displays the list of currently running processes on a Windows system and allows the user to refresh the list or terminate a selected process by its PID.

## Features

- Displays all currently running processes
- Shows the process ID (PID) and executable name
- Allows selecting a process directly from the table
- Provides a refresh button to reload the process list
- Allows terminating a process by entering or selecting its PID
- Uses Windows API calls through `kernel32.dll`

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- Windows API / PInvoke
- Visual Studio

## Project Structure

```text
Process-Manager/
│
├── lab02_SO/
│   ├── Form1.cs              # Main form logic
│   ├── Form1.Designer.cs     # Windows Forms UI components
│   ├── Program.cs            # Application entry point
│   ├── WinApiClass.cs        # Windows API declarations
│   └── lab02_SO.csproj       # C# project file
│
├── lab02_SO.slnx             # Solution file
└── README.md
