# Caza Tesoro (Dungeon Maze VR) - Virtual Reality Experience

Academic Virtual Reality (VR) project developed as the final evaluation (Fase 5) for the Multimedia Engineering program at Universidad Nacional Abierta y a Distancia (UNAD).

## 🚀 About the Project
**Caza Tesoro** is an immersive first-person VR maze experience built for Meta Quest headsets. The player is placed inside a dungeon maze where they must first collect a diamond to start the quest, search through the maze's chests to find three hidden keys, and finally unlock and cross the exit door before the countdown timer runs out.

## 🛠️ Built With & Technologies
* **Engine:** Unity with Universal Render Pipeline (URP).
* **VR Framework:** XR Interaction Toolkit, OpenXR Plugin, and Meta Quest SDK.
* **Programming Language:** C# (fully documented with XML English comments).
* **UI Framework:** TextMeshPro.

## 📂 Project Architecture & Scripts
The C# core scripts are organized and documented following professional coding standards:
* `MainMenu.cs`: Manages main menu panel navigation, scene loading, and application exit.
* `GameManagerFin.cs`: Handles win/loss states, UI toggling, time scaling, level resetting, and player repositioning.
* `RotarPuerta.cs`: Controls smooth door rotation mechanics, dynamic collider switching to triggers, and exit detection.
* `Temporizador.cs`: Implements a real-time countdown timer with minutes/seconds formatting and game-over triggers.
* `DungeonQuestManager.cs`: Controls the main maze gameplay loop, quest states, diamond collection, key counters, and door unlocking.

## 🎮 Controls & Instructions
1. **Start:** Launch the application from the Main Menu and select *Play* (`Level_1`).
2. **Objective 1:** Explore the dungeon, locate the diamond, and interact with it to officially begin the quest.
3. **Objective 2:** Navigate through the maze and interact with the chests to find the 3 required keys.
4. **Escape:** Once all 3 keys are collected, the exit door opens automatically. Cross through the doorway to win the game before the 3-minute timer expires.

## 📦 Build & Installation (.APK)
You can download the compiled Android APK for Meta Quest devices directly from the link below:
* **Download APK:** [https://drive.google.com/file/d/1xE_zXEcawo37VNpAHK9CbtmR76VmRuLw/view?usp=drive_link]

## 📝 Academic Information
* **Course:** Realidad Virtual / Fase 5 (Sustentación y empaquetado final)
* **Institution:** UNAD (Universidad Nacional Abierta y a Distancia)
