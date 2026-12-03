# Operation Silent Sleigh

**Team / Developer:** Barry Gartrell 
**Event:** 39 EWS Winter Gala — EW Game Hackathon

## Overview
Santa needs to deliver presents to all the good children of North Korea. Sadly, Kim Jong Un did not make the nice list and has set up systems to take Santa down and steal all his presents. Santa's elves have come up with a clever solution, they will attach a radar jammer to the sleigh so Santa can evade detection. But centuries of toy making has not prepared any of them to program mission data so they have contracted the task out to you, a mission data programmer at Sleigh-Wave Systems. Each night presents a randomized dossier of threat emitters, radar modes, frequency bands, drop zones, and strict MDF memory and pod power budgets. Configure your jammer slots, launch the sortie, watch the engagements play out, and deliver as many presents as possible without getting shot down.

## Technology Stack
* **Engine:** Godot 4.7 (GL Compatibility renderer, canvas_items stretch mode)
* **Language & Runtime:** C# (.NET 8.0, with `net9.0` target condition for Android)
* **External Services / Hardware:** None required (offline, local execution, runs on integrated/modest laptop graphics)

## Controls
* **Mouse / UI:** Click **New Campaign** or **Quit** on the title screen; select jammer techniques, frequency bands, target emitters, and wattage sliders across the 4 MDF slots; click **Upload MDF & Launch Sleigh**, **Skip to Debrief**, **Next Night** / **Restart Campaign**, or **Back to Title**.
* **Keyboard Shortcuts:**
  * `Enter` / `Space`: Start campaign from Title, or advance/restart from Debrief
  * `Enter`: Upload MDF & launch sortie from Dossier screen
  * `Esc`: Return to Title from Debrief
  * `M`: Mute/Unmute

## Setup & Launch Instructions
1. Install **Godot 4.7 (.NET edition)** and the **.NET 8.0 SDK**.
2. Clone or extract the repository and open `project.godot` (or `Operation Silent Sleigh.sln`) in Godot 4.7.
3. Build the C# solution (`Build > Build Project` in Godot or `dotnet build` from the project root) and press **Play (`F5`)** to run `scenes/Main.tscn`.
4. *(Optional)* Export a standalone desktop build via Godot's **Project > Export** menu for your target OS.

## Launch From Packed Export
1. Ensure executable is located next to data folder (ex. `data_Operation Silent Sleigh_windows_x86_64`).
2. Run the executable.

## Launch From Unpacked Export
1. Ensure executable is located next to data folder (ex. `data_Operation Silent Sleigh_windows_x86_64`).
1. Ensure executable is located next to .pck file.
2. Run the executable.

## Known Issues & Limitations
* Dynamic UI panels (`EwGuideCard`, `MdfEditorPanel`, `SortiePlaybackPanel`, `DebriefBreakdownPanel`) are constructed programmatically in C# rather than laid out inside dedicated `.tscn` sub-scenes, so long lists on smaller laptop resolutions may benefit from scrolling or window resizing.

## Asset & AI Attribution
* **Code & Scenes:** Written in C# and Godot scene files; AI assistance was used during development to scaffold and refine code and documentation, and all changes were reviewed in the project.
* **Icons & Visuals:** Uses project icon assets (`assets/Icons/icon.svg`) and procedural 2D UI/radar rendering. No proprietary or unlicensed third-party assets are included. Images are AI generated and then edited for fidelity.
* **Audio Tracks:** Files are sorced from https://willosuna.itch.io royalty free christmas sfx pack.
