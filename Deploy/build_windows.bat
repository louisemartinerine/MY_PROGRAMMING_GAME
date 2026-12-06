@echo off
echo ====================================================
echo  MIND QUEST: MASTER DEBUGGER - WINDOWS BUILD SCRIPT
echo ====================================================

if not exist "Deploy\Windows" mkdir "Deploy\Windows"

echo [1/3] Restoring and Compiling C# Solution...
dotnet build MindQuest.csproj --configuration Release
if %errorlevel% neq 0 (
    echo [ERROR] Dotnet build failed! Ensure .NET 8 SDK is installed.
    pause
    exit /b %errorlevel%
)

echo [2/3] Exporting Windows Binary via Godot...
godot --headless --export-release "Windows Desktop" "Deploy\Windows\MindQuest_MasterDebugger.exe"
if %errorlevel% neq 0 (
    echo [ERROR] Godot export failed! Ensure godot is in PATH or configure path in script.
    pause
    exit /b %errorlevel%
)

echo [3/3] Build Complete!
echo Executable located at: Deploy\Windows\MindQuest_MasterDebugger.exe
echo ====================================================
pause
