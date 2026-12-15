# MNKISWAN • Battle World

[Play and build](../../MNKISWAN.md) · [46-second match edit](BattleWorld.mp4) · [Ready](Ready.png) · [MNKI](MNKI.png) · [SWAN](SWAN.png) · [Causeway](Causeway.png) · [Boss](Boss.png) · [Victory](Victory.png)

## Conversion

Inspected the three dungeon sections, navigation mesh, original graphics prefabs, animations, audio, character definitions and attacks. The existing Startup flow, connection services, persistent players and host authority remain in place. No package changes. All original sample assets remain in the project.

Assets/Editor/BattleAssets.cs builds a reference library and seven independent rig prefabs. Assets/MNKISWAN/BattleLibrary.cs and Characters/ArmyView.cs load those visuals and drive animations and effects. Gameplay/Court.World.cs places the original dungeon and handles camera obstruction. Gameplay/Defense.cs uses the navigation mesh, class stats and actions with encounter-specific balancing. Networking/Hero.cs replicates unit type, attack aim, timing and sector. Gameplay/Court.cs, Environments/Grove.cs, UI/Title.cs and QA/Court.Demo.cs handle presentation, input and demo automation.

## Windows x64 verification

Unity 6000.7.0f1 completed the build successfully. All 335 archived files matched their source files by SHA-256. Windows archive SHA-256 is `1bdf2481175b8366d9d8eec70b7fa46352b2e868ea5d6ce08681cab72da2a2a7`.

| Check | Result |
| --- | --- |
| Direct IP on one Windows PC | Distinct host and client processes, one active listener each and different camera heights. Both entered capture after 6, 14, 22 and 32 defeats and finished with victory. |
| Play Together.cmd from extracted ZIP | Both roles connected and waited for manual ready. |
| Watch Battle.cmd from extracted ZIP | Both roles entered the Boss Room, then recorded defeat with 26 enemies down. The live automated battle can win or lose. |
| Film | Edited and retimed from both game windows during the winning run. Music and effects from the project were mixed into the edit. Window resizing changes the aspect ratio in some shots. H.264 and AAC decoded successfully. |

The main characters remain prototype models. The mission uses selected character data and a custom host simulation. The sample's other classes, prefabs and scenes remain available for editing. Unity reported analyzer warnings and a cURL 42 cancellation at shutdown. No gameplay exception appeared in the recorded run. Manual keyboard play on two physical PCs and Relay were not retested for this revision. The next playtest should check camera visibility and boss difficulty with two human players.

The Unity.BossRoom.Tests.Runtime Play Mode suite passed all 69 tests with zero failures and zero skipped. The test runner exited with code 0.
