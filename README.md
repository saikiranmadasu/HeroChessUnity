# Hero Chess (Unity Starter)

A minimal, copyright-safe Avengers‑vibe chess game starter you can **open and build to APK**.

## How to use
1. Open Unity **2021.3 LTS or newer (2022/6000 LTS recommended)**.
2. `File → Open Project` and select this folder.
3. Ensure Android Build Support is installed (SDK/NDK/JDK).
4. Open `Assets/Scenes/Main` (auto-created on first play) or just press **Play** in an empty scene — the bootstrapper builds UI at runtime.
5. To build APK: `File → Build Settings → Android → Switch Platform → Build`.

## Notes
- Assets are placeholder and safe-to-use. Replace in `Assets/Art` for your custom theme.
- All code lives under `Assets/Scripts`. Game bootstraps itself at runtime (no manual wiring required).
- AI depth: `Edit → Project Settings → PlayerPrefs (runtime)` or change default in `BoardView`.

## Folders
- `Assets/Scripts/Core`: board representation & move generation
- `Assets/Scripts/AI`: simple minimax engine
- `Assets/Scripts/Game`: theme ScriptableObject & helpers
- `Assets/Scripts/UI`: runtime UI builder and input handling
- `Assets/Art`: board tiles and piece sprites

Enjoy!

### v3 Additions
- **Rules**: full legal-move filtering (no moving into check), check/checkmate/stalemate, 50-move draw.
- **UI**: Theme dropdown (Classic/Quantum), end-of-game overlay, improved sounds flow.
- **AI**: searches only legal moves.
- **Online (scaffold)**: `INetworkService` + `MockNetwork`. To integrate Photon or Firebase, implement `INetworkService` methods and call from `BoardView` where moves are made.

**Photon hook**: create `PhotonNetworkService : INetworkService` and wire it in `Bootstrap` (replace `MockNetwork`).
