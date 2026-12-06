# 🎮 MIND QUEST: MASTER DEBUGGER
> *The Complete Cyberpunk Pixel-Art Educational RPG & Real Debugging Simulator*

Built with **Godot 4 (.NET / C#)**, **VS Code**, and **Firebase**.

---

## 🌟 Overview & Architecture

Mind Quest is an educational RPG designed to teach **Critical Thinking, Problem Solving, Real Debugging, and Programming Logic** through interactive code repair—**no multiple-choice shortcuts**.

```
mind-quest-godot/
├── .vscode/                 # VS Code launch tasks, settings & extension recommendations
│   ├── launch.json          # F5 Godot Debugging configuration
│   ├── tasks.json           # Dotnet build task
│   ├── settings.json        # Godot executable binding
│   └── extensions.json      # C# Dev Kit & Godot Tools
├── Assets/
│   └── Shaders/             # Pixel CRT scanlines, chromatic aberration, vignette
├── Data/
│   └── missions_database.json # Curated and generated 2000+ mission presets
├── Deploy/
│   ├── build_windows.bat    # Automated Windows .exe compilation & export
│   └── build_android.bat    # Automated Android .apk compilation & export
├── Scenes/
│   └── Main.tscn            # Master Godot Scene (HUD, Screens, CRT shader)
├── Scripts/
│   ├── Account/             # Feature 1: Account registration, Firebase OAuth, login
│   ├── Character/           # Feature 2: 20+ Hairstyles, eyes, outfits, modular pixel layers
│   ├── Progression/         # Feature 3, 9, 11: 1500 Levels, Kingdoms, World Map, Achievements
│   ├── Missions/            # Feature 4, 6: 2000+ Quests, Main/Side/Daily, Progressive difficulty
│   ├── Debugging/           # Feature 5: Real Code Editor, AST Validator, Test Runner
│   ├── SkillTree/           # Feature 7: RPG Skill Tree (Variable Tracker, Syntax Scanner, etc.)
│   ├── Inventory/           # Feature 8: Debug Crystals, Logic Potions, XP Potions, Scrolls
│   ├── Equipment/           # Feature 10: Basic Keyboard to Debugger Core
│   ├── Dialogue/            # Feature 12: NPC Dialogue (Elder Compiler, Oracle, Guardian, Architect)
│   ├── Boss/                # Feature 13: Java Bug Emperor, Shadow Serpent, Ultimate Bug King
│   ├── Core/                # Feature 14, 15: GameManager, Encrypted Local & Cloud Save System
│   └── UI/                  # UIManager coordinating all landscape screens
├── export_presets.cfg       # Production export presets for Windows Desktop & Android APK
├── MindQuest.csproj         # C# project targeting net8.0 with Godot.NET.Sdk
└── project.godot            # Godot 4 project configuration (Landscape 1280x720)
```

---

## 🛠️ Step-by-Step Setup in VS Code

### Step 1: Install Required Prerequisites (One-Time)
1. **.NET 8.0 SDK**:
   - Download and install the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
   - Verify by running `dotnet --version` in terminal.
2. **Godot 4 .NET (C# version)**:
   - Download **Godot Engine - .NET** (e.g. `Godot_v4.3-stable_mono_win64.zip`) from [godotengine.org](https://godotengine.org/download).
   - Extract to `C:\Program Files\Godot\` or your preferred tools folder.
3. **VS Code Extensions**:
   - Open VS Code.
   - Install **C# Dev Kit** (or **C#** by Microsoft).
   - Install **Godot Tools** (by geequlim).

### Step 2: Open Project in VS Code
Open your terminal or command prompt and run:
```bash
code "C:\Users\louise\.gemini\antigravity\scratch\mind-quest-godot"
```
Or open VS Code, click **File > Open Folder**, and select `mind-quest-godot`.

### Step 3: Configure Godot Path in VS Code
In `.vscode/settings.json`, confirm the path points to your `Godot_v4.*_mono_win64.exe`:
```json
{
  "godotTools.editorPath.godot4": "C:/Program Files/Godot/Godot_v4.3-stable_mono_win64/Godot_v4.3-stable_mono_win64.exe"
}
```

### Step 4: Run & Debug with F5
- Press **F5** (or click **Run > Start Debugging**).
- VS Code automatically compiles the C# solution using `dotnet build` and launches Godot!

---

## ☁️ Firebase Cloud Setup

1. Go to the [Firebase Console](https://console.firebase.google.com/) and create a project (e.g. `mind-quest-debugger`).
2. Go to **Project Settings > General** and copy your **Web API Key**.
3. Go to **Authentication > Sign-in method**:
   - Enable **Email/Password**.
   - Enable **Google** (for optional shortcut login).
4. Go to **Firestore Database** and create a database in **Test mode** (or standard rules).
5. Open `Scripts/Core/FirebaseService.cs` and replace the placeholder API key:
   ```csharp
   public static string WebApiKey { get; set; } = "AIzaSyYOUR_ACTUAL_FIREBASE_KEY";
   public static string ProjectId { get; set; } = "your-firebase-project-id";
   ```
*(Note: If no Firebase key is entered, Mind Quest automatically runs in offline encrypted local save mode!)*

---

## 🚀 Building & Deploying

### Deploying for Windows (.exe)
1. Run the included build script:
   ```bash
   cd "C:\Users\louise\.gemini\antigravity\scratch\mind-quest-godot"
   .\Deploy\build_windows.bat
   ```
2. Your standalone executable and game data will be in `Deploy/Windows/MindQuest_MasterDebugger.exe`.

### Deploying for Android (.apk)
1. In Godot, install **Android Build Template** via **Project > Install Android Build Template**.
2. Run the build script:
   ```bash
   cd "C:\Users\louise\.gemini\antigravity\scratch\mind-quest-godot"
   .\Deploy\build_android.bat
   ```
3. Your installer will be in `Deploy/Android/MindQuest_MasterDebugger.apk`.
