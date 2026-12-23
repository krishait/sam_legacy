using System.IO;
using UnityEngine;

public class InspectSkyMesh
{
    public static void Run()
    {
        string res = "";
        GameObject go = GameObject.Find("SurroundFront");
        if (go != null)
        {
            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                Mesh m = mf.sharedMesh;
                res = string.Format("SurroundFront Mesh '{0}': verts={1}, colors={2}, uvs={3}, normals={4}",
                    m.name, m.vertexCount, m.colors != null ? m.colors.Length : 0, m.uv != null ? m.uv.Length : 0, m.normals != null ? m.normals.Length : 0);
            }
            else
            {
                res = "No MeshFilter/Mesh on SurroundFront";
            }
        }
        else
        {
            res = "SurroundFront not in scene";
        }
        File.WriteAllText("Temp/sky_mesh.txt", res);
        Debug.Log(res);
    }
}
