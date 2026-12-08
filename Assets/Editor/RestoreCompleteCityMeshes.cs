using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class RestoreCompleteCityMeshes
{
    static RestoreCompleteCityMeshes() { EditorApplication.delayCall += Restore; }
    static void Restore()
    {
        const string request = "Temp/RestoreCityMeshes.request";
        if (!File.Exists(request)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        { EditorApplication.delayCall += Restore; return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Delete(request);
        try
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/SampleScene.unity");
            if(!scene.isLoaded)throw new Exception("SampleScene must be open.");
            var source=File.ReadAllText("Designs/Backups/CityExact/20261207-093534/SampleScene.unity");
            var refs=new Dictionary<ulong,Tuple<long,string>>();
            foreach(Match block in Regex.Matches(source,@"(?m)^--- !u!33 &(\d+)\n([\s\S]*?)(?=^--- !u!|\z)"))
            {
                var mesh=Regex.Match(block.Groups[2].Value,@"m_Mesh: \{fileID: (-?\d+), guid: (\w+)");
                if(mesh.Success)refs[ulong.Parse(block.Groups[1].Value)]=Tuple.Create(long.Parse(mesh.Groups[1].Value),mesh.Groups[2].Value);
            }
            var roots=scene.GetRootGameObjects();int restored=0;
            var fallback=new Dictionary<string,Tuple<long,string>>();
            var clipped=File.ReadAllText("Designs/Backups/CityMeshRestore-20261207/SampleScene.unity");
            foreach(Match block in Regex.Matches(clipped,@"(?m)^--- !u!33 &(\d+)\n([\s\S]*?)(?=^--- !u!|\z)"))
            {
                var match=Regex.Match(block.Groups[2].Value,@"m_Mesh: \{fileID: (-?\d+), guid: (\w+)");
                if(match.Success && refs.TryGetValue(ulong.Parse(block.Groups[1].Value),out var originalReference))
                    fallback[match.Groups[2].Value]=originalReference;
            }
            foreach(var filter in roots.SelectMany(r=>r.GetComponentsInChildren<MeshFilter>(true)))
            {
                if(filter.sharedMesh==null || !AssetDatabase.GetAssetPath(filter.sharedMesh).StartsWith("Assets/Visuals/CityPlayerViewMeshes/"))continue;
                var id=GlobalObjectId.GetGlobalObjectIdSlow(filter).targetObjectId;
                if(!refs.TryGetValue(id,out var reference))
                {
                    var clippedGuid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(filter.sharedMesh));
                    if(!fallback.TryGetValue(clippedGuid,out reference))throw new Exception("Missing original mesh for "+filter.name);
                }
                var path=AssetDatabase.GUIDToAssetPath(reference.Item2);
                Mesh original=null;
                foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>())
                    if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset,out string guid,out long localId) && localId==reference.Item1){original=asset;break;}
                if(original==null)throw new Exception("Original mesh not found: "+path);
                var previous=filter.sharedMesh;
                Undo.RecordObject(filter,"Restore complete city mesh");filter.sharedMesh=original;
                foreach(var collider in filter.GetComponents<MeshCollider>())if(collider.sharedMesh==previous)collider.sharedMesh=original;
                restored++;
            }
            int enabled=0;
            var originalEnabled=new Dictionary<ulong,bool>();
            foreach(Match block in Regex.Matches(source,@"(?m)^--- !u!23 &(\d+)\n([\s\S]*?)(?=^--- !u!|\z)"))
            {var match=Regex.Match(block.Groups[2].Value,@"m_Enabled: (\d+)");if(match.Success)originalEnabled[ulong.Parse(block.Groups[1].Value)]=match.Groups[1].Value=="1";}
            foreach(var renderer in roots.SelectMany(r=>r.GetComponentsInChildren<MeshRenderer>(true)))
            {var id=GlobalObjectId.GetGlobalObjectIdSlow(renderer).targetObjectId;if(originalEnabled.TryGetValue(id,out bool value) && renderer.enabled!=value){Undo.RecordObject(renderer,"Restore city renderer");renderer.enabled=value;enabled++;}}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.WriteAllText("Temp/RestoreCityMeshes.txt","Restored meshes: "+restored+"; renderer states: "+enabled);
        }
        catch(Exception e){File.WriteAllText("Temp/RestoreCityMeshes.txt",e.ToString());Debug.LogException(e);}
    }
}
