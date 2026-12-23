using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class InspectTerrainControlGrid
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"=== TERRAIN CONTROL GRID ({tdi.mChunkXCount}x{tdi.mChunkZCount}) ===");

        // Let's create an ASCII map of dominant layer for each chunk:
        // '0' = Splat0 (R dominant)
        // '1' = Splat1 (G dominant)
        // '2' = Splat2 (B dominant)
        // '3' = Splat3 (A dominant)
        // Grid is mChunkXCount x mChunkZCount
        int nx = tdi.mChunkXCount; // 24
        int nz = tdi.mChunkZCount; // 32
        char[,] grid = new char[nz, nx];

        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            int ix = Mathf.Clamp(Mathf.RoundToInt((chunk.mOffset.x + 192f) / 16f), 0, nx - 1);
            int iz = Mathf.Clamp(Mathf.RoundToInt((chunk.mOffset.y + 256f) / 16f), 0, nz - 1);

            // UV at chunk center
            float u = (chunk.mOffset.x + 8f + 192f) / 384f;
            float v = (chunk.mOffset.y + 8f + 256f) / 512f;

            Color c = tex.GetPixelBilinear(u, v);
            char dominant = '0';
            float maxVal = c.r;
            if (c.g > maxVal) { maxVal = c.g; dominant = '1'; }
            if (c.b > maxVal) { maxVal = c.b; dominant = '2'; }
            if (c.a > maxVal) { maxVal = c.a; dominant = '3'; }

            grid[iz, ix] = dominant;
        }

        // Print grid from top (Z max) to bottom (Z min)
        for (int z = nz - 1; z >= 0; z--)
        {
            sb.Append($"Z={z:D2} | ");
            for (int x = 0; x < nx; x++)
            {
                sb.Append(grid[z, x]);
            }
            sb.AppendLine();
        }

        File.WriteAllText("Temp/terrain_control_grid.txt", sb.ToString());
        Debug.Log("InspectTerrainControlGrid complete!");
    }
}
