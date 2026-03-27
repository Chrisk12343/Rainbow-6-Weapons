 Rainbow Six Weapons

A Windows Forms application for viewing Rainbow Six weapon and map information.

## Overview

This project is a .NET 8 Windows Forms application that launches a graphical interface for browsing weapons and maps related to Rainbow Six. It includes multiple forms and uses SQLite packages for data access.

## Prerequisites

- .NET 8 SDK
- Windows-compatible environment for WinForms applications

## Build and Run

From the repository root:

```bash
dotnet build
dotnet run --project RainbowSix.csproj
```

## Project Structure

- `RainbowSix.csproj` - .NET project file
- `Program.cs` - application entry point
- `Weapons.cs`, `Maps.cs`, `Form1.cs` - Windows Forms UI classes
- `*.Designer.cs` and `*.resx` - designer-generated UI files and resources

## Dependencies

- `System.Data.SQLite`
- `System.Data.SQLite.Core`

## Notes

This project is designed to run on Windows because it uses Windows Forms (`UseWindowsForms=true`).
