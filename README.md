# ASL Text-to-Sign Avatar

A prototype system that converts **text input** into **American Sign Language (ASL) animations** using a 3D avatar in Unity.  


---

## Features
- **Text Input (UI field)** → enter letters/words.
- **Dictionary Mapping** → links text tokens to ASL gestures.
- **Animation Controller** → Unity Animator triggers prebuilt animations.
- **Avatar Playback** → Blender-based avatar performs signs in real time.
- 

---

## Technologies
- **Unity 6 (LTS)** with URP  
- **Blender** for rigged avatar + animation export (GLB/FBX)  
- **C# scripts** for input handling and animator triggers  
- **GitLab** (`main`, `develop`, `feature/*`)  

---

## 📂 Project Structure
ASLAvatar/
├── Assets/
│ ├── Models/ # GLB/FBX avatar & poses
│ ├── Animations/ # Animator + keyframes
│ ├── Scripts/ # Unity C# scripts
│ ├── Scenes/ # Unity scenes
│ └── Textures/ # Materials, fonts
├── Docs/ # Reports & diagrams
└── README.md


---

## 🔧 Setup & Run
1. Clone the repository:
   ```bash
   git clone <repo-url>
   cd ASLAvatar


Open in Unity 6 LTS.

Load scene:

Assets/Scenes/Main.unity


Enter Play Mode → Type text in the UI → Avatar signs it in real time.

Branching Workflow

main → Stable, reviewed, ready for demo.

develop → Latest integrated changes.

feature/* → Temporary feature branches.

Merge strategy:

Feature → Develop

Develop → Main (via Merge Request when stable)

👥 Team Members

Tabish Khan – Avatar integration, Unity animations, system design

Kashan Sardar – Text mapping, dictionary logic, Unity scripting

 Current Progress

✅ POC 1: Sign → Text (MediaPipe + CNN).

✅ POC 2: Text → Sign (Unity Avatar).

⏳ Next: Expand to full ASL dictionary + AR/VR support.