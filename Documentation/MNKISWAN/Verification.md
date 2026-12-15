# MNKISWAN verification • 15 December 2026

[Setup and controls](../../MNKISWAN.md) · [35-second demo](Gameplay.mp4) · [Menu](Title.png) · [Ready room](Ready.png) · [Ground view](MNKI.png) · [Aerial view](SWAN.png) · [Victory](Victory.png)

Unity 6000.7.0f1 completed the Windows x64 build with exit code 0. All 335 decompressed files matched the build by SHA-256.

Archive SHA-256 `2544A2CE535B82D334F47057B04A7F35F9324A0CEE294C3836A14DD7FD868677`

| Check | Evidence |
| --- | --- |
| Direct IP | Two Windows processes with distinct authentication profiles reached victory after eight raiders. A third process returned offline without spawning. |
| Private Relay | Both players connected by session code and won. Closing the host returned SWAN to the menu. |
| Cameras | Host owner 0 at (-2, 5.5, -14.4) and client owner 1 at (2, 10.4, -15). Each had one listener and both heroes in view. |
| Actions | Both players moved independently. The host recorded spirit formation, dodge, melee, marks and healing pulses. Both views received shared capture progress. |
| Rejoin and defeat | In an earlier test, SWAN exited at four seconds. The host waited. SWAN rejoined under a new connection ID and the match resumed at 4.4 seconds. Both received defeat when the village fell. |
| Unity Play Mode | 69 passed, zero failed, zero skipped. Eight sample seat cases became one test for fixed roles, the two-player limit, waiting for a partner and shutdown. |

The harness supplied input through owner RPCs. Manual button navigation and two physical PCs remain unverified. Unity emitted analyzer and test teardown warnings. The Relay host logged a cURL 42 cancellation during application shutdown after disconnecting. No gameplay exception appeared during the final multiplayer runs.

The video alternates between the two captured Direct IP players, retimed with the project battle music. The procedural characters are replaceable stand-ins.
