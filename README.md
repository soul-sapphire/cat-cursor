# Cat Cursor

Animated 3D-rigged desktop cat cursor for Windows (`CatCursor.exe`) and interactive web studio (`web/`), featuring **12 famous cat breeds**, full wardrobe & color customization, and live desktop tracking.

Made by **R.N. Hettiarachchi**

## Download & Run (Windows)

Run [`CatCursor.exe`](CatCursor.exe) directly (built for .NET Framework 4.x — no external runtime required).

### Mouse Behaviors & Animations
- **Move**: Walks at slow/medium speed and runs with a joyful, bouncy gallop (`Run`) at high speed, keeping your last movement direction (including toward/away from you) with the pointer hotspot positioned right in front of the cat's paws.
- **Clicks**: Snappy paw swipes with a small playful subtle hop on **Left click** (`LeftPaw`) and **Right click** (`RightPaw`), plus a bouncy two-paw **Middle click** jump (`BothPaws`) with chirp/trill SFX.
- **Drag**: Stretches forward holding the dragged file/window right under its outstretched paws.
- **Scroll**: Tucks into a fur-ball and rolls (`Roll`).
- **Shake gently**: Spins 360° happily with rich inhale/exhale purr SFX, vibration arcs, and floating hearts (`PurrTurn`).
- **Shake hard**: Spins, flops onto its back with extended dazed orbiting stars (`SpinFall`), and meows.
- **Idle progression**: `Idle` → `Sit` → `Lie down` → `Sleep` (soft purr & floating `Z`s) → `Wake up` stretch on resume.
- **Busy cursor**: Detects Windows wait/loading cursors (`OCR_WAIT` / `OCR_APPSTARTING`) and displays the forehead dot spinner (`Loading`).
- **Yarn ball (Studio Playground)**: Drag the yarn freely without the cat following; when released, the cat chases to the yarn's location and cycles through **6 play animations** (`YarnPounce`, `YarnBat`, `Roll`, `BunnyKick`, `Zoomies`, `BiscuitKnead`).

### Breeds, Colors & Wardrobe (`Customize` Studio)
- **12 Famous Breeds**: Black Bombay, Orange Tabby, Tuxedo, Siamese, Calico, Russian Blue, Bengal, Scottish Fold, Ragdoll, White Persian, Maine Coon, and Sphynx.
- **Full Customizability**: Freely customize coat patterns, ear shapes, primary fur/skin color, markings, belly accent, eye colors (+ white rim), nose, feet socks (`Front`, `Back`, `All 4 Paws`, `Striped High`), cute dresses & outfits (`Maid Dress`, `Sweater`, `Princess Tutu`, `Sailor`, `Wizard Cape`), collars (`Classic`, `Studded`, `Bowtie`, `Scarf`), bells & charms (`Jingle Bell`, `Heart Tag`, `Star`), and head extras (`Bow`, `Crown`, `Beret`, `Flower`, `Glasses`). Settings persist automatically across restarts.

### Controls & Shortcuts
- `Ctrl + Alt + C` — Pause / Resume cat cursor replacement
- `Ctrl + Alt + M` — Trigger `Meow!`
- `Ctrl + Alt + R` — Restore default Windows cursor and exit immediately
- **System Tray / Top Bar**: Drag the **Cursor Size** slider smoothly (`0.45× – 2.20×`), open **Customize** for breeds/colors/outfits, switch **Pointer** (`Dot / Hidden / Arrow`), **Sound** (`On / Off` mute & volume), **Start with Windows**, **Check for Updates**, or **Exit & Restore Cursor**.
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
