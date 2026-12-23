using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectMeshGeometry
{
    public static void Run()
    {
        try
        {
            var mesh43 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 4_3.asset");
            var mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

            StringWriter sw = new StringWriter();
            sw.WriteLine("=== MESH 4_3 ===");
            if (mesh43 != null)
            {
                sw.WriteLine("Verts: " + mesh43.vertexCount + ", Bounds: " + mesh43.bounds);
                sw.WriteLine("Normals: " + (mesh43.normals != null ? mesh43.normals.Length : 0));
                sw.WriteLine("UV count: " + (mesh43.uv != null ? mesh43.uv.Length : 0));
                sw.WriteLine("UV2 count: " + (mesh43.uv2 != null ? mesh43.uv2.Length : 0));
                sw.WriteLine("Colors count: " + (mesh43.colors != null ? mesh43.colors.Length : 0));
                if (mesh43.uv != null && mesh43.uv.Length > 0)
                {
                    float minU = 999, maxU = -999, minV = 999, maxV = -999;
                    foreach (var uv in mesh43.uv)
                    {
                        if (uv.x < minU) minU = uv.x;
                        if (uv.x > maxU) maxU = uv.x;
                        if (uv.y < minV) minV = uv.y;
                        if (uv.y > maxV) maxV = uv.y;
                    }
                    sw.WriteLine(string.Format("UV range: U=[{0:F3}, {1:F3}], V=[{2:F3}, {3:F3}]", minU, maxU, minV, maxV));
                }
            }

            sw.WriteLine("\n=== MESH 3_7 ===");
            if (mesh37 != null)
            {
                sw.WriteLine("Verts: " + mesh37.vertexCount + ", Bounds: " + mesh37.bounds);
                sw.WriteLine("Normals: " + (mesh37.normals != null ? mesh37.normals.Length : 0));
                sw.WriteLine("UV count: " + (mesh37.uv != null ? mesh37.uv.Length : 0));
                sw.WriteLine("UV2 count: " + (mesh37.uv2 != null ? mesh37.uv2.Length : 0));
                sw.WriteLine("Colors count: " + (mesh37.colors != null ? mesh37.colors.Length : 0));
                if (mesh37.uv != null && mesh37.uv.Length > 0)
                {
                    float minU = 999, maxU = -999, minV = 999, maxV = -999;
                    foreach (var uv in mesh37.uv)
                    {
                        if (uv.x < minU) minU = uv.x;
                        if (uv.x > maxU) maxU = uv.x;
                        if (uv.y < minV) minV = uv.y;
                        if (uv.y > maxV) maxV = uv.y;
                    }
                    sw.WriteLine(string.Format("UV range: U=[{0:F3}, {1:F3}], V=[{2:F3}, {3:F3}]", minU, maxU, minV, maxV));
                }
            }

            File.WriteAllText("Temp/MeshGeometryReport.txt", sw.ToString());
            Debug.Log("[InspectMeshGeometry] Written to Temp/MeshGeometryReport.txt");
        }
        catch (System.Exception e)
        {
            File.WriteAllText("Temp/MeshGeometryReport.txt", "ERROR: " + e.ToString());
            Debug.LogError(e);
        }
    }
}
