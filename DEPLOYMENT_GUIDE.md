# 🚀 Mind Quest: Master Debugger – Production Deployment Guide

This guide covers everything you need to build, test, and release Mind Quest on **Windows PC** and **Android Mobile**.

---

## 📋 Pre-Flight Checklist

| Target | Requirement | Verified |
| :--- | :--- | :---: |
| **C# Runtime** | .NET 8.0 SDK (`dotnet --version`) | [ ] |
| **Engine** | Godot 4 (.NET / Mono version) | [ ] |
| **IDE** | VS Code with C# Dev Kit & Godot Tools | [ ] |
| **Android SDK** | Android Build-Tools 34, Android Platform 34, JDK 17 | [ ] |
| **Firebase** | Project Created, Web API Key & Auth Enabled | [ ] |

---

## 🪟 Windows Desktop Build (.exe)

### Step 1: Check Export Template in Godot
1. Open Godot 4.
2. Click **Editor > Manage Export Templates**.
3. Ensure templates for Godot 4 (matching your version) are installed.

### Step 2: Build Release Binary
Open PowerShell in the project directory:
```powershell
cd "C:\Users\louise\.gemini\antigravity\scratch\mind-quest-godot"
.\Deploy\build_windows.bat
```
This script runs:
1. `dotnet build MindQuest.csproj --configuration Release`
2. `godot --headless --export-release "Windows Desktop" "Deploy\Windows\MindQuest_MasterDebugger.exe"`

The resulting folder contains:
- `MindQuest_MasterDebugger.exe`
- Embedded PCK asset package

---

## 📱 Android Build (.apk / .aab)

### Step 1: Configure Android SDK & OpenJDK 17
1. In Godot, go to **Editor > Editor Settings > Export > Android**.
2. Specify paths to:
   - **Android SDK Path**: typically `C:/Users/<Username>/AppData/Local/Android/Sdk`
   - **Java SDK (JDK 17) Path**: e.g., `C:/Program Files/Eclipse Adoptium/jdk-17...`

### Step 2: Generate Release Keystore (for Google Play Store)
Run the following keytool command (included with JDK):
```bash
keytool -v -genkey -v -keystore mindquest-release.keystore -alias mindquest -keyalg RSA -keysize 2048 -validity 10000
```
Place `mindquest-release.keystore` into `Deploy/Android/`.

### Step 3: Run Android Export Script
```powershell
.\Deploy\build_android.bat
```
The APK is saved to:
`Deploy/Android/MindQuest_MasterDebugger.apk`

To test directly on a connected Android phone via ADB:
```bash
adb install -r Deploy/Android/MindQuest_MasterDebugger.apk
```

---

## 🎮 Landscape Optimization & Touch Controls

- **Screen Orientation**: Hardcoded to `sensor_landscape` (`orientation=6`), enforcing landscape orientation across all devices.
- **Aspect Scaling**: `canvas_items` stretch mode with `keep` aspect ratio ensures pixel art remains sharp and crisp on 16:9, 18:9, and 20:9 mobile displays without distortion.
- **On-Screen Keyboard Handling**: The interactive `CodeEdit` control automatically responds to mobile virtual keyboards with auto-scroll and caret centering.
