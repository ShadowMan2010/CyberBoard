<p align="center">
  <img src="publish/icon.svg" width="120" alt="CyberBoard Logo"/>
</p>

<h1 align="center">CyberBoard</h1>

<p align="center">
  <strong>AI-Powered Cyberpunk Digital Whiteboard</strong><br/>
  Cross-platform infinite whiteboard with cyberpunk aesthetics
</p>

<p align="center">
  <a href="https://github.com/ShadowMan2010/CyberBoard/releases/latest"><img src="https://img.shields.io/github/v/release/ShadowMan2010/CyberBoard?style=flat-square&color=00FFFF" alt="Latest Release"/></a>
  <a href="https://github.com/ShadowMan2010/CyberBoard/releases"><img src="https://img.shields.io/github/downloads/ShadowMan2010/CyberBoard/total?style=flat-square&color=BF00FF" alt="Downloads"/></a>
  <img src="https://img.shields.io/badge/platform-Windows%20%7C%20Linux-39FF14?style=flat-square" alt="Platform"/>
  <img src="https://img.shields.io/badge/.NET-9.0-0A0A0F?style=flat-square&labelColor=512BD4" alt=".NET 9"/>
</p>

---

## Features

### Drawing Tools
Pen, Pencil, Brush, Marker, Highlighter, Calligraphy Pen, Airbrush, Neon Pen, Glow Brush, Watercolor, Chalk, Laser Pointer, Magic Pen, Pixel Brush, Pattern/Texture Brush

### Eraser Modes
Pixel Eraser, Stroke Eraser, Object Eraser, Partial Eraser, Magic Eraser

### Shapes (with Recognition)
Rectangle, Rounded Rectangle, Circle, Ellipse, Triangle, Diamond, Arrow, Double Arrow, Polygon, Star, Bezier Curve, Spline + perfect shape beautification

### Presentation Tools
- **Spotlight** - Focus attention on a screen area
- **Screen Cover / Veil** - Hide content for reveals
- **Magnifying Glass** - Zoom into specific areas
- **Screen Recording** - Record your sessions
- **Clock & Calendar** - Time widgets
- **Timer & Screenshot** - Countdown, full/rect/free capture
- **Page Playback** - Replay your drawings stroke by stroke

### Subject-Specific Tools (Inspired by Prestigio Note 3)
- **Math** - Ruler, Protractor, Compass, Set Squares (30/45), Function Graphs, 2D/3D Coordinate Systems, Formula Recognition, Calculator
- **Physics** - Force simulation with resultant force generation
- **Chemistry** - Periodic Table, Atomic Structure, Beakers
- **English** - Four-Wire Grid for handwriting practice

### Canvas
- Infinite pan, zoom, and rotate
- 9 background types: Blank, Grid, Dots, Engineering Paper, Music Sheet, Graph Paper, Storyboard, Custom, Image
- Multi-page notebooks

### Layers
- Unlimited layers with groups/folders
- Per-layer opacity, visibility, lock
- Blend modes (Normal, Multiply, Screen, Overlay, etc.)

### AI Features (Planned)
- Handwriting Recognition
- Math Formula Recognition
- Shape Beautification
- OCR (Optical Character Recognition)
- Smart Search & Summarization

### File Format
Native `.cboard` format (ZIP archive with JSON + images per page). Import/export:
- PDF Export
- SVG Export
- Image Export (PNG, JPEG)
- PDF/Image Import

### OTA Updates
Automatic update checking via GitHub Releases. Platform-aware binary selection.

---

## Installation

### Windows
Download `CyberBoard-1.0.0-win-x64.exe` from [Releases](https://github.com/ShadowMan2010/CyberBoard/releases/latest) and run the installer.

### Linux - Debian/Ubuntu
```bash
# Download the .deb package
sudo dpkg -i CyberBoard-1.0.0-linux-x64.deb
sudo apt-get install -f  # resolve dependencies if needed
```

### Linux - AppImage (Any Distro)
```bash
chmod +x CyberBoard-1.0.0-linux-x64.AppImage
./CyberBoard-1.0.0-linux-x64.AppImage
```

### Build from Source
```bash
git clone https://github.com/ShadowMan2010/CyberBoard.git
cd CyberBoard
dotnet build
dotnet run --project src/CyberBoard.UI
```

### Publish Single-File Binary
```bash
dotnet publish src/CyberBoard.UI -p:PublishProfile=Linux-x64 -c Release -o publish/linux-x64
# or
dotnet publish src/CyberBoard.UI -p:PublishProfile=Win-x64 -c Release -o publish/win-x64
```

---

## Architecture

```
CyberBoard/
├── CyberBoard.Core/        Models, Enums, Service Interfaces
├── CyberBoard.Drawing/     SkiaSharp rendering engine
├── CyberBoard.Plugins/     Plugin SDK with loader
├── CyberBoard.Storage/     SQLite, JSON, exporters, OTA updates
├── CyberBoard.AI/          AI service stubs + model manager
└── CyberBoard.UI/          Avalonia UI, Views, ViewModels, Themes
```

| Project | Purpose | Files |
|---------|---------|-------|
| Core | 14 models, 5 enums, 7 service interfaces | 28 |
| Drawing | SkiaSharp renderers (stroke, shape, text, image, spotlight, magnifier) | 17 |
| Plugins | Plugin SDK: brush, theme, tool, exporter, widget plugins | 14 |
| Storage | SQLite DB, .cboard format, PDF/SVG/image export, GitHub OTA | 17 |
| AI | Handwriting recognition, OCR, math, shape beautification, smart search | 14 |
| UI | 10 ViewModels, 8 Views, cyberpunk theme, splash screen | 36 |

**Total: 126 source files, ~10,000 lines of C#**

---

## Tech Stack

| Component | Technology |
|-----------|-----------|
| Language | C# |
| Runtime | .NET 9 |
| UI Framework | Avalonia UI 12 |
| Rendering | SkiaSharp 3 |
| MVVM | CommunityToolkit.Mvvm |
| Database | SQLite (via Microsoft.EntityFrameworkCore) |
| Theming | Custom cyberpunk AXAML theme |
| DI | Microsoft.Extensions.DependencyInjection |
| Build | .NET SDK, dotnet publish |

---

## Cyberpunk Theme

The UI features a full cyberpunk aesthetic:

| Color | Hex | Usage |
|-------|-----|-------|
| Neon Cyan | `#00FFFF` | Primary accent, active tools |
| Neon Purple | `#BF00FF` | Secondary accent, highlights |
| Neon Green | `#39FF14` | Success states, AI features |
| Neon Pink | `#FF6EC7` | Update notifications |
| Dark BG | `#0A0A0F` | Main background |
| Panel BG | `#12121A` | Sidebars, panels |
| Surface | `#1A1A2E` | Cards, inputs |

Fonts: **Orbitron** (titles), **Share Tech Mono** (code/labels), **Inter** (body text)

---

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Z` | Undo |
| `Ctrl+Shift+Z` | Redo |
| `Ctrl+S` | Save |
| `Ctrl+O` | Open Project |
| `Ctrl+N` | New Project |
| `Ctrl++` | Zoom In |
| `Ctrl+-` | Zoom Out |
| `Ctrl+0` | Reset Zoom |
| `Page Up` | Previous Page |
| `Page Down` | Next Page |
| `F11` | Toggle Fullscreen |

---

## License

This project is open source. See the repository for license details.

## Credits

- Inspired by [Prestigio Solutions Note 3 / EasiNote](https://www.prestigio.com/) whiteboard features
- Built with [Avalonia UI](https://avaloniaui.net/) for cross-platform support
- Rendered with [SkiaSharp](https://github.com/mono/SkiaSharp)
