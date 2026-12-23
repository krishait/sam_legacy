// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectLiveWeapon
{
    public static void Run()
    {
        var go = GameObject.Find("weapon_pian");
        if (go == null)
        {
            var all = Object.FindObjectsOfType<MeshRenderer>();
            foreach (var mr in all)
            {
                if (mr.name.Contains("weapon_pian"))
                {
                    go = mr.gameObject;
                    break;
                }
            }
        }

        if (go == null)
        {
            File.WriteAllText("Temp/live_weapon_inspect.txt", "weapon_pian NOT FOUND");
            return;
        }

        var rend = go.GetComponent<MeshRenderer>();
        var mf = go.GetComponent<MeshFilter>();
        var mat = rend != null ? rend.sharedMaterial : null;
        var shader = mat != null ? mat.shader : null;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Found: " + go.name + " path=" + GetPath(go.transform));
        sb.AppendLine("Layer: " + go.layer + " (" + LayerMask.LayerToName(go.layer) + ")");
        sb.AppendLine("Mesh: " + (mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "null"));
        if (mf != null && mf.sharedMesh != null)
        {
            sb.AppendLine("  vertices: " + mf.sharedMesh.vertexCount);
            sb.AppendLine("  has colors: " + (mf.sharedMesh.colors != null && mf.sharedMesh.colors.Length > 0));
            sb.AppendLine("  has uv: " + (mf.sharedMesh.uv != null && mf.sharedMesh.uv.Length > 0));
            sb.AppendLine("  has normals: " + (mf.sharedMesh.normals != null && mf.sharedMesh.normals.Length > 0));
        }
        sb.AppendLine("Material: " + (mat != null ? mat.name : "null"));
        if (mat != null)
        {
            sb.AppendLine("  shader: " + (shader != null ? shader.name : "null"));
            sb.AppendLine("  shader isSupported: " + (shader != null ? shader.isSupported.ToString() : "false"));
            sb.AppendLine("  shader messages: " + (shader != null ? ShaderUtil.GetShaderMessageCount(shader) : 0));
            if (shader != null && ShaderUtil.GetShaderMessageCount(shader) > 0)
            {
                foreach (var msg in ShaderUtil.GetShaderMessages(shader))
                {
                    sb.AppendLine("    msg: " + msg.severity + " " + msg.message + " line " + msg.line);
                }
            }
            sb.AppendLine("  renderQueue: " + mat.renderQueue);
            sb.AppendLine("  mainTexture: " + (mat.mainTexture != null ? mat.mainTexture.name : "null"));
            if (mat.HasProperty("_tintColor")) sb.AppendLine("  _tintColor: " + mat.GetColor("_tintColor"));
            if (mat.HasProperty("_TintColor")) sb.AppendLine("  _TintColor: " + mat.GetColor("_TintColor"));
            if (mat.HasProperty("_Color")) sb.AppendLine("  _Color: " + mat.GetColor("_Color"));
        }

        File.WriteAllText("Temp/live_weapon_inspect.txt", sb.ToString());
    }

    private static string GetPath(Transform t)
    {
        if (t.parent == null) return t.name;
        return GetPath(t.parent) + "/" + t.name;
    }
}
