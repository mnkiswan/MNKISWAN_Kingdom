using System.Collections;
using System.IO;
using UnityEngine;
using static Kingdom.Hero;

namespace Kingdom
{
    public sealed partial class Court
    {
        // Automated players use the same owner RPCs as a keyboard. No state overrides.
        bool rallied, dodged;
        void DemoInput(ref Vector3 move)
        {
            float t = King.TimeInBattle.Value;
            int enemy = Defense.Nearest(local.Position.Value, 100, local.Flying);
            Vector3 goal = enemy < 0 ? Vector3.zero : King.Units[enemy].Point;
            if (local.Flying) goal += new Vector3(1.6f, t < 6 ? 4.6f : 3.2f, -2.5f);
            if (phase == 2) goal = local.Flying ? new Vector3(1, 3, 0) : new Vector3(-1, 0, 0);
            move = Vector3.ClampMagnitude(goal - local.Position.Value, 1);
            if (move.magnitude < .6f) move = Vector3.zero;
            queued |= 1;
            if (!local.Flying && !rallied && t > 1) { queued |= 4; rallied = true; }
            if (!local.Flying && !dodged && t > 7) { queued |= 2; dodged = true; }
            if (local.Flying && t > 3 && local.Cooldown.Value <= 0) queued |= 2;
            if (Title.Flag("-kingIdle")) { queued = 0; move = Vector3.zero; }
        }

        IEnumerator Record()
        {
            string dir = Path.Combine(Application.dataPath, "..", Title.Flag("-kingHost") ? "Ground" : "Air");
            Directory.CreateDirectory(dir);
            int n = 0;
            float end = 0;
            while (n < 540)
            {
                yield return new WaitForEndOfFrame();
                if (paired > 1 || phase >= 3)
                {
                    if (n % 5 == 0 || Title.Flag("-kingFilm")) ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{n:D4}.png"));
                    n++;
                }
                if (phase >= 3 && (end += .15f) > 3) yield break;
                yield return new WaitForSecondsRealtime(Title.Flag("-kingFilm") ? .07f : .15f);
            }
        }
    }
}
