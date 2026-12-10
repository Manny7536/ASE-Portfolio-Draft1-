# Advanced Software Engineering
## Semester 1 2026
# Name: Subash Shah
# University ID: 77576160
# Group: 'E'
# Course: Advanced Software Engineering

### [YouTube Demo Link for Assignment1](https://insertYourLinkHere)

### [YouTube Demo Link for Assignment2](https://insertYourLinkHere)

---

## Assignment 1: AI Programming 3D Star Chart

### 1. Project overview

**3D StarChart** is a WPF (.NET 10) 3D star chart and space simulation built from real HYG catalogue data. It loads real star data, generates catalogue display names for unnamed stars, renders stars in 3D in their spectral-class colours, and provides navigation, search, selection, labelling, a compass, dust motion, and smooth camera flights between stars.

### 2. Links

| Item | Link |
|---|---|
| **YouTube demo (Assignment 1)** | [Add after recording] |
| **GitHub repository** | https://github.com/2026ASE/2026aseassignment-aseportfolio-manny7536.git |
| **Google Demo Form** | Submitted on [date] — receipt confirmed |

### 3. AI system choice and rationale

I used **GitHub Copilot (model GPT-5.6 Luna)** as my primary AI programming assistant inside Visual Studio for code generation and implementation, and **ChatGPT (model GPT-6 by OpenAI)** for the astronomy domain-expert research recorded in `AI_domainExpert_log.md`.

**Why GitHub Copilot:**
- Inline completions from design comments written directly in the source file, so generated code arrives in context.
- Integrated into the IDE, which makes reviewing and correcting output before committing straightforward.
- The monthly token budget was sufficient for the project.

**How I used it:**
I treated the Github Copilot AI as a code  generator. For each sub-facility I wrote design comments in the source file, attached the necessary source files to github add refrences, prompted Copilot to implement them, then reviewed, critiqued, tested, and corrected the output before committing. The critique step is where most of the work went: the AI produced plausible code that still had bugs, flawed assumptions, and gaps, and I recorded each of these in the log. Every prompt, full response, critique, and commit reference is recorded in `AI_programming_log.md`.

**Declaration:** All AI-generated code was reviewed, tested, and where necessary corrected. AI output is documented transparently in the logs and acknowledged.

### 4. Environment setup

**Operating system and IDE**
- Windows 11 
- Visual Studio 18.11.0 (WPF workload installed)

**.NET**
- .NET SDK 10.0.402 (`net10.0-windows` target)
- Nullable reference types and implicit usings enabled

**AI tooling**
- **GitHub Copilot** extension, model **GPT-5.6 Luna**
- **ChatGPT** used via browser for domain research

**Repository**
- Cloned from the **ASE Classroom50 Classroom** repo
- Branch structure: `main`, `feature1-create-star-chart`, `feature2-visualising-star-chart`, `feature3-3d_movement`, `feature4-additional-facilities`

**Build, run, test**

First, open a terminal in the repository root, which is the `2026aseassignment-aseportfolio-manny7536` folder (the one containing this README). If you have just cloned the repo, for example into `C:\Users\<your-username>\source\repos`, move into it with:

```bash
cd 2026aseassignment-aseportfolio-manny7536
```

Then run the following from that folder:

```bash
# Build
dotnet build 01Assignment1_AIprogramming_3DstarChart/StarChart3D.slnx

# Run unit tests
dotnet test 01Assignment1_AIprogramming_3DstarChart/StarChart3D.slnx

# Run the application
dotnet run --project 01Assignment1_AIprogramming_3DstarChart/StarChart3D/src/StarChart3D.csproj
```
### 5. What the Application Does

- **Loads real star data**: 2000 stars from `bigstarchart.csv`, merged with `starchart.csv` into one collection of 2411 stars. 88 duplicate IDs are skipped, and the first file wins.
- **Generates catalogue display names** for stars without proper names, using the precedence: Proper, Bayer with constellation, Flamsteed with constellation, Gliese, HD, HIP, then `Star {Id}`.
- **Renders stars in 3D** as small octahedra grouped by spectral class colour:
  - O: blue
  - B: light blue
  - A: white
  - F: light yellow
  - G: yellow
  - K: orange
  - M: red
  - White dwarf: light cyan
  - Unknown: grey
- **Filters** with an "Only named stars" toggle. The Display panel shows how many stars are drawn.
- **Camera controls**: orbit with left mouse drag, pan with right mouse drag, zoom with the wheel, arrows and WASD and QE with the keyboard, and Home to reset.
- **Smooth camera flight** with `FlyTo`, using smoothstep easing and a `FlightCompleted` event. The camera flies in at the start, and flies to any star chosen from the scene, the nearest-stars list or the search.
- **Nearest-stars panel** lists the ten nearest stars with distance (ly), bearing (°) and path (°). Clicking one flies to it and makes it the current star.
- **Search box** in a header bar finds stars by display name, proper name, Bayer with constellation, Gliese, HD and HIP. Matches are ranked exact, then prefix, then contains, and up to eight suggestions appear in a scrollable list. Down and Up move through them, Enter or a click flies to the chosen star, and Escape clears the box.
- **Star selection** by clicking a star in the 3D view. A gold ring marks the selected star.
- **Selected-star bar** shows the distance, bearing and path from the current star to the selected star, plus an info card with spectral class, apparent magnitude and luminosity. Unknown values are shown as "unknown".
- **Labels** are pooled text labels for the nearest named stars, and can be toggled on and off.
- **Compass** is a ring with an arrow and an "N" showing the screen direction of the north celestial pole.
- **Spectral legend** above the bottom bar, with a swatch for each colour class.
- **Dust animation** of 500 specks in a wrapped cube around the camera, with motion streaks proportional to relative velocity and edge fading.
- **Error handling**: unhandled exceptions and errors in the search handlers are written to `crash-log.txt` beside the executable.

---

### 6. Class Structure

| Class | Responsibility |
|---|---|
| **App** | Application entry point; global crash logging to `crash-log.txt`. |
| **MainWindow** | UI composition and wiring of the viewport, panels, overlays, and controllers. |
| **Star** | Immutable model of one catalogue row. Validates values, computes `DistanceLightYears`, and generates `DisplayName`. |
| **StarCollection** | Loads one or more CSV files into one read-only collection. Tracks `SkippedRows` and `DuplicateRows`. |
| **StarSceneBuilder** | Builds the 3D mesh grouped by spectral colour, with an optional "only named" filter. |
| **StarNavigator / StarNavigationResult** | Computes nearest stars and distance/bearing/path values. |
| **StarSearch / StarSearchResult** | Ranked search by name and catalogue identifiers. |
| **SelectedStarInfo** | Values shown in the bottom bar for a selected star. |
| **StarProjector** | 3D → 2D projection snapshot for a camera and canvas size. |
| **StarLabelOverlay** | Pooled text labels for the nearest named stars. |
| **StarSelection** | Screen-space hit-testing, selection ring, and `OnlyNamed` filter. |
| **CameraController** | Orbit camera, mouse/keyboard input, smooth `FlyTo`, and `FlightCompleted`. |
| **CompassOverlay** | Compass showing the screen direction of +Z (north celestial pole). |
| **StarDust** | Wrapped cube of drifting dust specks with motion streaks and edge fading. |

---

```mermaid
classDiagram
    class MainWindow {
        -StarCollection _starCollection
        -Star _currentStar
        -CameraController _cameraController
        -StarLabelOverlay _starLabelOverlay
        -CompassOverlay _compassOverlay
        -StarSelection _starSelection
        -StarDust _starDust
    }
    class StarCollection {
        +IReadOnlyList~Star~ Stars
        +int SkippedRows
        +int DuplicateRows
        +Load(params string[]) StarCollection
        +LoadDefaultFiles() StarCollection
    }
    class Star {
        +int Id
        +string? Proper
        +double X
        +double Y
        +double Z
        +double? Dist
        +double? DistanceLightYears
        +string DisplayName
    }
    class StarSceneBuilder {
        +Build(StarCollection, bool, out int) Model3DGroup
    }
    class StarNavigator {
        +GetNearest(StarCollection, Star, int) IReadOnlyList~StarNavigationResult~
        +Describe(Star, Star) StarNavigationResult
    }
    class StarSearch {
        +Search(StarCollection, string, int) IReadOnlyList~StarSearchResult~
    }
    class StarProjector {
        +TryProject(Point3D, out Point, out double) bool
        +IsInside(Point) bool
    }
    class StarLabelOverlay {
        +bool IsVisible
        +Update()
    }
    class StarSelection {
        +Star? Selected
        +bool OnlyNamed
        +TryPick(Point) Star?
        +Select(Star?)
        +Clear()
        +Update()
    }
    class CameraController {
        +bool IsFlying
        +event EventHandler FlightCompleted
        +FlyTo(Point3D, double, TimeSpan)
    }
    class CompassOverlay {
        +Update()
    }
    class StarDust {
        +Model3D Model
        +bool IsEnabled
        +Update(Point3D, double)
    }

    MainWindow --> StarCollection
    MainWindow --> CameraController
    MainWindow --> StarLabelOverlay
    MainWindow --> CompassOverlay
    MainWindow --> StarSelection
    MainWindow --> StarDust
    MainWindow --> StarSceneBuilder
    MainWindow --> StarSearch
    MainWindow --> StarNavigator
    StarCollection "1" --> "*" Star
    StarLabelOverlay --> StarProjector
    StarLabelOverlay --> StarCollection
    StarSelection --> StarProjector
    StarSelection --> StarCollection
    StarSceneBuilder --> StarCollection
    StarNavigator --> StarCollection
    StarSearch --> StarCollection
```
---

### 7. Feature branches and pull requests

Each feature branch contains one commit per sub-facility, so that every new capability has its own documented commit and its own entry in `AI_programming_log.md`. The table below lists the sub-facilities for each branch, followed by the pull request to `main`.

#### Feature 1 — Star Chart (`feature1-create-star-chart`)

| Sub-facility | Description |
|---|---|
| `Star` class | Immutable model of one catalogue row, with validation, light-year conversion, and `DisplayName` generation. |
| Catalogue name generation | Proper → Bayer+Con → Flam+Con → Gl → HD → HIP → "Star {Id}" precedence for stars without proper names. |
| `StarCollection` class | Loads one or more CSV files into one read-only collection, tracking `SkippedRows` and `DuplicateRows`. |
| Unit tests | xUnit tests for `Star` validation and `StarCollection` loading. |

**Pull request:** "Feature 1 Star Chart"

---

#### Feature 2 — Visualising the Star Chart (`feature2-visualising-star-chart`)

| Sub-facility | Description |
|---|---|
| 3D star rendering | Stars drawn as small octahedra in the `Viewport3D`. |
| Spectral-class colouring | Stars grouped and coloured by spectral class (O, B, A, F, G, K, M, white dwarf, unknown). |
| Star labels | Pooled text labels for the nearest named stars, with an on/off toggle. |
| "Only named stars" filter | Toggle that rebuilds the model showing only stars with a proper name, with a drawn-star count. |
| Camera controls | Orbit (left drag), pan (right drag), zoom (wheel), keyboard arrows/WASD/QE, Home to reset. |

**Pull request:** Visualising the Star Chart

---

#### Feature 3 — 3D Movement (`feature3-3d_movement`)

| Sub-facility | Description |
|---|---|
| Initial flight to Sol | Animated camera flight towards the initial star system on startup. |
| Dust animation | 500 drifting specks in a wrapped cube around the camera, with motion streaks and edge fading. |
| Nearest-stars list | Panel listing the nearest stars to the current star, with distance (ly), bearing (°), and path (°). |
| Click-to-travel | Clicking a star in the list or the 3D view animates the camera to it and updates the nearest-stars list. |
| Navigation values | Distance in light years, bearing in degrees, and path in degrees shown for each nearby star. |

**Pull request:** "Feature 3 3D movement"

---

#### Feature 4 — Additional Facilities (`feature4-additional-facilities`)

| Sub-facility | Description |
|---|---|
| Search box | Ranked search by display name, proper name, Bayer with constellation, Gliese, HD and HIP. Suggestions appear in a scrollable list; Down and Up move through them, Enter or a click selects, and Escape clears the box. |
| Search navigation | Selecting a result flies the camera to that star, makes it the current star on arrival, and rebuilds the nearest-stars list. |
| Star selection | Screen-space picking of a star in the 3D view, marked with a gold selection ring. |
| Selected-star bar | Bottom bar showing the distance, bearing and path from the current star to the selected star, plus an info card with spectral class, apparent magnitude and luminosity. |
| Compass overlay | Ring with an arrow and "N" showing the screen direction of the north celestial pole, updated as the camera moves. |
| Interface redesign | Header bar with the current star name and search box, opaque Display and nearest-stars panels, a spectral legend above the bottom bar, and the window title "3D StarChart Explorer". |
| Error handling | Unhandled exceptions and search-handler errors written to `crash-log.txt` beside the executable. |

**Pull request:** "Feature 4 Additional Facilities"

---

## 8. Acknowledgements and References

### AI Tools Used

- **GitHub Copilot** (model GPT-5.6 Luna) — code generation, reviewed and critiqued in `AI_programming_log.md`.
- **ChatGPT** (model GPT-6) — astronomy domain research, recorded in `AI_domainExpert_log.md`.

### Data

- **HYG Database** (HYG-style star catalogue) — `bigstarchart.csv`, `starchart.csv`.

---

## Assignment 2: BOOSE Programming Language interpreter

This section will be updated before the Component 2 deadline, once the BOOSE interpreter is completed.


