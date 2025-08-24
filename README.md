# ASL Avatar – Text to Sign

A real-time **Text → Sign Language Avatar** system.  
Users type text into a simple UI, and a 3D avatar performs the corresponding American Sign Language (ASL) letters and gestures.

---

## Features
- Text input via Unity UI.
- Dictionary-based mapping from text tokens → ASL gestures.
- Animation playback using Unity Animator.
- 3D avatar integration with GLB/FBX models.
- Smooth animation transitions with cross-fade blending.
- Modular design for future expansion (full ASL alphabet, dynamic gestures).

---

##  Requirements
- Unity **6.0 LTS**  
- Git LFS (for large binary files like `.glb`, `.fbx`, `.anim`)

---

## ▶How to Run

1. **Clone the repository**
   ```bash
   git clone <repo-url>
   cd ASLAvatar
   
   Open in Unity (Unity Hub → Add Project → Select this folder).

Load the main scene
Assets/Main.unity

Enter Play Mode

Type text into the input field.

The avatar signs it in real time.

🗂️ Project Structure
ASLAvatar/
├── Assets/
│   ├── Main/                 # Main.unity (Main scene)
│   ├── Models/               # GLB/FBX avatar + poses
│   ├── Old Model/            # Previous models kept for reference
│   ├── Scenes/               # (contains only SampleScene.unity)
│   ├── Scripts/              # C# scripts (Text → Animation mapping, playback)
│   ├── Settings/             # Unity settings
│   ├── TextMesh Pro/         # Fonts and UI text rendering
│   ├── Videos/               # Demo or test videos
│   └── Materials/            # Skybox, shaders, textures
└── README.md
Branching Workflow

main → Stable, reviewed, ready for demo.

develop → Latest integrated changes.

feature/* → Temporary branches for experiments.

Merge Strategy

feature → develop

develop → main (after testing & review).

System Architecture
Text Input (UI)
        ↓
Dictionary Mapping
        ↓
Animation Controller (Animator)
        ↓
Avatar Playback (3D Model)

Contributors

Tabish Khan – Unity integration, avatar playback, animations

Kashan Sardar – Text processing, dictionary mapping

Both – Testing, debugging, documentation

Future Work

Expand dataset to include the full ASL alphabet.

Add dynamic gestures (YES, NO, THANK YOU).

Optimize avatar animations for VR/AR integration.
Voice to Sign

License

For academic/research use at Technische Universität Ilmenau.