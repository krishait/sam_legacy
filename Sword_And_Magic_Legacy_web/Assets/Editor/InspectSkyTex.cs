using System.IO;
using UnityEngine;

public class InspectSkyTex
{
    public static void Run()
    {
        Texture2D t = Resources.Load<Texture2D>("SKY1");
        if (t == null)
        {
            var allTex = Resources.FindObjectsOfTypeAll<Texture2D>();
            foreach (var tex in allTex)
            {
                if (tex.name == "SKY1") { t = tex; break; }
            }
        }

        string info = "SKY1: " + (t != null ? string.Format("{0}x{1}, format={2}", t.width, t.height, t.format) : "null");
        File.WriteAllText("Temp/sky1_info.txt", info);
        Debug.Log(info);
    }
}
