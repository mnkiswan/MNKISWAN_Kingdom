using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Kingdom;
using Unity.BossRoom.Gameplay.Configuration;

public static class BattleAssets
{
    static GameObject Rig(GameObject original)
    {
        var instance=Object.Instantiate(original);
        instance.name=original.name;
        try
        {
            foreach(var component in instance.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
                if(component)Object.DestroyImmediate(component);
            foreach(var component in instance.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(component);
            foreach(var component in instance.GetComponentsInChildren<ParticleSystem>(true))component.gameObject.SetActive(false);
            var animator=instance.GetComponentInChildren<Animator>();
            if(!animator)animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=null;
            animator.applyRootMotion=false;
            if(!animator.avatar)animator.avatar=AssetDatabase.LoadAllAssetsAtPath("Assets/Models/CharacterSet.fbx").OfType<UnityEngine.Avatar>().FirstOrDefault();
            Debug.Log($"RIG {original.name} animator={animator.name} avatar={animator.avatar} children="+string.Join(",",instance.transform.Cast<Transform>().Select(t=>t.name)));
            return PrefabUtility.SaveAsPrefabAsset(instance,$"Assets/MNKISWAN/Characters/{original.name}.prefab");
        }
        finally { Object.DestroyImmediate(instance); }
    }
    [MenuItem("MNKISWAN/Refresh battle references")]
    public static void Refresh()
    {
        const string path="Assets/MNKISWAN/Resources/BattleLibrary.asset";
        var data=AssetDatabase.LoadAssetAtPath<BattleLibrary>(path);
        if (!data) { data=ScriptableObject.CreateInstance<BattleLibrary>(); AssetDatabase.CreateAsset(data,path); }
        T Get<T>(string name) where T:Object
        {
            var assetPath=AssetDatabase.GetAllAssetPaths().First(p=>p.StartsWith("Assets/") && Path.GetFileName(p)==name);
            return AssetDatabase.LoadAssetAtPath<T>(assetPath);
        }
        GameObject[] Models(params string[] names)=>names.Select(n=>Get<GameObject>(n+".prefab")).ToArray();
        data.classes=new[]{"Tank","Archer","Rogue","Mage","Imp","VandalImp","ImpBoss"}
            .Select(n=>AssetDatabase.LoadAssetAtPath<CharacterClass>($"Assets/GameData/Character/{n}/{n}.asset")).ToArray();
        data.models=Models("PlayerGraphics_Tank_Boy","PlayerGraphics_Archer_Girl","PlayerGraphics_Rogue_Girl","PlayerGraphics_Mage_Boy","ImpGraphics","VandalImpGraphics","BossGraphics").Select(Rig).ToArray();
        data.rooms=Models("Entrance","TransitionArea","BossRoom","env_pillar","env_banner","env_torch2","env_floor_switch_glow","env_treasure_chest_ani","env_door_boss_ani","env_floor1","env_floor2","env_pot","env_wall1_base_straight_1","env_wall1_top_straight_1","env_rock","env_roots","env_lava","env_floor_grate");
        data.effects=Models("FX_Rogue_attack_1_Slash","FX_Caster_skill1_impact","FX_Buff","FX_ImpDefeat","FX_Boss_Defeat","FX_Boss_Leap_Ground pound","FX_IMP_TossAttack_Impact","FX_Archer_skill1_hit_1","FX_TankSkill2_hit","FX_IMP_attack_1_Slash","FX_Torch_Fire","FX_Revive","FX_RogueSkill2_Start","fx_ImpSpawner");
        data.clips=AssetDatabase.LoadAllAssetsAtPath("Assets/Models/CharacterSet.fbx").OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")).ToArray();
        data.sounds=new[]{"mn_imp_defeat_a","mn_imp_attk_a","mn_imp_tossed_attack_explode","charge_attack_end","archer_attk_a","defeat_a","Treasure Chest_open","mn_imp_call_for_help"}.Select(n=>Get<AudioClip>(n+".wav")).ToArray();
        data.navigation=AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>("Assets/Scenes/BossRoom/NavMesh-DungeonNavMesh.asset");
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        Debug.Log($"BATTLE assets: {data.models.Length} fighters, {data.clips.Length} clips, {data.effects.Length} effects");
    }
    public static void InspectMap()
    {
        Refresh();
        var instance=UnityEngine.AI.NavMesh.AddNavMeshData(BattleLibrary.Data.navigation);
        var map=UnityEngine.AI.NavMesh.CalculateTriangulation();
        using var writer=new StreamWriter("Logs/Nav.csv");
        foreach(var v in map.vertices)writer.WriteLine($"{v.x},{v.y},{v.z}");
        using var grid=new StreamWriter("Logs/Grid.txt");
        for(int z=85;z>=-24;z-=2)
        {
            grid.Write(z.ToString().PadLeft(3)+" ");
            for(int x=-30;x<130;x+=2)
                grid.Write(UnityEngine.AI.NavMesh.SamplePosition(new Vector3(x,0,z),out var hit,1,-1) ? "." : " ");
            grid.WriteLine();
        }
        instance.Remove();
    }
    public static void Build()
    {
        var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),"Builds/BattleWorld/MNKISWAN.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Battle build failed");
    }
}
