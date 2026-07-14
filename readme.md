# Cosmic Carnage 🚀

**Cosmic Carnage** is a 2D space-combat game built in **Unity 2022.3 LTS**, where both friendly and enemy ships are controlled by Reinforcement Learning (RL) using **Unity ML-Agents 0.30.0**.

This project aims to create an AI environment where multiple ship classes (MotherShip, Attacker, Healer, Tank, Speedster) learn to navigate, survive, and fight through reward-driven behavior via **PPO (Proximal Policy Optimization)**.

---

## 📋 Table of Contents
- [Project Overview](#project-overview)
- [Ship Classes](#ship-classes)
- [Tech Stack & Prerequisites](#tech-stack--prerequisites)
- [Installation & Setup](#installation--setup)
- [Training the Agents](#training-the-agents)
- [Development Workflow (Read Carefully)](#development-workflow)
- [Project Structure](#project-structure)
- [Roadmap](#roadmap)

---

## 🎮 Project Overview

### Gameplay Perspective
A 2D top-down map populated with asteroids, coins, enemy ships, and player ships. The ships must collect resources, avoid obstacles, and engage enemies using learned RL policies.

### Modular Architecture
To support team collaboration and prevent breaking changes:
* **Prefabs:** Every ship type is a Prefab.
* **Isolation:** Each RL agent is isolated in its own script.
* **Scene Safety:** Levels are editable without affecting code logic.

---

## 🚀 Ship Classes

The game features five distinct classes, each with unique roles (currently using primitive sprites for visualization):

1.  **MotherShip:** The core unit to protect/destroy.
2.  **Attacker:** High damage output.
3.  **Healer:** Restores shield/health to allies.
4.  **Tank:** High durability, draws aggro.
5.  **Speedster:** Fast movement for scouting or flanking.

---

## 🛠 Tech Stack & Prerequisites

### Unity Engine
* **Version:** `Unity 2022.3.62f3 LTS` (Strict requirement)
* **Modules:** Windows Build Support (IL2CPP), Visual Studio 2022 Integration.
* **Toolchain:** C++ toolchain (MSVC v143, Windows 10/11 SDK).

### Python Environment (ML-Agents)
* **Python:** `3.9.9`
* **ML-Agents:** `0.30.0`
* **PyTorch:** `1.13.1`

---

## ⚙️ Installation & Setup

### 1. Unity Setup
1.  Open Unity Hub and add the project folder.
2.  Ensure you are using version **2022.3.62f3**.
3.  **Critical Setting:** Go to `Project Settings` -> `Editor`:
    * Set **Asset Serialization** to `Force Text`.
    * Set **Version Control** to `Visible Meta Files`.

### 2. Python Virtual Environment
Run the following commands in your terminal from the project root:

```bash
# 1. Navigate to project root
cd Cosmic_Carnage

# 2. Create virtual environment
python -m venv Cosmic_Carnage

# 3. Activate environment (Windows)
.\Cosmic_Carnage\Scripts\activate

# 4. Install dependencies
pip install -r requirements.txt

🧠 Training the Agents
A minimal training prototype is implemented to validate the pipeline.

The SimpleAgent
A 2D agent designed to move toward a target using LocalPosition observations and reward shaping (positive for target, negative for walls).

Running a Training Session
With your virtual environment activated, run: mlagents-learn config.yaml --run-id=TestRun01

Press Play in the Unity Editor when prompted to begin training.
```



🤝 Development Workflow
⚠️ IMPORTANT FOR ALL TEAM MEMBERS

To prevent Merge Conflicts in Unity (especially Scene files), we strictly follow a Prefab-Based Workflow.

Role Assignments
Lead Developer: Integrates prefabs into Main Scenes, handles RL agent logic & core code.

Junior 1: Works strictly on Friendly Ship Prefabs.
Junior 2: Works strictly on Enemy Ship Prefabs.
Junior 3: Works strictly on Bullets / Effects / Environment Prefabs.

The Golden Rules
Do not work directly in the Main Scene.
Open your assigned Prefab.
Make changes inside the Prefab view.
Save the Prefab.
Push changes.

📂 Project Structure
```
Assets/
├── _Game/                  # Main Game Folder
│   ├── Scripts/            # C# Scripts for logic/agents
│   ├── Prefabs/            # ALL editable objects
│   │   ├── Ships/
│   │   │   ├── Friendly/   # Junior 1 Domain
│   │   │   └── Enemy/      # Junior 2 Domain
│   │   └── Environment/    # Junior 3 Domain
│   └── Scenes/             # Managed by Lead Developer
Cosmic_Carnage/             # Python Virtual Env (Git Ignored)
requirements.txt            # Python dependencies
Dockerfile                  # (In Progress)
```


📅 Roadmap
✅ Completed
[x] Unity Version Selection (2022.3 LTS)
[x] ML-Agents Integration & PPO Prototype
[x] Prefab Architecture & Git Collaboration Strategy

🚧 Short Term
[ ] Write BaseShip movement & ability scripts.
[ ] Implement basic enemy AI rules.
[ ] Create specific RL training scenarios.
[ ] Replace test sprites with custom art.

🔮 Mid Term
[ ] Implement separate Agents per ship class.
[ ] Multi-agent coordination (MAPPO-style reward design).
[ ] Level design tools / procedural generation.

🔭 Long Term
[ ] Visual polish & VFX.
[ ] Game balance tuning.
[ ] Dockerization & CI pipeline.
