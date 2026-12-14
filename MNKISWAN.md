# MNKISWAN • The Monkey Kingdom

*For the Kingdom We Lost. For the People We Love.*

A two-player Windows adventure. The host plays MNKI, the Monkey King. The joining player plays SWAN, the Swan Princess. A role belongs to one connection for the entire session.

## Play together

1. Extract the entire Windows ZIP on both computers. Keep the executable beside its data and runtime folders. Open MNKISWAN.exe and choose **Play Together**.
2. **Direct IP** works on a local network. MNKI selects **Host Game**. SWAN enters the host computer's local IPv4 address, then selects **Join Game**. Allow the application on your private network if Windows prompts you. The game uses UDP 7777.
3. **Online session** uses Unity Authentication, Multiplayer Services and Relay. Once signed in, the host creates a private game. The second player enters its session code under **Online session**. Both computers need Internet access.
4. In the courtyard, both players confirm their assigned role with **Ready** or Enter. Both must be ready before the first wave can move.
5. For two instances on one PC, use the included two-player launcher. It starts two windowed players with separate authentication profiles. Use the buttons to ready up. Only the focused window accepts keyboard input.

## Defend the village

Protect the villagers south of the lotus. Four pairs of raiders arrive from the bridge. A gold diamond means SWAN has exposed a raider. Unmarked raiders can be weakened but will survive the final hit. Keep both heroes and the village alive. After all eight raiders fall, hold the center of the lotus together for three seconds. SWAN can stay airborne above the circle.

| Input | MNKI • Freedom | SWAN • Strategy |
| --- | --- | --- |
| WASD | Run relative to the camera | Glide relative to the camera |
| Hold right mouse and drag | Orbit | Orbit |
| Hold F or left mouse | Strike the nearest raider within reach | Mark and slow nearby threats, prioritizing unmarked targets |
| Left Shift or Q | Dodge in the movement direction | Pulse to heal allies, restore nearby village health and mark threats |
| E | Switch spirits between guarding the lotus and following MNKI | — |
| Space / Left Ctrl | — | Ascend / descend. Release to hover |
| Esc | Resume or leave | Resume or leave |

The menu leaves the simulation running. If SWAN disconnects, the host waits for a partner to join and ready again. The host owns the encounter. Leaving as host ends that session.

## Edit and build

Use Unity 6000.7.0f1 with Windows build support. Keep Git LFS enabled and allow Package Manager to restore the locked packages, including VContainer from the scoped OpenUPM registry. Open the folder containing Assets, Packages and ProjectSettings. Run **Assets/Scenes/Startup.unity**. The empty-looking MonkeyKingdom scene is populated at runtime. Opening it alone skips connection setup.

For Windows x64, retain the enabled scenes and Startup as scene zero. From the project root in PowerShell, adjust the editor path if needed.

```powershell
& 'D:\Installed\Unity\6000.7.0f1\Editor\Unity.exe' -batchmode -quit -projectPath $PWD.Path -buildTarget Win64 -buildWindows64Player Builds/Kingdom/MNKISWAN.exe -logFile Logs/KingdomBuild.log
```

## Technical audit and implementation

The conversion branch starts at 1666df4a. The baseline uses NGO 3.2.1, Multiplayer Services 2.4.1, Authentication 3.9.0, Transport 6.7.0, Cinemachine 6.7.0, Input System 6.7.0, AI Navigation 2.0.17, URP 17.7.0 and VContainer 1.19.0. The conversion retains the manifest and lockfile.

Startup creates the original VContainer scope, ConnectionManager and NetworkManager. ClientMainMenuState still signs in. The new Title uses SessionUIMediator for private games and ConnectionManager for direct IP. HostingState loads MonkeyKingdom through SceneLoaderWrapper. The sample's eight-seat CharSelect, dungeon logic, ground pathfinding, action assets and Cinemachine rig remain available in the original files. This mission bypasses those scene-specific systems because the two fixed roles share one court and one can fly.

All new runtime sources live under Assets/MNKISWAN and share the gameplay assembly via an assembly reference.

- **Networking/Hero.cs** extends the existing PersistentPlayer prefab. Owner-only RPCs send movement and button intentions. The server assigns roles and writes replicated positions, actions, health, unit lists and objectives.
- **Gameplay/Defense.cs** runs the encounter on the host. **Gameplay/Court.cs** interpolates replicated actors, follows only the local player and displays the mission HUD. Both clients construct scenery independently before readying.
- **Environments/Grove.cs** builds the court, pavilions, river, plants, bridge and lighting. **Characters/Figure.cs** contains the procedural placeholder rigs. Replace the rig behind the Figure interface to adopt approved models.
- **Resources/KingdomArt.asset** references the sample fonts, URP material, music and effects. **QA/Court.Demo.cs** drives repeatable gameplay through the same RPCs as human inputs.
- The original Unity sample documentation, LICENSE.md, Third Party Notices.md and contributor credits are retained.


## Prototype scope and known issues

- One compact defense encounter, two assigned roles, two spirits, four waves and one shared capture. The temple bridge, buildings and distant river are scenery. Movement is bounded to the courtyard. There is no campaign, inventory or host migration.
- These are replaceable procedural 3D characters and animations based on the supplied descriptions. Final approved production models were unavailable. Villagers share the village health pool. Allies use simple guard and follow behavior.
- Two local Windows processes completed the mission over both Direct IP and a private Unity Relay session. A third Direct IP connection returned offline without spawning. Both views showed the court and both heroes. A separate interrupted match resumed after SWAN rejoined and reached shared defeat with no defense.
- The automated players use the same connection entry points and owner RPCs as the game. Physical input, button-by-button navigation, two separate PCs, long sessions and adverse networks still need hands-on testing. High latency can delay movement because the prototype follows the host's replicated position.
- The Relay host's final window-close test logged one "Curl error 42: Callback aborted" during application shutdown after the partner returned offline. The game exited. Prefer **Esc → Return to menu** before closing. Unity also emits package and static-lifecycle analyzer warnings in the editor.
- The 35-second demonstration intercuts the two captured game views, retimed for presentation, with the project battle music. Its automated inputs are for QA. Normal play requires two people.

## Reproduce the Windows checks

Run the following from the extracted build in two PowerShell terminals. Wait until the host reaches the court before starting the client. These commands drive a cooperative run and capture frames under Ground and Air. Use a writable build directory. Add **-kingIdle** on both sides to reproduce the undefended defeat, or omit **-kingDemo** for manual controls.

```powershell
.\MNKISWAN.exe -AuthProfile MKHost -kingHost -kingDemo -screen-fullscreen 0 -logFile host.log
.\MNKISWAN.exe -AuthProfile MKJoin -kingJoin -kingDemo -screen-fullscreen 0 -logFile client.log
```

In the logs, look for different owner IDs, one listener per view, both heroes in the viewport, and matching phase 3 with eight defeated enemies. Phase 4 is defeat. The Unity Test Runner suite is **Unity.BossRoom.Tests.Runtime**. Its connection fixture deliberately permits a host and two simulated clients for transport tests. The actual game and its private sessions allow only two total.
