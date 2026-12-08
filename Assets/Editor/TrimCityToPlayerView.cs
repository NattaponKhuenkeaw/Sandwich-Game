using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class TrimCityToPlayerView
{
    const string Request = "Temp/TrimCityExact.request";
    static TrimCityToPlayerView() { EditorApplication.delayCall += Run; }
    [MenuItem("Sandwich Game/Scene/Keep City In Player View")]
    static void FromMenu() { File.WriteAllText(Request, "apply"); Run(); }
    static void Run()
    {
        if (!File.Exists(Request)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        { EditorApplication.delayCall += Run; return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Delete(Request);
        try
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/SampleScene.unity");
            if (!scene.IsValid() || !scene.isLoaded) throw new Exception("Open SampleScene first.");
            var roots = scene.GetRootGameObjects();
            var camera = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true)).First(c => c.CompareTag("MainCamera"));
            var city = roots.First(r => r.name.StartsWith("POLYGON"));
            var directory = "Designs/Backups/CityExact/" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            Directory.CreateDirectory(directory);
            // Capture current in-memory scene as well, including pre-existing unsaved edits.
            var copy = "Assets/Scenes/CityExactTemporaryBackup.unity";
            if (File.Exists(copy)) throw new Exception("Backup path already exists.");
            if (!EditorSceneManager.SaveScene(scene, copy, true)) throw new Exception("Backup failed.");
            File.Move(copy, directory + "/SampleScene.unity");
            if (File.Exists(copy + ".meta")) File.Move(copy + ".meta", directory + "/SampleScene.unity.meta");
            var oldAspect = camera.aspect;
            camera.aspect = 16f / 9f;
            var planes = GeometryUtility.CalculateFrustumPlanes(camera);
            camera.aspect = oldAspect;
            var before = city.GetComponentsInChildren<Renderer>(true);
            var outside = new HashSet<Renderer>(before.Where(r => !GeometryUtility.TestPlanesAABB(planes, r.bounds)));
            var lines = new List<string> { "Camera " + camera.transform.position + " FOV " + camera.fieldOfView + "; aspect 16:9; no padding", "Before " + before.Length, "Outside " + outside.Count, "Backup " + directory };
            if (outside.Count == before.Length) throw new Exception("Refusing to remove the entire city.");
            if (PrefabUtility.IsPartOfPrefabInstance(city))
                PrefabUtility.UnpackPrefabInstance(city, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Prune(city.transform, outside, lines);
            // Keep complete building meshes; only remove objects fully outside the view.
            lines.Add("After " + city.GetComponentsInChildren<Renderer>(true).Length);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Scene save failed.");
            File.WriteAllLines("Temp/TrimCityExact.txt", lines);
            AssetDatabase.Refresh();
        }
        catch (Exception e) { File.WriteAllText("Temp/TrimCityExact.txt", e.ToString()); Debug.LogException(e); }
    }

    struct Vertex
    {
        public Vector3 p, n;
        public Vector4 t;
        public Vector2 uv, uv2;
        public Color color;
        public int original;
        public static Vertex Between(Vertex a, Vertex b, float f) => new Vertex {
            p = Vector3.LerpUnclamped(a.p,b.p,f), n = Vector3.LerpUnclamped(a.n,b.n,f).normalized,
            t = Vector4.LerpUnclamped(a.t,b.t,f), uv = Vector2.LerpUnclamped(a.uv,b.uv,f),
            uv2 = Vector2.LerpUnclamped(a.uv2,b.uv2,f), color = Color.LerpUnclamped(a.color,b.color,f), original = -1
        };
    }

    static void ClipBoundaryMeshes(GameObject city, Plane[] planes, List<string> lines)
    {
        const string folder = "Assets/Visuals/CityPlayerViewMeshes";
        Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        int clipped = 0;
        foreach (var filter in city.GetComponentsInChildren<MeshFilter>(true))
        {
            var renderer = filter.GetComponent<MeshRenderer>();
            var mesh = filter.sharedMesh;
            if (renderer == null || mesh == null) continue;
            var b = renderer.bounds;
            bool inside = true;
            foreach (var plane in planes)
                if (plane.GetDistanceToPoint(b.center) - Vector3.Dot(Abs(plane.normal), b.extents) < 0) { inside = false; break; }
            if (inside) continue;
            if (!mesh.isReadable) { lines.Add("Unreadable mesh retained: " + filter.name); continue; }
            var positions = mesh.vertices; var normals = mesh.normals; var tangents = mesh.tangents;
            var uv = mesh.uv; var uv2 = mesh.uv2; var colors = mesh.colors;
            var input = new Vertex[positions.Length];
            for (int j=0;j<input.Length;j++) input[j] = new Vertex {
                p=positions[j], n=normals.Length==positions.Length?normals[j]:Vector3.up,
                t=tangents.Length==positions.Length?tangents[j]:new Vector4(1,0,0,1),
                uv=uv.Length==positions.Length?uv[j]:Vector2.zero, uv2=uv2.Length==positions.Length?uv2[j]:Vector2.zero,
                color=colors.Length==positions.Length?colors[j]:Color.white, original=j };
            var output = new List<Vertex>(); var reuse = new Dictionary<int,int>(); var indices = new List<int>[mesh.subMeshCount];
            var polygon = new List<Vertex>(12); var scratch = new List<Vertex>(12);
            for (int sub=0;sub<mesh.subMeshCount;sub++)
            {
                if (mesh.GetTopology(sub) != MeshTopology.Triangles)
                    throw new Exception("City mesh is not triangles: " + mesh.name);
                indices[sub] = new List<int>(); var triangles=mesh.GetTriangles(sub);
                for (int k=0;k<triangles.Length;k+=3)
                {
                    polygon.Clear(); polygon.Add(input[triangles[k]]);polygon.Add(input[triangles[k+1]]);polygon.Add(input[triangles[k+2]]);
                    foreach(var plane in planes)
                    {
                        scratch.Clear(); if(polygon.Count==0)break;
                        var a=polygon[polygon.Count-1]; float da=plane.GetDistanceToPoint(filter.transform.TransformPoint(a.p));
                        foreach(var vertex in polygon)
                        {
                            float db=plane.GetDistanceToPoint(filter.transform.TransformPoint(vertex.p));
                            if((da>=0)!=(db>=0))scratch.Add(Vertex.Between(a,vertex,da/(da-db)));
                            if(db>=0)scratch.Add(vertex);
                            a=vertex;da=db;
                        }
                        var swap=polygon;polygon=scratch;scratch=swap;
                    }
                    for(int k2=1;k2+1<polygon.Count;k2++)
                    {
                        foreach(var vertex in new[]{polygon[0],polygon[k2],polygon[k2+1]})
                        {
                            int index;
                            if(vertex.original<0 || !reuse.TryGetValue(vertex.original,out index))
                            { index=output.Count;output.Add(vertex);if(vertex.original>=0)reuse[vertex.original]=index; }
                            indices[sub].Add(index);
                        }
                    }
                }
            }
            if(output.Count==0) { renderer.enabled=false;lines.Add("Empty boundary mesh: "+filter.name);continue; }
            var result=new Mesh { name=mesh.name+"_PlayerView", indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            result.SetVertices(output.Select(v=>v.p).ToList());
            if(normals.Length==positions.Length)result.SetNormals(output.Select(v=>v.n).ToList());
            if(tangents.Length==positions.Length)result.SetTangents(output.Select(v=>v.t).ToList());
            if(uv.Length==positions.Length)result.SetUVs(0,output.Select(v=>v.uv).ToList());
            if(uv2.Length==positions.Length)result.SetUVs(1,output.Select(v=>v.uv2).ToList());
            if(colors.Length==positions.Length)result.SetColors(output.Select(v=>v.color).ToList());
            result.subMeshCount=indices.Length;
            for(int sub=0;sub<indices.Length;sub++)result.SetTriangles(indices[sub],sub);
            result.RecalculateBounds();
            var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/CityMesh_"+clipped+".asset");
            AssetDatabase.CreateAsset(result,path);filter.sharedMesh=result;
            foreach(var collider in filter.GetComponents<MeshCollider>())if(collider.sharedMesh==mesh)collider.sharedMesh=result;
            lines.Add("Clipped "+filter.name+": "+positions.Length+" -> "+output.Count+" vertices");clipped++;
        }
        AssetDatabase.SaveAssets(); lines.Add("Clipped boundary meshes: "+clipped);
    }
    static Vector3 Abs(Vector3 value) => new Vector3(Mathf.Abs(value.x),Mathf.Abs(value.y),Mathf.Abs(value.z));
    static void Prune(Transform parent, HashSet<Renderer> outside, List<string> lines)
    {
        foreach (var child in parent.Cast<Transform>().ToArray())
        {
            var renderers = child.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length > 0 && renderers.All(outside.Contains))
            { lines.Add("Removed " + child.name + " / " + renderers.Length); UnityEngine.Object.DestroyImmediate(child.gameObject); }
            else
            {
                Prune(child, outside, lines);
                foreach (var renderer in child.GetComponents<Renderer>())
                    if (outside.Contains(renderer))
                    {
                        UnityEngine.Object.DestroyImmediate(renderer);
                        var filter = child.GetComponent<MeshFilter>();
                        if (filter != null) UnityEngine.Object.DestroyImmediate(filter);
                    }
            }
        }
    }
}
