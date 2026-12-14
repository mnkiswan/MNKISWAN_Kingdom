using UnityEngine;
using static Kingdom.Hero;

namespace Kingdom
{
    // Only the host ticks this simulation. Clients send intent, never hits or positions.
    internal sealed class Defense
    {
        public const int Total = 8;
        public static readonly Vector3 Shrine = new(0, 0, 0);
        float elapsed, nextWave;
        int spawned;
        bool resumed;

        public static Vector3 Flat(Vector3 p) => new(p.x, 0, p.z);
        public static float Range(Vector3 a, Vector3 b) => Flat(a - b).magnitude;

        public static int Nearest(Vector3 p, float radius, bool preferUnmarked = false)
        {
            int result = -1;
            float best = float.PositiveInfinity;
            for (int i = 2; i < King.Units.Count; i++)
            {
                var u = King.Units[i];
                float d = Range(u.Point, p);
                if (u.HP <= 0 || d > radius) continue;
                if (preferUnmarked && u.Mark > 0) d += 50;
                if (d < best) { result = i; best = d; }
            }
            return result;
        }

        public void Tick(float dt)
        {
            if (!King || !King.IsServer || !King.IsSpawned || King.Phase.Value >= 3) return;
            if (!Swan || !Swan.IsSpawned || !Swan.Ready.Value || !King.Ready.Value)
            {
                resumed = false;
                return;
            }
            if (!resumed)
            {
                resumed = true;
                Debug.Log("KINGDOM both roles ready, host simulation active");
                if (King.Phase.Value == 0)
                {
                    King.Phase.Value = 1;
                    for (int i = -1; i <= 1; i += 2) King.Units.Add(new Fighter { Point = new Vector3(i * 2, 0, 1), HP = 100 });
                }
            }
            elapsed += dt;
            King.TimeInBattle.Value = elapsed;
            StepHero(King, dt);
            StepHero(Swan, dt);
            if (spawned < Total && elapsed >= nextWave)
            {
                for (int i = -1; i <= 1; i += 2)
                    King.Units.Add(new Fighter { Point = new Vector3(i * (3 + spawned % 3), 0, 12), HP = 60 });
                spawned += 2;
                nextWave = elapsed + 9;
            }
            for (int i = 0; i < King.Units.Count; i++) StepUnit(i, dt);
            if (King.Health.Value <= 0 || Swan.Health.Value <= 0 || King.Village.Value <= 0)
            {
                King.Health.Value = Mathf.Max(0, King.Health.Value);
                Swan.Health.Value = Mathf.Max(0, Swan.Health.Value);
                King.Village.Value = Mathf.Max(0, King.Village.Value);
                King.Phase.Value = 4;
            }
            else if (King.Defeated.Value == Total)
            {
                King.Phase.Value = 2;
                bool together = Range(King.Position.Value, Shrine) < 3.5f && Range(Swan.Position.Value, Shrine) < 3.5f;
                King.Progress.Value = Mathf.Clamp01(King.Progress.Value + (together ? dt / 3f : -dt / 5f));
                if (King.Progress.Value >= 1) King.Phase.Value = 3;
            }
        }

        void StepHero(Hero h, float dt)
        {
            if (Time.time - h.LastInput > .35f) { h.Move = Vector3.zero; h.Buttons = h.Pending = 0; }
            var p = h.Position.Value;
            bool air = h.Flying;
            if ((h.Pending & 2) != 0 && elapsed >= h.SkillAt)
            {
                h.SkillAt = elapsed + (air ? 6 : 2);
                if (air)
                {
                    foreach (var friend in new[] { King, Swan })
                        if (Range(friend.Position.Value, p) < 8) friend.Health.Value = Mathf.Min(100, friend.Health.Value + 30);
                    if (Range(p, Shrine) < 6) King.Village.Value = Mathf.Min(100, King.Village.Value + 12);
                    for (int j = 0; j < King.Units.Count; j++)
                    {
                        var u = King.Units[j];
                        if (Range(p, u.Point) > 8) continue;
                        if (j < 2) u.HP = 100;
                        else u.Mark = 5;
                        King.Units[j] = u;
                    }
                }
                else
                {
                    h.DodgeUntil = elapsed + .26f;
                    h.Dash = h.Move.sqrMagnitude > .01f ? h.Move.normalized : Vector3.back;
                }
                h.Animate(2);
            }
            h.Cooldown.Value = Mathf.Max(0, h.SkillAt - elapsed);
            if (!air && (h.Pending & 4) != 0)
            {
                King.Command.Value = 1 - King.Command.Value;
                h.Animate(3);
            }
            h.Pending = 0;
            p += dt * (elapsed < h.DodgeUntil ? h.Dash * 16 : h.Move * (air ? 7 : 5.8f));
            p.x = Mathf.Clamp(p.x, -11, 11);
            p.z = Mathf.Clamp(p.z, -9, 13);
            p.y = air ? Mathf.Clamp(p.y, 1.8f, 6) : 0;
            h.Position.Value = p;
            if (h.Buttons == 0 || elapsed < h.AttackAt) return;
            int target = Nearest(p, air ? 14 : 3.3f, air);
            if (target < 0) return;
            h.AttackAt = elapsed + (air ? 1.2f : .48f);
            if (air)
            {
                var unit = King.Units[target];
                unit.Mark = 6;
                King.Units[target] = unit;
            }
            else Hit(target, 24);
            h.Animate(1);
        }

        void Hit(int i, int damage)
        {
            var u = King.Units[i];
            if (u.HP <= 0) return;
            // A shield can be weakened alone, but only SWAN's mark lets allies break it.
            u.HP = Mathf.Max(u.Mark > 0 ? 0 : 1, u.HP - (u.Mark > 0 ? damage : damage / 3));
            if (u.HP == 0) King.Defeated.Value++;
            King.Units[i] = u;
        }

        void StepUnit(int i, float dt)
        {
            var u = King.Units[i];
            if (u.HP <= 0) return;
            bool guard = i < 2;
            Vector3 goal = Shrine;
            int victim = -1;
            float speed = 1.45f;
            if (guard)
            {
                speed = 4.2f;
                bool rally = King.Command.Value == 1;
                goal = (rally ? Flat(King.Position.Value) : Shrine) + new Vector3(i == 0 ? -1.8f : 1.8f, 0, 1.4f);
                victim = Nearest(goal, rally ? 7 : 4);
                if (victim >= 0) goal = King.Units[victim].Point;
            }
            else
            {
                u.Mark = Mathf.Max(0, u.Mark - dt);
                if (u.Mark > 0) speed *= .48f;
                float best = 4;
                for (int j = 0; j < 4; j++)
                {
                    if (j < 2 && King.Units[j].HP <= 0) continue;
                    Vector3 check = j < 2 ? King.Units[j].Point : j == 2 ? King.Position.Value : Swan.Position.Value;
                    float d = Range(u.Point, check);
                    if (d >= best || check.y > 4.5f) continue;
                    victim = j; goal = Flat(check); best = d;
                }
            }
            if (Range(u.Point, goal) > 1.25f) u.Point = Vector3.MoveTowards(u.Point, goal, dt * speed);
            else if (elapsed >= u.Next)
            {
                u.Next = elapsed + 1.25f;
                if (guard) { if (victim >= 0) Hit(victim, 9); }
                else if (victim < 0) King.Village.Value -= 8;
                else if (victim < 2)
                {
                    var ally = King.Units[victim]; ally.HP -= 10; King.Units[victim] = ally;
                }
                else
                {
                    var h = victim == 2 ? King : Swan;
                    if (elapsed >= h.DodgeUntil) h.Health.Value -= 7;
                }
            }
            King.Units[i] = u;
        }
    }
}
