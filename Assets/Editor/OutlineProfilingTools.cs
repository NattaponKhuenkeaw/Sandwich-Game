using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class OutlineProfilingTools
{
    const string Pass = "SRPDefaultUnlit";
    static readonly Dictionary<Material, bool> Original = new Dictionary<Material, bool>();
    static OutlineProfilingTools()
    {
        EditorApplication.playModeStateChanged += state => { if(state == PlayModeStateChange.ExitingPlayMode) Restore(); };
        AssemblyReloadEvents.beforeAssemblyReload += Restore;
        EditorApplication.quitting += Restore;
    }
    [MenuItem("Sandwich Game/Profiling/Outline OFF")]
    static void Disable()
    {
        int count = 0;
        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if(material.shader == null || material.shader.name != "SandwichGame/Simple Toon URP") continue;
            if(!Original.ContainsKey(material)) Original.Add(material, material.GetShaderPassEnabled(Pass));
            material.SetShaderPassEnabled(Pass, false);
            count++;
        }
        Debug.Log("Outline OFF: disabled SRPDefaultUnlit pass on " + count + " loaded Toon materials. Stop Play to restore original states.");
    }
    [MenuItem("Sandwich Game/Profiling/Outline ON")]
    static void Restore()
    {
        foreach(var entry in Original)
            if(entry.Key != null) entry.Key.SetShaderPassEnabled(Pass, entry.Value);
        Original.Clear();
    }
    [MenuItem("Sandwich Game/Profiling/Outline OFF", true)]
    [MenuItem("Sandwich Game/Profiling/Outline ON", true)]
    static bool CanUse() => EditorApplication.isPlaying;
}
