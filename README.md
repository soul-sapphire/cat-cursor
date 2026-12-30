# Cat Cursor

Animated 3D-rigged desktop cat cursor for Windows (`CatCursor.exe`) and interactive web studio (`web/`), featuring both **Black Cat** and **Orange Tabby** skins.

Made by **[R.N. Hettiarachchi (`@soul-sapphire`)](https://github.com/soul-sapphire)** • Repository: [github.com/soul-sapphire/cat-cursor](https://github.com/soul-sapphire/cat-cursor)

## Download & Run (Windows)

Run [`CatCursor.exe`](CatCursor.exe) directly (built for .NET Framework 4.x — no external runtime required).

### Mouse Behaviors & Animations
- **Move**: Walks at slow/medium speed and gallops (`Run`) at high speed, smoothly facing the cursor direction with the pointer hotspot positioned right in front of the cat's paws.
- **Clicks**: Fast, pronounced paw swipes on **Left click** (`LeftPaw`), **Right click** (`RightPaw`), and **Middle click** (`BothPaws`).
- **Drag**: Stretches forward holding the dragged file/window right under its outstretched paws.
- **Scroll**: Tucks into a fur-ball and rolls (`Roll`).
- **Shake gently**: Spins 360° happily with purr SFX, vibration arcs, and floating hearts (`PurrTurn`).
- **Shake hard**: Spins, flops onto its back with extended dazed orbiting stars (`SpinFall`), and meows.
- **Idle progression**: `Idle` → `Sit` → `Lie down` → `Sleep` (floating `Z`s) → `Wake up` stretch on resume.
- **Busy cursor**: Detects Windows wait/loading cursors (`OCR_WAIT` / `OCR_APPSTARTING`) and displays the forehead dot spinner (`Loading`).
- **Yarn ball (Studio Playground)**: Drag the yarn freely without the cat following; when released, the cat chases to the yarn's position and cycles through 3 play animations (`YarnPounce`, `YarnBat`, `Roll`).

### Controls & Shortcuts
- `Ctrl + Alt + C` — Pause / Resume cat cursor replacement
- `Ctrl + Alt + M` — Trigger `Meow!`
- `Ctrl + Alt + R` — Restore default Windows cursor and exit immediately
- **System Tray / Top Bar**: Switch **Black / Orange** skin, **Size** (`S / M / L`), **Pointer** (`Dot / Hidden / Arrow`), **Sound** (`On / Off` mute & volume), **Start with Windows**, **Updates** (`v1.1.0` button / tray `Check for Updates`), or **Exit & Restore Cursor**.
- **CLI flags**: `--tray` (start minimized in tray), `--restore` (restore default Windows cursors immediately).

### Auto-Updates
`CatCursor.exe` checks [`version.json`](version.json) (and GitHub Releases as a fallback) over HTTPS on startup and via the **`vX.Y.Z`** button / tray **Check for Updates...** menu. When a newer version is available, it verifies the downloaded PE header and SHA-256 digest before swapping `CatCursor.exe` and restarting automatically.
- **Note for distributing updates:** Other PCs check GitHub without logging in, so the `soul-sapphire/cat-cursor` repository must be **Public** for remote PCs to download updates automatically.

## Building from Source

### Windows Executable (`windows/`)
Requires Windows `.NET Framework 4.x` (`csc.exe`):
```powershell
powershell -ExecutionPolicy Bypass -File .\windows\build.ps1
```
To bump the version and regenerate `version.json` for a new update before pushing:
```powershell
powershell -ExecutionPolicy Bypass -File .\windows\build.ps1 -Version "1.2.0" -Notes "Describe changes here"
```

### Web Studio (`web/`)
```bash
cd web
npm install
npm run build
```
