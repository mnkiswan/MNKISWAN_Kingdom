using UnityEngine;
using Unity.BossRoom.Gameplay.Configuration;

namespace Kingdom
{
    // References to source assets. The original dungeon, prefabs and game data remain editable.
    public sealed class BattleLibrary : ScriptableObject
    {
        public CharacterClass[] classes;
        public GameObject[] models, rooms, effects;
        public AnimationClip[] clips;
        public AudioClip[] sounds;
        public UnityEngine.AI.NavMeshData navigation;
        static BattleLibrary library;
        public static BattleLibrary Data => library ? library : library = Resources.Load<BattleLibrary>("BattleLibrary");

        public static GameObject Visual(GameObject original, Transform parent)
        {
            // Never start the sample NPC AI, hit detection, network or injection scripts on a visual proxy.
            var container = Grove.Node(original.name, parent, Vector3.zero);
            container.gameObject.SetActive(false);
            var copy = Instantiate(original, container, false);
            copy.transform.localPosition = Vector3.zero; copy.SetActive(true);
            foreach (var behaviour in copy.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
            foreach (var c in copy.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            foreach (var a in copy.GetComponentsInChildren<AudioSource>(true)) a.enabled = false;
            foreach (var b in copy.GetComponentsInChildren<Rigidbody>(true)) b.isKinematic = true;
            foreach (var animator in copy.GetComponentsInChildren<Animator>(true))
            {
                animator.fireEvents = false;
                animator.applyRootMotion = false;
                animator.runtimeAnimatorController = null;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            container.gameObject.SetActive(true);
            return container.gameObject;
        }
    }
}
