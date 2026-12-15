# MNKISWAN • The Monkey Kingdom

*For the Kingdom We Lost. For the People We Love.*

A two-player Windows adventure. The host plays MNKI, the Monkey King. The joining player plays SWAN, the Swan Princess. A role belongs to one connection for the entire session.

## Play together

1. Extract the entire Windows ZIP on both computers. Keep the executable beside its data and runtime folders. Open MNKISWAN.exe and choose **Play Together**.
2. **Direct IP** works on a local network. MNKI selects **Host Game**. SWAN enters the host computer's local IPv4 address, then selects **Join Game**. Allow the application on your private network if Windows prompts you. The game uses UDP 7777.
3. **Online session** uses Unity Authentication, Multiplayer Services and Relay. Once signed in, the host creates a private game. The second player enters its session code under **Online session**. Both computers need Internet access.
4. In the entrance, both players confirm their assigned role with **Ready** or Enter. Both must be ready before the first wave can move.
5. For two instances on one PC, use the included two-player launcher. It starts two windowed players with separate authentication profiles. Use the buttons to ready up. Only the focused window accepts keyboard input.

**Watch Battle.cmd** runs a hands-free match on one Windows PC. Give the second window time to connect. Switch windows to see each role. The two automated players send the same commands as human players. Use MNKISWAN.exe on two computers for independent controls.

## Battle World

Fight north from the entrance to the crossroads, then turn east across the causeway to the Boss Room. Follow the direction and distance at the top of the screen. Right-drag to turn the camera. Defeat each group, then bring both heroes inside the glowing rings for 2.5 seconds to secure the checkpoint and recover 25 health. SWAN can hover above it. If either hero falls, the party loses.

SWAN marks enemies in gold. Unmarked enemies survive at one health. MNKI cleaves nearby enemies. A tank, rogue, archer and mage support the team. The mage can heal an injured hero. The allies have green health bars and stay down if defeated. Keep them inside SWAN's healing pulse. Move out of the red circles before impact. SWAN can fly above imp attacks. The boss hits airborne targets and calls reinforcements at half health.

| Input | MNKI • Freedom | SWAN • Strategy |
| --- | --- | --- |
| WASD | Run relative to the camera | Glide relative to the camera |
| Hold right mouse and drag | Orbit | Orbit |
| Hold F or left mouse | Strike the nearest enemy within reach | Mark and slow nearby threats, prioritizing unmarked targets |
| Left Shift or Q | Dodge in the movement direction | Pulse to heal allies, mark threats |
| E | Order the squad to escort MNKI or SWAN | — |
| Space / Left Ctrl | — | Ascend / descend. Release to hover |
| Esc | Resume or leave | Resume or leave |

The menu leaves the simulation running. If SWAN disconnects, the host waits for a partner to join and ready again. The host owns the encounter. Leaving as host ends that session.

## Edit and build

Use Unity 6000.7.0f1 with Windows build support. Keep Git LFS enabled and allow Package Manager to restore the locked packages, including VContainer from the scoped OpenUPM registry. Open the folder containing Assets, Packages and ProjectSettings. Run **Assets/Scenes/Startup.unity**. The empty-looking MonkeyKingdom scene is populated at runtime. Opening it alone skips connection setup.

For Windows x64, retain the enabled scenes and Startup as scene zero. From the project root in PowerShell, adjust the editor path if needed.

```powershell
& 'D:\Installed\Unity\6000.7.0f1\Editor\Unity.exe' -batchmode -quit -projectPath $PWD.Path -buildTarget Win64 -buildWindows64Player Builds/BattleWorld/MNKISWAN.exe -logFile Logs/KingdomBuild.log
```

## Editing the battle

The original Boss Room scenes and assets are preserved. The **MNKISWAN** editor menu refreshes the BattleLibrary asset and the generated visual rigs. Use it after changing the source rigs. Gameplay lives in Assets/MNKISWAN. Defense.cs sets the checkpoints, wave composition, damage and pace using the original character and action data. Court.World.cs places the dungeon and camera, ArmyView.cs plays the original animations and effects, and Hero.cs replicates battle state through Netcode for GameObjects. The two playable heroes still use the prototype Figure models.

## Reproduce the Windows checks

Run the following from the extracted build in two PowerShell terminals. Wait until the host reaches the entrance before starting the client. These commands drive a cooperative run and capture frames under Ground and Air. Use a writable build directory. Add **-kingIdle** on both sides to reproduce the undefended defeat, or omit **-kingDemo** for manual controls.

```powershell
.\MNKISWAN.exe -AuthProfile MKHost -kingHost -kingDemo -screen-fullscreen 0 -logFile host.log
.\MNKISWAN.exe -AuthProfile MKJoin -kingJoin -kingDemo -screen-fullscreen 0 -logFile client.log
```

In the logs, look for different owner IDs, one listener per view, both heroes in the viewport, and matching phase 3 with 32 defeated enemies. Phase 4 is defeat. The Unity Test Runner suite is **Unity.BossRoom.Tests.Runtime**. Its connection fixture deliberately permits a host and two simulated clients for transport tests. The actual game and its private sessions allow only two total.
