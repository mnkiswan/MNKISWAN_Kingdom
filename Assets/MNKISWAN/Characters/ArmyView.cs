using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using static Kingdom.BattleLibrary;
using static Kingdom.Grove;

namespace Kingdom
{
    // All gameplay decisions are replicated. This presenter owns only a local rig and VFX.
    internal sealed class ArmyView
    {
        static readonly string[] Prefix = { "", "archer ", "rogue ", "mage ", "imp ", "imp ", "boss " };
        readonly int type;
        readonly Transform mark, warning;
        readonly PlayableGraph graph;
        AnimationPlayableOutput output;
        AnimationClipPlayable motion;
        string current;
        float stateUntil;
        int hp, sequence;
        public Transform Root { get; }
        public float Height => type == 6 ? 6.5f : type == 5 ? 2.9f : 2.2f;

        public ArmyView(Fighter unit)
        {
            type = unit.Type;
            hp = unit.HP;
            Root = Node(Data.classes[type].name, null, unit.Point);
            var model = Visual(Data.models[type], Root);
            model.transform.localScale = Vector3.one * (type == 6 ? .89f : type == 4 ? 1.17f : 1.05f);
            var animator = model.GetComponentInChildren<Animator>();
            graph = PlayableGraph.Create("Battle " + Root.name);
            output = AnimationPlayableOutput.Create(graph, "CharacterSet", animator);
            Play("idle");
            graph.Play();
            mark = Node("SWAN mark", Root, Vector3.up * Height);
            for (int s = -1; s <= 1; s += 2)
                Shape(mark, PrimitiveType.Cube, Ink.Gold, .18f * s, 0, 0, .54f, .16f, .16f, s * 38);
            warning = Node("Impact area", null, Vector3.zero);
            if (type >= 5) Ring(warning, type == 6 ? 5 : 2.4f, 0xff4425, .22f);
            warning.gameObject.SetActive(false);
            if (unit.HP <= 0) { Root.gameObject.SetActive(false); return; }
            if (type >= 4) Fx(13, unit.Point, 1.35f);
        }

        void Play(string name)
        {
            string key = Prefix[type] + name;
            if (key == current) return;
            var clip = System.Array.Find(Data.clips, c => c.name == key);
            if (!clip) return;
            if (motion.IsValid()) graph.DestroyPlayable(motion);
            motion = AnimationClipPlayable.Create(graph, clip);
            output.SetSourcePlayable(motion);
            current = key;
        }

        public static void Fx(int index, Vector3 point, float life = 1.1f, float size = 1)
        {
            var go = Visual(Data.effects[index], null);
            go.transform.position = point;
            go.transform.localScale = Vector3.one * size;
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>())
                if (!ps.isPlaying) ps.Play(false);
            Object.Destroy(go, life);
        }
        public void Dispose() { if (graph.IsValid()) graph.Destroy(); }

        public void Render(Fighter u, float now, Camera eye, AudioSource audio)
        {
            bool winding = u.Impact > now;
            warning.gameObject.SetActive(winding && hp > 0);
            warning.position = u.Aim + Vector3.up * .15f;
            if (hp <= 0) return;
            bool boss = type == 6;
            var delta = u.Point - Root.position;
            Root.position = Vector3.Lerp(Root.position, u.Point, 1 - Mathf.Exp(-16 * Time.deltaTime));
            Vector3 facing = winding || u.Sequence != sequence || now < stateUntil ? u.Aim - Root.position : delta;
            if (Defense.Flat(facing).sqrMagnitude > .002f)
                Root.rotation = Quaternion.Slerp(Root.rotation, Quaternion.LookRotation(Defense.Flat(facing)), Time.deltaTime * 16);
            mark.gameObject.SetActive(u.Mark > 0);
            mark.rotation = eye.transform.rotation;
            if (u.HP < hp && u.HP > 0) Fx(type >= 4 ? 7 : 9, u.Point + Vector3.up, .55f, .65f);
            if (u.HP <= 0)
            {
                hp = 0;
                warning.gameObject.SetActive(false); mark.gameObject.SetActive(false);
                Play(boss ? "defeat start" : type >= 4 ? "defeat" : "fall");
                Fx(boss ? 4 : 3, u.Point, 2, boss ? 1 : .66f);
                if (type >= 4) audio.PlayOneShot(Data.sounds[boss ? 5 : 0], boss ? .92f : .38f);
                Object.Destroy(Root.gameObject, boss ? 2.2f : .82f);
                return;
            }
            hp = u.HP;
            if (u.Sequence != sequence)
            {
                sequence = u.Sequence;
                Play(boss ? "leap attack" : type == 5 ? "toss attack" : type == 0 ? "attack" : "attack1");
                stateUntil = now + (boss ? 1.35f : .55f);
                if (type == 1 || type == 3 || type >= 5)
                {
                    var bolt = Node("Arc", null, Root.position + Vector3.up * 1.4f);
                    Shape(bolt, PrimitiveType.Sphere, type >= 4 ? 0xff6525 : Ink.Mint, 0, 0, 0, .38f, .38f, .38f);
                    bolt.gameObject.AddComponent<Arc>().Launch(u.Aim, Mathf.Max(.24f, u.Impact - now), type == 5 ? 6 : boss ? 5 : type == 1 ? 7 : 1);
                }
                else Fx(type == 4 ? 9 : 8, u.Aim + Vector3.up * .7f, .6f, .55f);
                if (boss || type == 1 || type == 5) audio.PlayOneShot(Data.sounds[boss ? 3 : type == 5 ? 2 : 4], boss ? .85f : .27f);
            }
            else if (now >= stateUntil) Play(delta.sqrMagnitude > .003f ? "run" : "idle");
            if (motion.IsValid() && motion.GetTime() >= motion.GetAnimationClip().length) motion.SetTime(0);
        }
    }
    internal sealed class Arc : MonoBehaviour
    {
        Vector3 a, b;
        float t, duration;
        int effect;
        public void Launch(Vector3 end, float seconds, int id)
        {
            a = transform.position; b = end; duration = seconds; effect = id;
        }
        void Update()
        {
            t += Time.deltaTime / duration;
            transform.position = Vector3.Lerp(a, b, t) + Vector3.up * (4 * t * (1 - t) * Mathf.Min(4, duration * 6));
            if (t < 1) return;
            ArmyView.Fx(effect, b, 1.4f, effect == 5 ? 1 : .75f);
            Destroy(gameObject);
        }
    }
}
