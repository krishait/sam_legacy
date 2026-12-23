using UnityEngine;

// Clears the whole screen to black before any other camera renders.
//
// DlgUpdate and DlgLoading only draw a 1024x512 picture in the middle; nothing
// paints the area around it and the UI camera clears depth only. The rest of the
// back buffer is therefore undefined: most GPUs hand back black, but some (e.g.
// Adreno on Poco X3 Pro) give white/grey garbage. This camera renders nothing
// (culling mask 0), it only clears colour, at the lowest depth, so every other
// camera draws on top of a black screen exactly as before.
public class SamBackgroundClear : MonoBehaviour
{
	private const float CLEAR_DEPTH = -1000f;

	private static SamBackgroundClear msInstance;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Create()
	{
		if (msInstance != null)
		{
			return;
		}
		GameObject go = new GameObject("SamBackgroundClear");
		Object.DontDestroyOnLoad(go);
		msInstance = go.AddComponent<SamBackgroundClear>();
		Camera cam = go.AddComponent<Camera>();
		cam.clearFlags = CameraClearFlags.SolidColor;
		cam.backgroundColor = Color.black;
		cam.cullingMask = 0;
		cam.depth = CLEAR_DEPTH;
		cam.orthographic = true;
		cam.nearClipPlane = 0.01f;
		cam.farClipPlane = 1f;
		cam.useOcclusionCulling = false;
		cam.allowHDR = false;
		cam.allowMSAA = false;
		cam.rect = new Rect(0f, 0f, 1f, 1f);
		cam.tag = "Untagged";
	}

	private void OnDestroy()
	{
		if (msInstance == this)
		{
			msInstance = null;
		}
	}
}
