using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectCombinedMeshDetails
{
    public static void Run()
    {
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi == null) return;

        List<string> lines = new List<string>();
        lines.Add("=== COMBINED MESH SUBMESH DETAILS ===");

        for (int i = 0; i < Mathf.Min(10, tdi.transform.childCount); i++)
        {
            var child = tdi.transform.GetChild(i);
            var mf = child.GetComponent<MeshFilter>();
            var mr = child.GetComponent<MeshRenderer>();
            if (mf != null && mf.sharedMesh != null)
            {
                var m = mf.sharedMesh;
                lines.Add(string.Format("Child[{0}] '{1}': mesh='{2}', subMeshCount={3}, totalVerts={4}, totalTris={5}, matCount={6}",
                    i, child.name, m.name, m.subMeshCount, m.vertexCount, m.triangles.Length / 3, mr.sharedMaterials.Length));
                for (int s = 0; s < Mathf.Min(5, m.subMeshCount); s++)
                {
                    var desc = m.GetSubMesh(s);
                    lines.Add(string.Format("  SubMesh[{0}]: indexCount={1}, indexStart={2}, baseVertex={3}, topology={4}",
                        s, desc.indexCount, desc.indexStart, desc.baseVertex, desc.topology));
                }
            }
        }

        // Test render: What if we disable 767 chunks and keep ONLY sub_Terrain0?
        for (int i = 1; i < tdi.transform.childCount; i++)
        {
            tdi.transform.GetChild(i).gameObject.SetActive(false);
        }

        var sv = SceneView.lastActiveSceneView;
        Vector3 camPos = sv.pivot - sv.rotation * Vector3.forward * sv.size;
        Quaternion camRot = sv.rotation;
        GameObject go = GameObject.Find("ExactCam");
        Camera cam = go.GetComponent<Camera>();
        RenderCam(cam, "Temp/Test_Only_Chunk0.png");

        // What if we keep ONLY chunk with mesh 3_7?
        int idx37 = -1;
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null && mf.sharedMesh.name.Contains("3_7"))
            {
                idx37 = i;
                break;
            }
        }
        if (idx37 != -1)
        {
            tdi.transform.GetChild(0).gameObject.SetActive(false);
            tdi.transform.GetChild(idx37).gameObject.SetActive(true);
            RenderCam(cam, "Temp/Test_Only_Mesh3_7.png");
        }

        // Restore all chunks
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            tdi.transform.GetChild(i).gameObject.SetActive(true);
        }

        File.WriteAllLines("Temp/CombinedMeshSubmeshDetails.txt", lines.ToArray());
        Debug.Log("[InspectCombinedMeshDetails] Done!");
    }

    private static void RenderCam(Camera cam, string path)
    {
        RenderTexture rt = RenderTexture.GetTemporary(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        cam.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        File.WriteAllBytes(path, tex.EncodeToPNG());
    }
}
