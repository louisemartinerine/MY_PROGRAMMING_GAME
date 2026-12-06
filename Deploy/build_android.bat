@echo off
echo ====================================================
echo  MIND QUEST: MASTER DEBUGGER - ANDROID APK BUILD SCRIPT
echo ====================================================

if not exist "Deploy\Android" mkdir "Deploy\Android"

echo [1/3] Compiling C# Engine for Android...
dotnet build MindQuest.csproj --configuration Release
if %errorlevel% neq 0 (
    echo [ERROR] Dotnet build failed!
    pause
    exit /b %errorlevel%
)

echo [2/3] Exporting Android APK via Godot...
godot --headless --export-release "Android" "Deploy\Android\MindQuest_MasterDebugger.apk"
if %errorlevel% neq 0 (
    echo [ERROR] Godot export failed! Ensure Android SDK and export templates are installed.
    pause
    exit /b %errorlevel%
)

echo [3/3] Android APK exported successfully!
echo APK located at: Deploy\Android\MindQuest_MasterDebugger.apk
echo ====================================================
pause
