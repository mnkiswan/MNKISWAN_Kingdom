using UnityEngine;
using UnityEngine.AI;
using static Kingdom.Hero;

namespace Kingdom
{
    // Only the host ticks this simulation. Clients send intent, never hits or positions.
    internal sealed class Defense
    {
        public static readonly Vector3 Start = new(33, 0, -9);
        static readonly Vector3[] Gates = { new(34, 0, 9), new(38, 0, 37), new(67, 0, 38), new(102, 0, 38) };
        public static readonly string[] Names = { "Entrance", "Crossroads", "The causeway", "Boss Room" };
        public static Vector3 Shrine => Gates[King.Sector.Value];
        static readonly int[] Counts = { 6, 8, 8, 6 };
        static readonly Vector3[] Formation = { new(-2, 0, 2), new(-3, 0, -2), new(2, 0, 2), new(3, 0, -2) };
        static readonly NavMeshPath Route = new();
        static readonly Vector3[] Corners = new Vector3[64];
        float elapsed;
        bool resumed, reinforcements;
        public static int MaxHP(int type)
        {
            int hp = BattleLibrary.Data.classes[type].BaseHP.Value;
            return Mathf.Max(1, type < 4 ? hp / 8 : type == 4 ? hp * 3 : type == 6 ? hp * 2 : hp);
        }
        public static Vector3 Ground(Vector3 p, float distance = 5)
            => NavMesh.SamplePosition(Flat(p), out var hit, distance, NavMesh.AllAreas) ? Flat(hit.position) : Flat(p);
        public static Vector3 Toward(Vector3 p, Vector3 goal)
        {
            p = Ground(p); goal = Ground(goal);
            if (NavMesh.Raycast(p, goal, out _, NavMesh.AllAreas) && NavMesh.CalculatePath(p, goal, NavMesh.AllAreas, Route) && Route.GetCornersNonAlloc(Corners) > 1)
                goal = Corners[1];
            return Flat(goal - p).normalized;
        }
        static Vector3 Walk(Vector3 p, Vector3 step)
        {
            p = Flat(p);
            if (NavMesh.Raycast(p, p + step, out var hit, NavMesh.AllAreas))
                step = Vector3.ProjectOnPlane(step, hit.normal);
            return NavMesh.SamplePosition(p + step, out var dest, .4f, NavMesh.AllAreas) ? Flat(dest.position) : p;
        }
        void Spawn(int type, Vector3 p)
        {
            King.Units.Add(new Fighter { Point = Ground(p), Type = type, HP = MaxHP(type), Next = elapsed + .75f });
        }
        void Enter(int sector)
        {
            King.Sector.Value = sector;
            King.Phase.Value = 1;
            King.Progress.Value = 0;
            foreach (var h in new[] { King, Swan }) h.Health.Value = Mathf.Min(100, h.Health.Value + 25);
            for (int i = 0; i < Counts[sector]; i++)
            {
                float a = i * 2.4f;
                Spawn(sector == 3 && i == 0 ? 6 : i % 3 == 2 ? 5 : 4, Shrine + new Vector3(Mathf.Cos(a) * 4, 0, Mathf.Sin(a) * 4));
            }
            Debug.Log("KINGDOM enter " + Names[sector]);
        }

        public static Vector3 Flat(Vector3 p) => new(p.x, 0, p.z);
        public static float Range(Vector3 a, Vector3 b) => Flat(a - b).magnitude;

        public static int Nearest(Vector3 p, float radius, bool preferUnmarked = false)
        {
            int result = -1;
            float best = float.PositiveInfinity;
            for (int i = 4; i < King.Units.Count; i++)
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
                    for (int i = 0; i < 4; i++) Spawn(i, Start + Formation[i]);
                    Enter(0);
                }
            }
            elapsed += dt;
            King.TimeInBattle.Value = elapsed;
            StepHero(King, dt);
            StepHero(Swan, dt);
            for (int i = 0; i < King.Units.Count; i++) StepUnit(i, dt);
            if (King.Health.Value <= 0 || Swan.Health.Value <= 0)
            {
                King.Phase.Value = 4;
                return;
            }
            if (King.Defeated.Value == King.Units.Count - 4)
            {
                King.Phase.Value = 2;
                bool together = Range(King.Position.Value, Shrine) < 3.5f && Range(Swan.Position.Value, Shrine) < 3.5f;
                King.Progress.Value = Mathf.Clamp01(King.Progress.Value + (together ? dt / 2.5f : -dt / 4));
                if (King.Progress.Value >= 1)
                {
                    if (King.Sector.Value == 3) King.Phase.Value = 3;
                    else Enter(King.Sector.Value + 1);
                }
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
                    for (int j = 0; j < King.Units.Count; j++)
                    {
                        var u = King.Units[j];
                        if (Range(p, u.Point) > 8) continue;
                        if (u.HP <= 0) continue; if (j < 4) u.HP = Mathf.Min(MaxHP(j), u.HP + 40);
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
            var step = dt * (elapsed < h.DodgeUntil ? h.Dash * 16 : h.Move * (air ? 7 : 5.8f));
            p = Walk(p, Flat(step)) + Vector3.up * (air ? Mathf.Clamp(p.y + step.y, 1.8f, 6) : 0);
            h.Position.Value = p;
            if (h.Buttons == 0 || elapsed < h.AttackAt) return;
            int target = Nearest(p, air ? 14 : 4.2f, air);
            if (target < 0) return;
            h.AttackAt = elapsed + (air ? 1.2f : .48f);
            if (air)
            {
                var unit = King.Units[target];
                unit.Mark = 6;
                King.Units[target] = unit;
            }
            else
            {
                for (int i = 4; i < King.Units.Count; i++)
                    if (Range(King.Units[i].Point, p) < 4.25f) Hit(i, i == target ? 30 : 16);
            }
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

        void Damage(int victim, int amount)
        {
            if (victim < 4)
            {
                var ally = King.Units[victim];
                ally.HP = Mathf.Max(0, ally.HP - amount);
                King.Units[victim] = ally;
                return;
            }
            var h = victim == 4 ? King : Swan;
            if (elapsed >= h.DodgeUntil) h.Health.Value = Mathf.Max(0, h.Health.Value - amount);
        }

        Vector3 At(int j) => j < 4 ? King.Units[j].Point : j == 4 ? King.Position.Value : Swan.Position.Value;
        void StepUnit(int i, float dt)
        {
            var u = King.Units[i];
            if (u.HP <= 0) return;
            int type = u.Type;
            bool ally = i < 4, boss = type == 6;
            var stats = BattleLibrary.Data.classes[type];
            var action = stats.Skill1.Config;
            float reach = Mathf.Clamp(action.Range, 1.9f, 10);
            int damage = Mathf.Max(6, action.Amount);
            float speed = stats.Speed * (ally ? 1.25f : boss ? .82f : .68f);
            int victim = -1;
            Vector3 goal;
            if (ally)
            {
                var leader = At(King.Command.Value == 0 ? 4 : 5);
                goal = Ground(Flat(leader) + Formation[i]);
                victim = Nearest(leader, 10);
                if (victim >= 0) { goal = King.Units[victim].Point; if (King.Units[victim].Type == 6) reach = Mathf.Max(reach, 3.7f); }
                if (type == 3 && elapsed >= u.Next && Range(u.Point, leader) < 10 && (King.Health.Value < 76 || Swan.Health.Value < 76))
                {
                    var h = King.Health.Value < Swan.Health.Value ? King : Swan;
                    h.Health.Value += 12;
                    u.Aim = h.Position.Value; u.Sequence++; u.Next = elapsed + 3;
                    King.Units[i] = u; return;
                }
            }
            else
            {
                if (boss && !reinforcements && u.HP <= MaxHP(type) / 2)
                {
                    reinforcements = true;
                    for (int k = 0; k < 4; k++) Spawn(k % 2 + 4, u.Point + Formation[k] * 2);
                }
                u.Mark = Mathf.Max(0, u.Mark - dt);
                if (u.Mark > 0) speed *= .73f;
                if (u.Impact > 0)
                {
                    if (elapsed >= u.Impact)
                    {
                        for (int j = 0; j < 6; j++) if (Range(At(j), u.Aim) < (boss ? 5 : 2.4f) && (boss || At(j).y < 4.5f))
                            Damage(j, boss ? 22 : 10);
                        u.Impact = 0;
                        if (boss)
                        {
                            var axis = Flat(u.Point - u.Aim);
                            if (axis.sqrMagnitude < .01f) axis = Vector3.right;
                            u.Point = Ground(u.Aim + axis.normalized * 3.2f);
                        }
                    }
                    King.Units[i] = u; return;
                }
                float best = float.MaxValue;
                goal = King.Position.Value;
                for (int j = 0; j < 6; j++)
                {
                    if (j < 4 && King.Units[j].HP <= 0) continue;
                    var p = At(j);
                    float d = Range(p, u.Point);
                    if (d >= best || !boss && p.y > 4.5f) continue;
                    best = d; victim = j; goal = Flat(p);
                }
                if (boss) { reach = 9; goal = King.Position.Value; victim = 4; }
            }
            float dist = Range(goal, u.Point);
            if (dist > (victim < 0 ? .45f : reach))
            {
                Vector3 dir = Toward(u.Point, goal);
                for (int j = ally ? 0 : 4; j < (ally ? 4 : King.Units.Count); j++)
                {
                    var other = King.Units[j];
                    if (j == i || other.HP <= 0) continue;
                    var offset = u.Point - other.Point;
                    if (offset.sqrMagnitude < 1.6f) dir += offset.normalized * .7f;
                }
                u.Point = Walk(u.Point, dir.normalized * dt * speed);
            }
            else if (victim >= 0 && elapsed >= u.Next)
            {
                u.Aim = goal; u.Sequence++;
                u.Next = elapsed + (boss ? (reinforcements ? 2.35f : 3.2f) : type == 5 ? 2.5f : Mathf.Max(type == 2 ? .63f : 1, action.DurationSeconds));
                if (ally) Hit(victim, damage);
                else if (type >= 5) u.Impact = elapsed + (boss ? 1.35f : .88f);
                else Damage(victim, damage / 2);
            }
            King.Units[i] = u;
        }

    }
}
