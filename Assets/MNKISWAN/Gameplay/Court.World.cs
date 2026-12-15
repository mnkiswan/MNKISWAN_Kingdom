using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using static Kingdom.Hero;
using static Kingdom.BattleLibrary;

namespace Kingdom
{
    public sealed partial class Court
    {
        NavMeshDataInstance mesh;
        readonly List<MeshRenderer> walls = new();
        Transform beacon;
        int sector = -1;
        Vector3 finale;
        void Dungeon()
        {
            mesh = NavMesh.AddNavMeshData(Data.navigation);
            for (int i = 0; i < 3; i++)
            {
                var room = Visual(Data.rooms[i], transform);
                foreach (var r in room.GetComponentsInChildren<MeshRenderer>())
                    if (r.bounds.max.y > 1.6f) walls.Add(r);
            }
            RenderSettings.ambientSkyColor = Grove.Tint(0xc4d5ff);
            RenderSettings.ambientEquatorColor = Grove.Tint(0x8680a4);
            RenderSettings.ambientGroundColor = Grove.Tint(0x754457);
            RenderSettings.fogColor = eye.backgroundColor = Grove.Tint(0x29203b);
            RenderSettings.fogEndDistance = 52;
            RenderSettings.sun.intensity = 1.3f;
            beacon = Grove.Node("Rally", transform, Vector3.zero);
            Grove.Ring(beacon, 3.5f, Ink.Mint, .16f);
            Grove.Ring(beacon, 3.2f, Ink.Gold, .07f);
            Visual(Data.rooms[6], beacon);
            var light = Grove.Node("Beacon", beacon, Vector3.up * 2).gameObject.AddComponent<Light>();
            light.color = Grove.Tint(Ink.Mint); light.range = 8; light.intensity = 9;
            for (int i = -1; i <= 1; i += 2)
            {
                var chest = Visual(Data.rooms[7], transform);
                chest.transform.position = new Vector3(110, 0, 38 + i * 6);
                chest.transform.Rotate(0, -90, 0);
            }
        }

        void Frame()
        {
            if (sector != King.Sector.Value)
            {
                sector = King.Sector.Value;
                if (sector > 0)
                {
                    music.PlayOneShot(Data.sounds[6]);
                    ArmyView.Fx(2, beacon.position, 2);
                }
                beacon.position = Defense.Shrine + Vector3.up * .12f;
            }
            beacon.gameObject.SetActive(phase == 2);
            bool air = local.Flying;
            if (phase >= 3)
            {
                eye.transform.position = finale + new Vector3(0, 2.3f, -7.45f);
                eye.transform.LookAt(finale + Vector3.up * 1.4f);
            }
            else
            {
                aim = Vector3.Lerp(aim, local.Position.Value, 1 - Mathf.Exp(-9 * Time.deltaTime));
                if (demo)
                {
                    float angle = (sector >= 2 ? 90 : 0) + Mathf.Sin(clock * .47f) * (air ? 30 : 19);
                    if (sector == 3 && Defense.Range(aim, Defense.Shrine) < 14) angle = 90 + Mathf.Sin(King.TimeInBattle.Value * .5f) * 65;
                    yaw = Mathf.LerpAngle(yaw, angle, Time.deltaTime * 2);
                }
                var dir = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
                float pull = sector == 3 ? Mathf.InverseLerp(27, 18, Defense.Range(aim, Defense.Shrine)) : 0;
                eye.transform.position = aim - dir * ((air ? 11 : 10) + pull * 5) + Vector3.up * ((air ? 10 : 8.5f) + pull * 5);
                eye.transform.LookAt(aim + dir * 2.4f + Vector3.up * (air ? -.8f : 1.65f) + Vector3.up * pull * 1.1f);
            }
            var delta = (phase >= 3 ? finale : aim) + Vector3.up - eye.transform.position;
            var ray = new Ray(eye.transform.position, delta);
            foreach (var r in walls)
            {
                var b = r.bounds; b.Expand(2.5f);
                r.forceRenderingOff = b.IntersectRay(ray, out float d) && d < delta.magnitude;
            }
        }
        void OnDestroy()
        {
            if (mesh.valid) mesh.Remove();
            foreach (var u in units) u.Dispose();
        }
    }
}
