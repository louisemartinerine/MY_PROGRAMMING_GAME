# MIND QUEST: World 6 – Debugging Zone 🧠⚡

> *"Find the Bug. Understand the Error. Fix the Logic."*
> **Think. Debug. Achieve!**

A full-featured cyberpunk pixel-art educational debugging game built for vibe coders. Faithfully constructed directly from the game design blueprint for **World 6: Debugging Zone**.

---

## 🎮 Features Included

### 1. 🗺️ Interactive Cyberpunk World Map (HTML5 Canvas Engine)
- **Pixel-Art Cyber Cityscape**: Glowing neon skyscrapers, futuristic highways, and flying sky-cars.
- **Holographic Brain Temple**: Towering centerpiece with pulsing neon brain monument.
- **Dynamic Platform Network**: 6 floating circuit platforms connected by pulsating electrical energy cables.
- **Animated Pixel Character**: The hero in the red hoodie, blue jeans, and sneakers features idle breathing, walking/traveling between platforms, and victory fist-pump celebrations.
- **Click-to-Travel**: Click on any unlocked platform to travel and load that mission.

### 2. ⚡ Dynamic Interactive Flowchart
- Faithfully reproduces the 10-step debugging flowchart from the game design blueprint:
  1. **Start**
  2. **Enter Debugging Zone (World 6)**
  3. **Select a Mission (Syntax, Logic, Runtime, etc.)**
  4. **Read the Problem (Code + Instructions)**
  5. **Choose a Solution Method (Dry Run, Trace Code, Find Bug, Test Case)**
  6. **Apply the Fix (Edit Code / Choose Answer)**
  7. **Run & Test the Solution**
  8. **Is it Correct? (Decision Diamond)**
     - *No* ➔ **Get Feedback (Explanation + Tips)** (loops back)
     - *Yes* ➔ **Earn Rewards (Points + XP)** ➔ **Unlock Next Mission** ➔ **Continue...**
- **Reactive State Lighting**: Automatically illuminates and pulses at your current stage of debugging.
- **Quick-Jump Navigation**: Click on flowchart steps to instantly open tools or jump to relevant UI areas.

### 3. 🎯 Full Mission Catalog & Progression
- **Mission 1: Syntax Error** (Missing semicolons, missing colons, unbalanced brackets)
- **Mission 2: Logic Error** (The featured mission in the blueprint: price calculation subtraction `-` instead of addition `+`)
- **Mission 3: Runtime Error** (Off-by-one index out of bounds, null pointer dereferences)
- **Mission 4: Code Detective** (Sneaky loop boundary `i < 5` vs `i <= 5`)
- **Mission 5: Performance Repair** (Infinite recursion call stack overflow, missing base case)
- **Mission 6: The Final Bug Boss** (Epic encounter with **GLITCHZILLA – Kernel Overlord** featuring a 1000 HP boss bar, screen glitching, shake effects, and bug shield destruction!)

### 4. 💻 Multi-Language Support
Switch between **Java** (shown in mockup), **Python**, and **JavaScript** on the fly with syntax highlighting, language-specific error messages, and customized test cases.

### 5. 🕹️ Dual Gameplay Modes
- **Multiple Choice Mode**: Choose between options A, B, C, and D with instant feedback.
- **Direct Code Fix Mode**: Edit or type code statements directly into the interactive code editor.

### 6. 🛠️ Interactive Learning Techniques (Bottom Dock)
1. 🔍 **Dry Run**: Step-by-step trace table tracking variable state in memory to see where values diverge.
2. 🔀 **Trace Code**: Line-by-line execution stepper with CPU instruction logs and auto-play mode.
3. 🐛 **Find Bug**: Neural cyber bug scanner with animated radar sweep and heat-map bug localization.
4. 🧪 **Test Case Runner**: Automated test suite displaying inputs, expected outputs, and live PASS/FAIL status.
5. ⚙️ **Optimize**: Algorithmic complexity metrics (O(1) time/space), code readability ratings, and defensive engineering tips.

### 7. 🔊 Procedural Web Audio API Chiptune Synth & SFX
- **Zero external audio file dependencies**!
- Generates 8-bit / 16-bit retro cyberpunk background music and fast-paced Boss music in real-time.
- Sound effects: Blip clicks, menu chimes, scan radars, victory fanfares, error buzzers, level up fanfares, and boss explosions.
- Toggle SFX and Music individually.

### 8. 🏆 Progress, Leveling & LocalStorage Persistence
- Level progression: **Lv. 1 Syntax Rookie** ➔ **Lv. 2 Logic Apprentice** ➔ **Lv. 3 Bug Hunter** ➔ **Lv. 4 Code Detective** ➔ **Lv. 5 Memory Architect** ➔ **Lv. 6 Grandmaster Champion**.
- XP meter with animated `+100 XP` floating stars and celebratory confetti.
- Automatically saves your unlocked levels, stars, and XP in browser `localStorage`.

### 9. ✨ Vibe Sandbox
- Create and experiment with your own custom buggy code snippets and puzzles directly in the game engine.

---

## 🚀 How to Run and Play

### Option 1: Direct Browser Open (Instant Zero-Install)
You can directly open `index.html` in any web browser (Google Chrome, Microsoft Edge, Brave, etc.):
```
file:///C:/Users/louise/.gemini/antigravity/scratch/mind-quest/index.html
```

### Option 2: Local HTTP Server
Using Node / npx:
```bash
cd "C:\Users\louise\.gemini\antigravity\scratch\mind-quest"
npx serve -s . -l 3000
```
Then open `http://localhost:3000` in your browser!

Or with Python:
```bash
cd "C:\Users\louise\.gemini\antigravity\scratch\mind-quest"
python -m http.server 3000
```

---

## 📁 File Structure
```
mind-quest/
├── index.html       # Main UI structure matching game design blueprint
├── styles.css       # Cyberpunk retro pixel theme, CRT scanlines, neon glows
├── audio.js         # Procedural Web Audio API synthesizer (BGM & SFX)
├── gameData.js      # Missions, code snippets, test cases, and diagnostic data
├── worldMap.js      # Canvas-based animated pixel-art world map & character
├── flowchart.js     # Interactive reactive flowchart controller
├── tools.js         # Dry Run, Trace Code, Bug Scanner, Test Cases, Optimize
├── bossBattle.js    # Mission 6 Glitchzilla boss fight mechanics
├── app.js           # Central game logic, leveling, rewards & state
├── package.json     # Project metadata and start scripts
└── README.md        # Documentation and guide
```
